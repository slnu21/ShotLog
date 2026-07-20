using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using System.Windows.Interop;

namespace ShotLog.Infrastructure;

/// <summary>
/// Registers global hotkeys against a message-only window and dispatches WM_HOTKEY to
/// per-id callbacks. Self-contained (no external dependency). Ported from OrbitDock.
/// </summary>
public sealed class HotkeyManager : IDisposable
{
    /// <summary>One live registration. The chord is kept so the set can be suspended and put back,
    /// and so Settings can tell "this is your own Region hotkey" apart from "another app owns it".
    /// The gesture text rides along only so Resume can name what failed to come back.</summary>
    private sealed record Entry(string Gesture, uint Mods, uint Vk, Action Callback);

    private readonly HwndSource _source;
    private readonly Dictionary<int, Entry> _actions = new();
    private int _nextId;
    private bool _disposed;
    private bool _suspended;

    public HotkeyManager()
    {
        var prms = new HwndSourceParameters("ShotLog.HotkeyWindow")
        {
            ParentWindow = Native.HWND_MESSAGE, // message-only window
        };
        _source = new HwndSource(prms);
        _source.AddHook(WndProc);
    }

    /// <summary>Why a registration did not take. The two failures need different words to the user:
    /// one is their gesture being unreadable, the other is another app already owning it.</summary>
    public enum RegisterResult { Ok, BadGesture, Conflict }

