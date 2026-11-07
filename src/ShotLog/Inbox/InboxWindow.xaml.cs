using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using ShotLog.Capture;
using ShotLog.Dialogs;
using ShotLog.Infrastructure;
using ShotLog.Resources;

namespace ShotLog.Inbox;

/// <summary>Recent captures with inline memo/tag editing, search, preset filter and delete.</summary>
public partial class InboxWindow : Window
{
    private readonly SettingsStore _settings;
    private readonly CaptureStore _captures;
    private List<InboxItemVM> _all = new();
    private List<InboxItemVM> _view = new();   // currently visible (filtered) subset
    private string? _presetFilterId;

    /// <summary>Raised when the user clicks "글쓰기 내보내기".</summary>
    public event Action? ComposeRequested;

    public InboxWindow(SettingsStore settings, CaptureStore captures)
    {
        InitializeComponent();
        _settings = settings;
        _captures = captures;
        WindowChrome.ApplyDarkTitleBar(this);
    }

    public void ReloadList()
    {
        _all = _captures.Items
            .OrderByDescending(r => r.CapturedAt)
            .Select(r => new InboxItemVM(r, _captures, _settings))
            .ToList();
        BuildPresetFilter();
        ApplyFilter();
    }

    public void ReloadIfVisible()
    {
        if (IsVisible) ReloadList();
    }

    private void BuildPresetFilter()
    {
        PresetFilter.Children.Clear();
        AddFilterChip(Strings.Common_All, null);
        foreach (var p in _settings.Current.Presets)
            AddFilterChip(p.Name, p.Id);
    }

    private void AddFilterChip(string label, string? id)
    {
        var chip = new ToggleButton
        {
            Style = (Style)FindResource("Chip"),
            Content = label,
            Tag = id,
            IsChecked = _presetFilterId == id,
        };
        chip.Click += (s, _) =>
        {
            _presetFilterId = (string?)((ToggleButton)s).Tag;
            foreach (var c in PresetFilter.Children.OfType<ToggleButton>())
                c.IsChecked = (string?)c.Tag == _presetFilterId;
            ApplyFilter();
        };
        PresetFilter.Children.Add(chip);
    }

    private void ApplyFilter()
    {
        string q = SearchBox.Text;
        _view = _all.Where(vm =>
            (_presetFilterId == null || vm.Record.PresetId == _presetFilterId) && vm.Matches(q)).ToList();
        List.ItemsSource = _view;
        bool none = _all.Count == 0;
        EmptyHint.Visibility = !none && _view.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        EmptyPanel.Visibility = none ? Visibility.Visible : Visibility.Collapsed;
        if (none) BuildEmptyGuide();
    }

    /// <summary>Same guidance as the welcome window, rebuilt on every reload so a hotkey changed in
    /// Settings shows up here too.</summary>
    private void BuildEmptyGuide()
    {
        string? g = App.TryGesture();
        EmptyTry.Text = g != null ? Strings.Inbox_EmptyTry : Strings.Inbox_EmptyNoHotkey;
        EmptyTryKeys.ItemsSource = OnboardingGuide.KeyCaps(g);
        EmptyTryKeys.Visibility = g != null ? Visibility.Visible : Visibility.Collapsed;
        EmptyGuide.SetRows(App.HotkeyRows());
    }

    /// <summary>Selects exactly the visible (filtered) captures, clearing any hidden selection so a
    /// follow-up move/delete only touches what's on screen.</summary>
    private void OnSelectAllVisible(object sender, RoutedEventArgs e)
    {
        var visible = new HashSet<InboxItemVM>(_view);
        foreach (var vm in _all) vm.Selected = visible.Contains(vm);
    }

    private void OnSelectNone(object sender, RoutedEventArgs e)
    {
        foreach (var vm in _all) vm.Selected = false;
    }

    private void OnSearchChanged(object sender, TextChangedEventArgs e) => ApplyFilter();
    private void OnRefresh(object sender, RoutedEventArgs e) => ReloadList();
    private void OnCompose(object sender, RoutedEventArgs e) => ComposeRequested?.Invoke();

    private void OnOpenImage(object sender, MouseButtonEventArgs e)
    {
        if (((FrameworkElement)sender).Tag is not InboxItemVM vm) return;
        try
        {
            if (File.Exists(vm.ImagePath))
                Process.Start(new ProcessStartInfo(vm.ImagePath) { UseShellExecute = true });
        }
        catch { /* ignore */ }
    }

    private void OnAnnotate(object sender, RoutedEventArgs e)
    {
        if (((FrameworkElement)sender).Tag is not InboxItemVM vm) return;
        if (!File.Exists(vm.ImagePath)) return;

        System.Drawing.Bitmap src;
        try
        {
            // Copy out of a temp bitmap so the PNG file handle is released immediately (allows overwrite).
            using var tmp = new System.Drawing.Bitmap(vm.ImagePath);
            src = new System.Drawing.Bitmap(tmp);
        }
        catch { return; }

        using (src)
        {
            var win = new AnnotationWindow(src) { Owner = this };
            if (win.ShowDialog() == true && win.Result != null)
            {
                using var result = win.Result;
                try { CaptureIO.OverwritePng(result, vm.ImagePath); }
                catch { return; }
                ReloadList();   // rebuilds thumbnails (LoadThumb ignores the image cache)
            }
        }
    }

