using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using ShotLog.Dialogs;
using ShotLog.Infrastructure;
using ShotLog.Resources;

namespace ShotLog.Settings;

/// <summary>
/// A hotkey field you press instead of type. Replaces the free-text boxes, where a gesture had to
/// be spelled correctly by hand and was only judged after Save — by which point the settings window
/// was gone and a conflict came back as a tray balloon naming a raw gesture string.
///
/// Deliberately dumb: it records a chord and shows what it is told to show. Policy — duplicates,
/// probing, excluding the app's own chords — lives in <see cref="SettingsWindow"/> so it exists in
/// exactly one place and can grow to cover per-preset hotkeys without changing this control.
/// </summary>
public partial class HotkeyBox : UserControl
{
    public static readonly DependencyProperty GestureProperty = DependencyProperty.Register(
        nameof(Gesture), typeof(string), typeof(HotkeyBox),
        new FrameworkPropertyMetadata("", FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnGestureChanged));

    /// <summary>The chord, in <see cref="HotkeyManager.TryParse"/>'s vocabulary. Empty = off.</summary>
    public string Gesture
    {
        get => (string)GetValue(GestureProperty);
        set => SetValue(GestureProperty, value);
    }

    /// <summary>Raised when a recording commits or clears — SettingsWindow revalidates the whole set.</summary>
    public event EventHandler? GestureChanged;

    private bool _recording;
    private string _beforeRecording = "";

    public HotkeyBox()
    {
        InitializeComponent();
        ClearBtn.ToolTip = Strings.Hotkey_ClearTip;
        GotKeyboardFocus += (_, __) => BeginRecording();
        LostKeyboardFocus += (_, __) => EndRecording();
        Render();
    }

    private static void OnGestureChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        => ((HotkeyBox)d).Render();

    /// <summary>Sets the line under the field. Reuses the app's existing severity vocabulary rather
    /// than inventing one; null or empty collapses it.</summary>
    public void SetStatus(DialogKind kind, string? text)
    {
        if (string.IsNullOrEmpty(text))
        {
            Status.Visibility = Visibility.Collapsed;
            Status.Text = "";
            return;
        }
        Status.Text = text;
        Status.Foreground = kind switch
        {
            DialogKind.Error => (Brush)FindResource("Danger"),
            DialogKind.Warn => (Brush)FindResource("Warn"),
            _ => (Brush)FindResource("TextDim"),
        };
        Status.Visibility = Visibility.Visible;
    }

    private void OnFieldClick(object sender, MouseButtonEventArgs e)
    {
        // This is a tunnelling handler on the whole field, so a click on the clear button reaches it
        // first; marking it handled here would swallow that button's Click entirely.
        if (IsWithinClearButton(e.OriginalSource as DependencyObject)) return;

        Focus();
        BeginRecording();
        e.Handled = true;
    }

    private bool IsWithinClearButton(DependencyObject? node)
    {
        while (node != null)
        {
            if (ReferenceEquals(node, ClearBtn)) return true;
            node = node is Visual or Visual3D ? VisualTreeHelper.GetParent(node) : null;
        }
        return false;
    }

    private void OnClearClick(object sender, RoutedEventArgs e)
    {
        Commit("");
        e.Handled = true;
    }

    private void BeginRecording()
    {
        if (_recording) return;
        _recording = true;
        _beforeRecording = Gesture ?? "";
        // The OS routes a registered chord to its owner and never to the focused window, so without
        // this the app's own hotkeys fire over the settings window instead of being recorded.
        App.SuspendHotkeys();
        Render();
    }

    /// <summary>The single exit from recording — every path ends here so the global chords always
    /// come back, whatever happened in between.</summary>
    private void EndRecording()
    {
        if (!_recording) return;
        _recording = false;
        App.ResumeHotkeys();
        Render();
    }

    private void Commit(string gesture)
    {
        bool changed = !string.Equals(Gesture ?? "", gesture, StringComparison.Ordinal);
        Gesture = gesture;
        EndRecording();
        if (changed) GestureChanged?.Invoke(this, EventArgs.Empty);
    }

    protected override void OnPreviewKeyDown(KeyEventArgs e)
    {
        if (!_recording) { base.OnPreviewKeyDown(e); return; }

        // Tab is the way out. Swallowing it traps a keyboard user in the field with no exit, which
        // is worse than anything a hotkey box gains by capturing it.
        if (e.Key is Key.Tab) { base.OnPreviewKeyDown(e); return; }

        Key key = e.Key;
        if (key == Key.System) key = e.SystemKey;                       // Alt combos arrive here
        if (key == Key.ImeProcessed) key = e.ImeProcessedKey;           // Korean IME is the norm here
        if (key == Key.DeadCharProcessed) key = e.DeadCharProcessedKey;

        e.Handled = true;

        // Esc and Backspace are unconditional, modifiers or not. That costs the ability to bind
        // Ctrl+Alt+Backspace; a field you cannot reliably escape from costs more.
        if (key == Key.Escape) { Gesture = _beforeRecording; EndRecording(); return; }
        if (key is Key.Back or Key.Delete) { Commit(""); return; }

        if (IsModifier(key)) return;   // still waiting for a real key

        var mods = Keyboard.Modifiers;
        // WPF does not reliably report the Windows key in Keyboard.Modifiers.
        if (Keyboard.IsKeyDown(Key.LWin) || Keyboard.IsKeyDown(Key.RWin)) mods |= ModifierKeys.Windows;

        string? gesture = HotkeyManager.Canonicalize(mods, key);
        // Stay armed on a chord the parser would refuse — a bare key is the common case, and the
        // point of recording is that the rule shows up while the user is still pressing keys.
        if (gesture == null || !HotkeyManager.TryParse(gesture, out _, out _))
        {
            SetStatus(DialogKind.Warn, Strings.Hotkey_NeedsModifier);
            return;
        }
        Commit(gesture);
    }

    // Key-ups and characters must not leak past an armed field either.
    protected override void OnPreviewKeyUp(KeyEventArgs e)
    {
        if (_recording) e.Handled = true;
        base.OnPreviewKeyUp(e);
    }

    protected override void OnPreviewTextInput(TextCompositionEventArgs e)
    {
        if (_recording) e.Handled = true;
        base.OnPreviewTextInput(e);
    }

    private static bool IsModifier(Key k) => k is
        Key.LeftCtrl or Key.RightCtrl or Key.LeftAlt or Key.RightAlt or
        Key.LeftShift or Key.RightShift or Key.LWin or Key.RWin or
        Key.System or Key.ImeProcessed or Key.DeadCharProcessed or Key.None;

    private void Render()
    {
        if (Display == null) return;   // called from the DP callback before InitializeComponent

        bool blank = string.IsNullOrWhiteSpace(Gesture);
        Display.Text = _recording ? Strings.Hotkey_PressKeys
                     : blank ? Strings.Hotkey_NotSet
                     : Gesture;
        Display.Foreground = (Brush)FindResource(_recording || blank ? "TextDim" : "TextPrimary");
        Field.BorderBrush = (Brush)FindResource(_recording ? "Accent" : "Border");
        ClearBtn.Visibility = !blank && !_recording ? Visibility.Visible : Visibility.Collapsed;
    }
}
