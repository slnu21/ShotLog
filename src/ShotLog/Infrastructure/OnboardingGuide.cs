using System;
using System.Collections.Generic;
using System.Linq;

namespace ShotLog.Infrastructure;

/// <summary>
/// The decisions behind first-run onboarding, kept free of WPF and of App's static stores so they
/// can be unit-tested: whether to show the welcome, which gesture to invite the user to press, and
/// how a gesture string reads as key caps.
/// </summary>
public static class OnboardingGuide
{
    /// <summary>
    /// Whether the user counts as having seen the welcome. A settings.json that already existed
    /// before this launch means someone who used ShotLog before the welcome shipped: an old file
    /// simply lacks the flag, and greeting a months-long user as new would be noise. A corrupt file
    /// also counts as existing — it was evacuated, but the user is not new.
    /// </summary>
    public static bool ResolveHasSeenWelcome(bool settingsFileExisted, bool hasSeenWelcome)
        => hasSeenWelcome || settingsFileExisted;

    /// <summary>
    /// The first gesture worth inviting the user to press: non-blank (blank = switched off) and
    /// actually live (registered by this process — a gesture another app owns does nothing, and
    /// "press this" followed by nothing reads as a broken app). Null → offer the button instead.
    /// </summary>
    public static string? PickTryGesture(IEnumerable<string?> candidates, Func<string, bool> isLive)
    {
        foreach (var g in candidates)
            if (!string.IsNullOrWhiteSpace(g) && isLive(g!)) return g!.Trim();
        return null;
    }

    /// <summary>Rows for the guide, skipping actions whose hotkey is switched off.</summary>
    public static IReadOnlyList<HotkeyRow> Rows(IEnumerable<(string Label, string? Gesture)> items)
        => items
            .Where(i => !string.IsNullOrWhiteSpace(i.Gesture))
            .Select(i => new HotkeyRow(i.Label, i.Gesture!.Trim(), KeyCaps(i.Gesture)))
            .ToList();

    /// <summary>
    /// Splits "Ctrl+Alt+D" into caps a person recognises on their keyboard. The stored vocabulary
    /// is WPF's <c>Key</c> names (see HotkeyManager.Canonicalize), so "D5", "OemPlus" and
    /// "Snapshot" are rewritten to what is printed on the key.
    /// </summary>
    public static IReadOnlyList<string> KeyCaps(string? gesture)
    {
        if (string.IsNullOrWhiteSpace(gesture)) return Array.Empty<string>();
        return gesture
            .Split('+', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(Cap)
            .ToList();
    }

    private static string Cap(string token)
    {
        switch (token.ToLowerInvariant())
        {
            case "ctrl": case "control": return "Ctrl";
            case "alt": return "Alt";
            case "shift": return "Shift";
            case "win": case "windows": case "meta": case "super": return "Win";
            case "oemplus": case "add": return "+";
            case "oemminus": case "subtract": return "-";
            case "oemcomma": return ",";
            case "oemperiod": return ".";
            case "oem2": case "oemquestion": return "/";
            case "snapshot": case "printscreen": return "PrtSc";
            case "return": case "enter": return "Enter";
            case "escape": return "Esc";
            case "back": return "Backspace";
            case "prior": case "pageup": return "PgUp";
            case "next": case "pagedown": return "PgDn";
        }
        // D0..D9 → the digit; NumPad0..9 → "Num 0".
        if (token.Length == 2 && (token[0] == 'D' || token[0] == 'd') && char.IsDigit(token[1]))
            return token[1].ToString();
        if (token.StartsWith("NumPad", StringComparison.OrdinalIgnoreCase) && token.Length == 7 && char.IsDigit(token[6]))
            return "Num " + token[6];
        return token.Length == 1 ? token.ToUpperInvariant() : token;
    }
}