    private void OnCopy(object sender, RoutedEventArgs e)
    {
        if (((FrameworkElement)sender).Tag is not InboxItemVM vm) return;
        if (!File.Exists(vm.ImagePath)) return;
        bool ok = false;
        try
        {
            using var bmp = new System.Drawing.Bitmap(vm.ImagePath);
            ok = ClipboardHelper.CopyImage(bmp);
        }
        catch { /* ok stays false */ }
        // Clipboard contention is routine (clipboard managers, RDP, Office). Clicking Copy is an
        // explicit action, so a silent no-op leaves the user pasting whatever was there before.
        if (!ok) MessageWindow.Alert(this, Strings.Clipboard_CopyFailed, Strings.Dialog_Title, DialogKind.Warn);
    }

    private void OnOpenFolder(object sender, RoutedEventArgs e)
    {
        if (((FrameworkElement)sender).Tag is not InboxItemVM vm) return;
        try
        {
            if (File.Exists(vm.ImagePath))
                Process.Start(new ProcessStartInfo("explorer.exe", $"/select,\"{vm.ImagePath}\"") { UseShellExecute = true });
        }
        catch { /* ignore */ }
    }

    private void OnMoveToPreset(object sender, RoutedEventArgs e)
    {
        var sel = _all.Where(vm => vm.Selected).ToList();
        if (sel.Count == 0)
        {
            MessageWindow.Alert(this, Strings.Inbox_NoneSelected, Strings.Inbox_MoveTitle, DialogKind.Info);
            return;
        }
        var presets = _settings.Current.Presets;
        if (presets.Count == 0)
        {
            MessageWindow.Alert(this, Strings.Inbox_MoveNoPresets, Strings.Inbox_MoveTitle, DialogKind.Warn);
            return;
        }

        var pick = PresetPickWindow.Pick(this, presets, _settings.Current.MoveReplaceTags);
        if (pick == null) return;
        var (target, replaceTags) = pick.Value;

        // Remember the choice until the user changes it.
        if (_settings.Current.MoveReplaceTags != replaceTags)
        {
            _settings.Current.MoveReplaceTags = replaceTags;
            _settings.Save();
        }

        // MoveCapture returns false and leaves ImagePath alone when the PNG can't be moved (file in
        // use, destination not writable, source already gone). Re-tagging the record regardless would
        // make the index claim a preset the file isn't filed under, and would rewrite the sidecar at
        // the old path under the new preset's name. Only re-tag what actually moved.
        int moved = 0, failed = 0;
        foreach (var vm in sel)
        {
            if (!CaptureIO.MoveCapture(vm.Record, target.FolderPath, _settings.Current.SidecarEnabled))
            {
                failed++;
                continue;
            }
            vm.Record.PresetId = target.Id;
            vm.Record.PresetName = target.Name;
            if (replaceTags) vm.Record.Tags = new List<string>(target.DefaultTags);
            if (_settings.Current.SidecarEnabled) CaptureIO.WriteSidecar(vm.Record);
            moved++;
        }
        _captures.Save();
        ReloadList();

        if (failed > 0)
            MessageWindow.Alert(this, string.Format(Strings.Inbox_MovePartialFormat, moved, failed),
                Strings.Inbox_MoveTitle, DialogKind.Warn);
        else
            MessageWindow.Alert(this, string.Format(Strings.Inbox_MoveDoneFormat, moved),
                Strings.Inbox_MoveTitle, DialogKind.Info);
    }

    // ---- inline tag editing (chips <-> editor) ----

    private void OnEditTags(object sender, MouseButtonEventArgs e)
    {
        if (((FrameworkElement)sender).Tag is InboxItemVM vm) vm.EditingTags = true;
    }

    private void OnTagEditorVisible(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (sender is TextBox tb && tb.IsVisible)
        {
            tb.Focus();
            tb.CaretIndex = tb.Text?.Length ?? 0;
        }
    }

    private void OnTagsEditDone(object sender, RoutedEventArgs e)
    {
        if (((FrameworkElement)sender).Tag is InboxItemVM vm) vm.EditingTags = false;
    }

    private void OnTagsEditKey(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter && e.Key != Key.Escape) return;
        e.Handled = true;
        if (e.Key == Key.Enter && sender is TextBox tb)
            tb.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();   // commit before collapsing
        if (((FrameworkElement)sender).Tag is InboxItemVM vm) vm.EditingTags = false;
    }

    private void OnDeleteSelected(object sender, RoutedEventArgs e)
    {
        var sel = _all.Where(vm => vm.Selected).ToList();
        if (sel.Count == 0)
        {
            MessageWindow.Alert(this, Strings.Inbox_NoneSelected, Strings.Inbox_DeleteTitle, DialogKind.Info);
            return;
        }
        bool ok = MessageWindow.Confirm(this,
            string.Format(Strings.Inbox_DeleteSelectedConfirmFormat, sel.Count),
            Strings.Inbox_DeleteTitle, danger: true, okText: Strings.Common_Delete);
        if (!ok) return;

        foreach (var vm in sel)
        {
            CaptureIO.DeleteFiles(vm.ImagePath, _settings.Current.SidecarEnabled);
            _captures.Remove(vm.Record);
        }
        _captures.Save();
        ReloadList();
    }

    private void OnDelete(object sender, RoutedEventArgs e)
    {
        if (((FrameworkElement)sender).Tag is not InboxItemVM vm) return;
        bool ok = MessageWindow.Confirm(this,
            string.Format(Strings.Inbox_DeleteConfirmFormat, vm.FileName),
            Strings.Inbox_DeleteTitle, danger: true, okText: Strings.Common_Delete);
        if (!ok) return;

        CaptureIO.DeleteFiles(vm.ImagePath, _settings.Current.SidecarEnabled);
        _captures.Remove(vm.Record);
        _captures.Save();
        ReloadList();
    }
}
