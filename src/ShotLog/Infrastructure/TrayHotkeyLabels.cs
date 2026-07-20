namespace ShotLog.Infrastructure;

/// <summary>
/// The gesture strings shown beside the tray menu items, passed in by App so the tray stays a
/// passive view with no reach back into settings. Any of them may be empty — that is the user
/// having switched the hotkey off, and such an item simply shows no shortcut.
/// </summary>
public sealed record TrayHotkeyLabels(
    string Instant = "",
    string Note = "",
    string Region = "",
    string Window = "",
    string Clipboard = "",
    string Inbox = "");
