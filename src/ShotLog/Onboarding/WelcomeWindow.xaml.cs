using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;
using ShotLog.Infrastructure;
using ShotLog.Resources;

namespace ShotLog.Onboarding;

/// <summary>
/// First-run welcome, also reopened from the tray ("Hotkeys &amp; Tips"). ShotLog has no main window,
/// so without this a new user meets a tray icon — often hidden in the overflow — and nothing else;
/// the post-capture balloon only teaches someone who already pressed a hotkey.
///
/// The card asks the user to press the real hotkey rather than read about it. The window does not
/// capture anything itself: App owns the flows and tells it, via <see cref="MarkCaptured"/>, that a
/// capture was saved. Modeless and not topmost, so the QuickNote card (topmost) lands above it.
/// </summary>
public partial class WelcomeWindow : Window
{
    /// <summary>The user wants a capture without a hotkey. App hides this window first so the
    /// first capture is of their screen, not of the welcome.</summary>
    public event Action? TryCaptureRequested;
    public event Action? InboxRequested;
    public event Action? SettingsRequested;

    public WelcomeWindow(IReadOnlyList<HotkeyRow> rows, string? tryGesture)
    {
        InitializeComponent();
        WindowChrome.ApplyDarkTitleBar(this);
        // Rendered from the vector mark at 2x: an Image of the .ico picks a small frame and blurs.
        using (var bmp = AppIconFactory.Render(88)) HeaderIcon.Source = ImageHelper.ToBitmapSource(bmp);
        Refresh(rows, tryGesture);
        KeyDown += (_, e) => { if (e.Key == Key.Escape) Close(); };
        Loaded += (_, __) => StartButton.Focus();
    }

    /// <summary>Re-reads the hotkeys (they may have changed in Settings while this was open).</summary>
    public void Refresh(IReadOnlyList<HotkeyRow> rows, string? tryGesture)
    {
        Guide.SetRows(rows);
        bool live = tryGesture != null;
        TryKeys.ItemsSource = OnboardingGuide.KeyCaps(tryGesture);
        TryKeys.Visibility = live ? Visibility.Visible : Visibility.Collapsed;
        TryHeader.Visibility = live ? Visibility.Visible : Visibility.Collapsed;
        TryDesc.Text = live ? Strings.Welcome_TryDesc : Strings.Welcome_TryNoHotkey;
        // Without a hotkey the button is the only way in, so it carries the emphasis.
        TryButton.Style = (Style)FindResource(live ? "Btn" : "BtnPrimary");
    }

    /// <summary>A capture was saved — swap the invitation for the "it worked, here's where it went" state.</summary>
    public void MarkCaptured()
    {
        TryPanel.Visibility = Visibility.Collapsed;
        DonePanel.Visibility = Visibility.Visible;
    }

    private void OnTryCapture(object sender, RoutedEventArgs e) => TryCaptureRequested?.Invoke();
    private void OnOpenInbox(object sender, RoutedEventArgs e) { InboxRequested?.Invoke(); Close(); }
    private void OnChangeHotkeys(object sender, RoutedEventArgs e) => SettingsRequested?.Invoke();
    private void OnStart(object sender, RoutedEventArgs e) => Close();
}