    /// <summary>Registers <paramref name="gesture"/> (e.g. "Ctrl+Alt+S").</summary>
    public RegisterResult TryRegister(string gesture, Action callback)
    {
        if (_disposed) return RegisterResult.BadGesture;
        if (!TryParse(gesture, out uint mods, out uint vk)) return RegisterResult.BadGesture;

        int id = _nextId + 1;
        // A plain false from the OS: some other app already owns this chord. No exception thrown,
        // no callback ever fires — see NotifyHotkeysFailed in App.
        if (!Native.RegisterHotKey(_source.Handle, id, mods | Native.MOD_NOREPEAT, vk))
            return RegisterResult.Conflict;

        _nextId = id;
        _actions[id] = new Entry(gesture, mods, vk, callback);
        return RegisterResult.Ok;
    }

    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == Native.WM_HOTKEY && _actions.TryGetValue(wParam.ToInt32(), out var entry))
        {
            entry.Callback();
            handled = true;
        }
        return IntPtr.Zero;
    }

    /// <summary>The chords this process currently owns, suspended or not. Settings compares against
    /// this rather than against AppSettings, because the two diverge the moment a registration
    /// fails: the setting still names a gesture the app never actually got.</summary>
    public IReadOnlyCollection<(uint Mods, uint Vk)> RegisteredChords
    {
        get
        {
            var chords = new List<(uint, uint)>(_actions.Count);
            foreach (var e in _actions.Values) chords.Add((e.Mods, e.Vk));
            return chords;
        }
    }

    /// <summary>
    /// Hands every chord back to the OS while keeping the table, so a recorder can actually see the
    /// keystrokes. RegisterHotKey routes a registered chord to the owning window and never delivers
    /// it to the focused one — without this, pressing your existing Ctrl+Alt+S over the settings
    /// window fires a capture instead of recording, and re-binding a hotkey you already use is
    /// impossible. Kept to the seconds a field is armed: Settings is modeless, and holding the
    /// release for its whole lifetime would read as the app having stopped working.
    /// </summary>
    public void Suspend()
    {
        if (_disposed || _suspended) return;
        _suspended = true;
        foreach (var id in _actions.Keys)
            Native.UnregisterHotKey(_source.Handle, id);
    }

    /// <summary>Puts the suspended chords back. Returns the gestures that did not come back — in the
    /// seconds we were away another app can claim one, and silently losing it would look exactly
    /// like the app ignoring a keypress. Caller reports them (App uses Notify_HotkeyFailedFormat).</summary>
    public IReadOnlyList<string> Resume()
    {
        var failed = new List<string>();
        if (_disposed || !_suspended) return failed;
        _suspended = false;
        foreach (var (id, e) in _actions)
        {
            if (!Native.RegisterHotKey(_source.Handle, id, e.Mods | Native.MOD_NOREPEAT, e.Vk))
                failed.Add(e.Gesture);
        }
        return failed;
    }

    /// <summary>Parses a gesture into Win32 modifier flags + virtual-key code.</summary>
    public static bool TryParse(string gesture, out uint mods, out uint vk)
    {
        mods = 0;
        vk = 0;
        if (string.IsNullOrWhiteSpace(gesture)) return false;

        var parts = gesture.Split('+', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (parts.Length == 0) return false;

        for (int i = 0; i < parts.Length - 1; i++)
        {
            switch (parts[i].ToLowerInvariant())
            {
                case "ctrl": case "control": mods |= Native.MOD_CONTROL; break;
                case "alt": mods |= Native.MOD_ALT; break;
                case "shift": mods |= Native.MOD_SHIFT; break;
                case "win": case "windows": case "meta": case "super": mods |= Native.MOD_WIN; break;
                default: return false;
            }
        }

        // Refuse a bare key. RegisterHotKey accepts one happily, and it binds globally: a lone "S"
        // typed into the hotkey box handed ShotLog every S keypress in every app, system-wide, and
        // the only way out was editing settings.json by hand.
        if (mods == 0) return false;

        if (!TryParseKey(parts[^1], out Key key)) return false;
        int v = KeyInterop.VirtualKeyFromKey(key);
        if (v == 0) return false;
        vk = (uint)v;
        return true;
    }

    private static bool TryParseKey(string token, out Key key)
    {
        // Bare digit → WPF Key.D0..D9
        if (token.Length == 1 && char.IsDigit(token[0])) token = "D" + token;
        return Enum.TryParse(token, ignoreCase: true, out key) && key != Key.None;
    }

    /// <summary>
    /// Renders a live key press as a gesture string in this parser's own vocabulary, in a stable
    /// order. Lives next to TryParse so the two can't drift, and so the headless self-test can
    /// exercise the round trip (it can't build a WPF control, but it can call a static).
    ///
    /// Returns null when the key can't be named: Key.ToString() on a value outside the enum yields
    /// a bare number, which TryParseKey's single-digit sugar would turn into D0 — a binding the
    /// user never pressed. Callers must still round-trip the result through TryParse, which is
    /// what surfaces the no-modifier rule as live guidance instead of a modal after Save.
    /// </summary>
    public static string? Canonicalize(ModifierKeys mods, Key key)
    {
        if (key == Key.None || !Enum.IsDefined(typeof(Key), key)) return null;

        var sb = new StringBuilder();
        // Order matches the shipped defaults and the examples in Settings_InvalidHotkeyFormat.
        if ((mods & ModifierKeys.Control) != 0) sb.Append("Ctrl+");
        if ((mods & ModifierKeys.Alt) != 0) sb.Append("Alt+");
        if ((mods & ModifierKeys.Shift) != 0) sb.Append("Shift+");
        if ((mods & ModifierKeys.Windows) != 0) sb.Append("Win+");
        sb.Append(key.ToString());
        return sb.ToString();
    }

    // A probe window of its own, separate from any instance: Settings needs to ask about a chord
    // while the app's own manager is suspended, and ids on a different HWND can't collide with the
    // instance's _nextId sequence.
    private static HwndSource? _probe;
    private const int ProbeId = 0xBFFF;

    /// <summary>
    /// Whether a chord is free right now. Advisory only — the authoritative attempt is TryRegister,
    /// which already reports Conflict; this exists so the answer arrives while the user is still
    /// looking at the field instead of in a balloon after the dialog closed.
    ///
    /// Total by construction. An unparseable gesture is false (nothing to probe), but anything that
    /// goes wrong probing is true: a wrong "already taken" blocks a perfectly good gesture, and
    /// "can't tell" should say nothing. Note it does NOT exclude this process's own chords — the
    /// caller checks HoldsChord first, so your own hotkey reads as a duplicate, not as a stranger's.
    /// </summary>
    public static bool IsAvailable(string gesture)
    {
        if (!TryParse(gesture, out uint mods, out uint vk)) return false;
        try
        {
            var probe = _probe ??= new HwndSource(
                new HwndSourceParameters("ShotLog.HotkeyProbe") { ParentWindow = Native.HWND_MESSAGE });
            try
            {
                // No hook on this window, so a WM_HOTKEY landing in the microsecond we hold the
                // chord is simply discarded.
                return Native.RegisterHotKey(probe.Handle, ProbeId, mods | Native.MOD_NOREPEAT, vk);
            }
            finally
            {
                // In the finally so a probe can never walk away still holding someone's chord.
                Native.UnregisterHotKey(probe.Handle, ProbeId);
            }
        }
        catch
        {
            return true;
        }
    }

    /// <summary>Tears down the lazily-created probe window. Called from App.OnExit.</summary>
    public static void DisposeProbe()
    {
        try { _probe?.Dispose(); }
        catch { /* shutting down; a leaked message-only window dies with the process anyway */ }
        finally { _probe = null; }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        foreach (var id in _actions.Keys)
            Native.UnregisterHotKey(_source.Handle, id);
        _actions.Clear();
        _source.RemoveHook(WndProc);
        _source.Dispose();
    }
}
