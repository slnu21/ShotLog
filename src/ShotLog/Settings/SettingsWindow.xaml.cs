using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ShotLog.Dialogs;
using ShotLog.Infrastructure;
using ShotLog.Models;
using ShotLog.Resources;
using WinForms = System.Windows.Forms;

namespace ShotLog.Settings;

/// <summary>Edits presets, hotkeys, export options and autostart, then persists and re-applies them.</summary>
public partial class SettingsWindow : Window
{
    private readonly SettingsStore _settings;
    private readonly ObservableCollection<PresetEditVM> _presets = new();

    /// <summary>Raised after a successful save (App re-registers hotkeys / applies autostart).</summary>
    public event Action? Saved;

    public SettingsWindow(SettingsStore settings)
    {
        InitializeComponent();
        _settings = settings;
        WindowChrome.ApplyDarkTitleBar(this);
        Load();
    }

    private void Load()
    {
        var s = _settings.Current;
        foreach (var p in s.Presets) _presets.Add(PresetEditVM.From(p));
        PresetList.ItemsSource = _presets;

        InstantBox.Gesture = s.InstantHotkey;
        NoteBox.Gesture = s.NoteHotkey;
        RegionBox.Gesture = s.RegionHotkey;
        WindowBox.Gesture = s.WindowHotkey;
        ClipboardBox.Gesture = s.ClipboardHotkey;
        InboxBox.Gesture = s.InboxHotkey;
        foreach (var (_, box) in HotkeyFields()) box.GestureChanged += (_, __) => RevalidateHotkeys();
        RevalidateHotkeys();

        ExportRootBox.Text = string.IsNullOrWhiteSpace(s.ExportRoot) ? App.ExportRoot() : s.ExportRoot;
        SidecarCheck.IsChecked = s.SidecarEnabled;
        NotifyCheck.IsChecked = s.NotifyOnCapture;

        // Reflect the real OS state (a packaged StartupTask can be turned off in Task Manager).
        AutoStartCheck.IsChecked = AutoStartService.IsEnabled();
        if (AutoStartService.IsLockedByUserOrPolicy())
        {
            AutoStartCheck.IsEnabled = false;
            AutoStartCheck.ToolTip = Strings.Settings_AutoStartLockedTip;
        }

        LanguageBox.SelectedIndex = s.Language switch { "ko" => 1, "en" => 2, _ => 0 };
    }

    private void OnAddPreset(object sender, RoutedEventArgs e)
        => _presets.Add(new PresetEditVM { Color = "#5AA0FF" });

    private void OnRemovePreset(object sender, RoutedEventArgs e)
    {
        if (((FrameworkElement)sender).Tag is PresetEditVM vm) _presets.Remove(vm);
    }

    private void OnBrowsePreset(object sender, RoutedEventArgs e)
    {
        if (((FrameworkElement)sender).Tag is not PresetEditVM vm) return;
        using var dlg = new WinForms.FolderBrowserDialog();
        if (!string.IsNullOrWhiteSpace(vm.FolderPath)) dlg.SelectedPath = vm.FolderPath;
        if (dlg.ShowDialog() == WinForms.DialogResult.OK) vm.FolderPath = dlg.SelectedPath;
    }

    private void OnPickColor(object sender, RoutedEventArgs e)
    {
        if (((FrameworkElement)sender).Tag is not PresetEditVM vm) return;
        var hex = ColorPickerWindow.Pick(this, vm.Color);
        if (hex != null) vm.Color = hex;
    }

    private void OnBrowseExport(object sender, RoutedEventArgs e)
    {
        using var dlg = new WinForms.FolderBrowserDialog();
        if (!string.IsNullOrWhiteSpace(ExportRootBox.Text)) dlg.SelectedPath = ExportRootBox.Text;
        if (dlg.ShowDialog() == WinForms.DialogResult.OK) ExportRootBox.Text = dlg.SelectedPath;
    }

    /// <summary>
    /// Every hotkey field with the short label used to name it in messages. An enumeration rather
    /// than six named fields so per-preset hotkeys can join the same validation without rewriting it.
    /// </summary>
    private IEnumerable<(string Label, HotkeyBox Box)> HotkeyFields()
    {
        yield return (Strings.Settings_HkShortInstant, InstantBox);
        yield return (Strings.Settings_HkShortNote, NoteBox);
        yield return (Strings.Settings_HkShortRegion, RegionBox);
        yield return (Strings.Settings_HkShortWindow, WindowBox);
        yield return (Strings.Settings_HkShortClipboard, ClipboardBox);
        yield return (Strings.Settings_HkShortInbox, InboxBox);
    }

