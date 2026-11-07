using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ShotLog.Resources;

namespace ShotLog.Infrastructure;

/// <summary>
/// Tray presence for ShotLog. Built on the WinForms <see cref="NotifyIcon"/> (zero NuGet dependency);
/// the icon is generated in-code as a small aperture mark. Menu items raise events the App wires up.
/// </summary>
public sealed class TrayIconService : IDisposable
{
    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool DestroyIcon(IntPtr handle);

    private readonly NotifyIcon _icon;
    private readonly Icon _generated;

    public event EventHandler? CaptureMonitorRequested;
    public event EventHandler? CaptureNoteRequested;
    public event EventHandler? CaptureRegionRequested;
    public event EventHandler? CaptureWindowRequested;
    public event EventHandler? CaptureClipboardRequested;
    public event EventHandler? InboxRequested;
    public event EventHandler? ComposeRequested;
    public event EventHandler? SettingsRequested;
    public event EventHandler? WelcomeRequested;
    public event EventHandler? ExitRequested;

    public TrayIconService()
    {
        _generated = BuildIcon();
        _icon = new NotifyIcon
        {
            Text = "ShotLog",
            Visible = false,
            Icon = _generated,
            ContextMenuStrip = BuildMenu(),
        };
        // Left-click → capture+memo (the deliberate, interactive path).
        _icon.MouseClick += (_, e) =>
        {
            if (e.Button == MouseButtons.Left) CaptureNoteRequested?.Invoke(this, EventArgs.Empty);
        };
    }

    public void Show() => _icon.Visible = true;

    public void Notify(string title, string text)
    {
        _icon.BalloonTipTitle = title;
        _icon.BalloonTipText = text;
        _icon.ShowBalloonTip(2500);
    }

    /// <summary>
    /// The gestures to show beside the menu items. The tray is the one place a mouse-only user
    /// meets these actions, so naming the hotkey there is how they find out there is one — the
    /// post-capture balloon only reaches someone who already knew.
    /// </summary>
    public void SetHotkeyLabels(TrayHotkeyLabels labels)
    {
        _labels = labels;
        RebuildMenu();
    }

    private TrayHotkeyLabels _labels = new();

    /// <summary>Rebuilds the context menu with current resource strings (e.g. after a language change).</summary>
    public void RebuildMenu()
    {
        var old = _icon.ContextMenuStrip;
        _icon.ContextMenuStrip = BuildMenu();
        old?.Dispose();
    }

    private ContextMenuStrip BuildMenu()
    {
        // '&' is a mnemonic prefix in WinForms menus; double it so it renders literally.
        static string M(string s) => s.Replace("&", "&&");

        // A blank gesture means the user switched that hotkey off, so show nothing rather than an
        // empty shortcut column.
        ToolStripMenuItem Item(string text, string gesture, Action raise)
        {
            var item = new ToolStripMenuItem(M(text), null, (_, __) => raise());
            if (!string.IsNullOrWhiteSpace(gesture))
            {
                item.ShortcutKeyDisplayString = gesture;
                item.ShowShortcutKeys = true;
            }
            return item;
        }

        var menu = new ContextMenuStrip();
        menu.Items.Add(Item(Strings.Tray_CaptureMonitor, _labels.Instant, () => CaptureMonitorRequested?.Invoke(this, EventArgs.Empty)));
        menu.Items.Add(Item(Strings.Tray_CaptureNote, _labels.Note, () => CaptureNoteRequested?.Invoke(this, EventArgs.Empty)));
        menu.Items.Add(Item(Strings.Tray_CaptureRegion, _labels.Region, () => CaptureRegionRequested?.Invoke(this, EventArgs.Empty)));
        menu.Items.Add(Item(Strings.Tray_CaptureWindow, _labels.Window, () => CaptureWindowRequested?.Invoke(this, EventArgs.Empty)));
        menu.Items.Add(Item(Strings.Tray_CaptureClipboard, _labels.Clipboard, () => CaptureClipboardRequested?.Invoke(this, EventArgs.Empty)));
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(Item(Strings.Tray_Inbox, _labels.Inbox, () => InboxRequested?.Invoke(this, EventArgs.Empty)));
        menu.Items.Add(Item(Strings.Tray_Compose, "", () => ComposeRequested?.Invoke(this, EventArgs.Empty)));
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(Item(Strings.Tray_Welcome, "", () => WelcomeRequested?.Invoke(this, EventArgs.Empty)));
        menu.Items.Add(Item(Strings.Tray_Settings, "", () => SettingsRequested?.Invoke(this, EventArgs.Empty)));
        menu.Items.Add(Item(Strings.Tray_Exit, "", () => ExitRequested?.Invoke(this, EventArgs.Empty)));
        return menu;
    }

    /// <summary>Builds the tray icon from the shared <see cref="AppIconFactory"/> mark (32px).</summary>
    private static Icon BuildIcon()
    {
        using var bmp = AppIconFactory.Render(32);
        IntPtr hicon = bmp.GetHicon();
        try
        {
            using var temp = Icon.FromHandle(hicon);
            return (Icon)temp.Clone();
        }
        finally
        {
            DestroyIcon(hicon);
        }
    }

    public void Dispose()
    {
        _icon.Visible = false;
        _icon.ContextMenuStrip?.Dispose();
        _icon.Dispose();
        _generated.Dispose();
    }
}
