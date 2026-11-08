using System.Collections.Generic;

namespace ShotLog.Infrastructure;

/// <summary>One line of the hotkey guide: what the action is called, and its gesture split into key caps.</summary>
public sealed record HotkeyRow(string Label, string Gesture, IReadOnlyList<string> Keys);