    /// <summary>
    /// Live per-field verdicts, so a bad chord is answered while the user is still looking at it
    /// rather than by a modal on Save and a tray balloon after the window closed.
    ///
    /// Duplicates are judged before the availability probe, and that order matters: the app's own
    /// registered chords would otherwise come back "in use by another app", blaming a stranger for
    /// the user's own Region hotkey. Only the probe needs HoldsChord — a duplicate is already local.
    /// </summary>
    private void RevalidateHotkeys()
    {
        var fields = HotkeyFields().ToList();
        var parsed = new Dictionary<HotkeyBox, (uint Mods, uint Vk)>();
        foreach (var (_, box) in fields)
            if (HotkeyManager.TryParse(box.Gesture ?? "", out uint m, out uint v)) parsed[box] = (m, v);

        foreach (var (_, box) in fields)
        {
            if (!parsed.TryGetValue(box, out var chord)) { box.SetStatus(DialogKind.Info, null); continue; }

            string? clash = fields
                .Where(f => !ReferenceEquals(f.Box, box) && parsed.TryGetValue(f.Box, out var c) && c == chord)
                .Select(f => f.Label)
                .FirstOrDefault();
            if (clash != null)
            {
                box.SetStatus(DialogKind.Warn, string.Format(Strings.Hotkey_DuplicateFormat, clash));
                continue;
            }

            // Advisory, not a verdict: RegisterHotKey takes Win+Shift+X and refuses Win+L, and we
            // cannot tell which from here.
            if ((chord.Mods & Native.MOD_WIN) != 0)
            {
                box.SetStatus(DialogKind.Warn, Strings.Hotkey_WinKeyWarning);
                continue;
            }

            bool free = App.HoldsChord(chord.Mods, chord.Vk) || HotkeyManager.IsAvailable(box.Gesture!);
            box.SetStatus(free ? DialogKind.Info : DialogKind.Warn, free ? null : Strings.Hotkey_TakenByOtherApp);
        }
    }

    private void OnSave(object sender, RoutedEventArgs e)
    {
        // Validate hotkeys before committing anything. Blank means "this hotkey is off", so it is
        // excluded from both checks below rather than treated as an unreadable gesture.
        var gestures = HotkeyFields()
            .Select(f => (f.Label, Value: f.Box.Gesture ?? ""))
            .Where(g => !string.IsNullOrWhiteSpace(g.Value))
            .ToArray();
        var invalid = gestures.Where(g => !HotkeyManager.TryParse(g.Value, out _, out _)).Select(g => g.Label).ToList();
        if (invalid.Count > 0)
        {
            MessageWindow.Alert(this, string.Format(Strings.Settings_InvalidHotkeyFormat, string.Join(", ", invalid)),
                Strings.Dialog_Title, DialogKind.Warn);
            return;
        }

        // Two actions on one chord: the second RegisterHotKey silently loses and the user is left
        // guessing which action they get. Compare the parsed (modifiers, key) rather than the text,
        // so "Ctrl+Alt+S" and "Alt+Ctrl+S" are seen as the same gesture. Everything parses by here —
        // the check above returned otherwise.
        var duplicates = gestures
            .Select(g => { HotkeyManager.TryParse(g.Value, out uint m, out uint v); return (g.Label, Chord: (m, v)); })
            .GroupBy(x => x.Chord)
            .Where(grp => grp.Count() > 1)
            .Select(grp => string.Join(" = ", grp.Select(x => x.Label)))
            .ToList();
        if (duplicates.Count > 0)
        {
            MessageWindow.Alert(this, string.Format(Strings.Settings_DuplicateHotkeyFormat, string.Join("\n", duplicates)),
                Strings.Dialog_Title, DialogKind.Warn);
            return;
        }

        // Presets (drop empty rows; fill a default folder for name-only rows).
        var models = _presets.Where(p => !p.IsEmpty).Select(p => p.ToModel()).ToList();
        foreach (var m in models)
        {
            if (string.IsNullOrWhiteSpace(m.FolderPath))
            {
                string safe = Sanitize(string.IsNullOrWhiteSpace(m.Name) ? "preset" : m.Name);
                m.FolderPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), "ShotLog", safe);
            }
            if (string.IsNullOrWhiteSpace(m.Name)) m.Name = Path.GetFileName(m.FolderPath);
        }
        if (models.Count == 0)
        {
            models.Add(new Preset
            {
                Id = Guid.NewGuid().ToString("N"),
                Name = Strings.Common_DefaultPreset,
                FolderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), "ShotLog"),
                Color = "#5AA0FF",
            });
        }

        var s = _settings.Current;
        s.Presets = models;
        if (models.All(p => p.Id != s.ActivePresetId)) s.ActivePresetId = models[0].Id;

        // Already canonical and trimmed — the recorder is the only thing that writes these.
        s.InstantHotkey = InstantBox.Gesture ?? "";
        s.NoteHotkey = NoteBox.Gesture ?? "";
        s.RegionHotkey = RegionBox.Gesture ?? "";
        s.WindowHotkey = WindowBox.Gesture ?? "";
        s.ClipboardHotkey = ClipboardBox.Gesture ?? "";
        s.InboxHotkey = InboxBox.Gesture ?? "";

        s.ExportRoot = ExportRootBox.Text.Trim();
        s.SidecarEnabled = SidecarCheck.IsChecked == true;
        s.NotifyOnCapture = NotifyCheck.IsChecked == true;
        s.AutoStart = AutoStartCheck.IsChecked == true;
        s.Language = LanguageBox.SelectedIndex switch { 1 => "ko", 2 => "en", _ => "system" };

        _settings.Save();
        Saved?.Invoke();
        Close();
    }

    private void OnClose(object sender, RoutedEventArgs e) => Close();

    private static string Sanitize(string name)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var chars = name.Trim().Where(c => Array.IndexOf(invalid, c) < 0).ToArray();
        var s = new string(chars).Trim();
        return string.IsNullOrEmpty(s) ? "preset" : s;
    }
}
