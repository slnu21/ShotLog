using System;
using System.Collections.Generic;
using System.Globalization;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using ShotLog.Capture;
using ShotLog.Compose;
using ShotLog.Inbox;
using ShotLog.Infrastructure;
using ShotLog.Models;
using ShotLog.Resources;
using ShotLog.Settings;

namespace ShotLog;

/// <summary>
/// Tray-resident entry point. Bootstraps the stores, tray and global hotkeys, then orchestrates
/// the capture flows (instant / +memo / region / active window) and the management windows.
/// </summary>
public partial class App : Application
{
    public static SettingsStore Settings { get; private set; } = null!;
    public static CaptureStore Captures { get; private set; } = null!;

    private SingleInstance? _single;
    private TrayIconService? _tray;
    private HotkeyManager? _hotkeys;
    private readonly ICaptureService _capture = new GdiCaptureService();

    private InboxWindow? _inbox;
    private ComposeWindow? _compose;
    private SettingsWindow? _settings;

    // UI language. The OS culture captured at load is the "system" baseline; ApplyCulture drives
    // resource lookup (Strings) and the thread UI culture for any new windows.
    private static readonly CultureInfo _osUICulture = CultureInfo.CurrentUICulture;
    private static string _currentLang = "";

    private static void ApplyCulture(string lang)
    {
        _currentLang = lang;
        CultureInfo c = lang switch
        {
            "ko" => new CultureInfo("ko-KR"),
            "en" => new CultureInfo("en-US"),
            _ => _osUICulture,                 // "system": follow the OS (neutral English fallback)
        };
        Strings.Culture = lang == "system" ? null : c;
        CultureInfo.CurrentUICulture = c;
        CultureInfo.DefaultThreadCurrentUICulture = c;
    }

    /// <summary>Live-applies a language change: re-cultures, rebuilds the tray menu, and drops open
    /// windows so they recreate (re-evaluating their x:Static strings) in the new language. Transient
    /// capture windows are created per use, so they pick up the new language automatically.</summary>
    private void ApplyLanguageChange()
    {
        ApplyCulture(Settings.Current.Language);
        _tray?.RebuildMenu();
        _inbox?.Close();
        _compose?.Close();
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Headless verification of the capture → save → sidecar → Markdown pipeline (no UI, no store mutation).
        if (e.Args.Any(a => string.Equals(a, "--selftest", StringComparison.OrdinalIgnoreCase)))
        {
            RunSelfTestAndExit();
            return;
        }

        // Dev hook: render the app mark to a multi-size shotlog.ico + review PNGs, then exit.
        // Usage: ShotLog.exe --genicon <outputDir>
        if (e.Args.Any(a => string.Equals(a, "--genicon", StringComparison.OrdinalIgnoreCase)))
        {
            RunGenIconAndExit(e.Args);
            return;
        }

        // Dev hook: render the MSIX visual assets + Store promo art, then exit.
        // Usage: ShotLog.exe --genassets <imagesDir> [promoDir]
        if (e.Args.Any(a => string.Equals(a, "--genassets", StringComparison.OrdinalIgnoreCase)))
        {
            RunGenAssetsAndExit(e.Args);
            return;
        }

        // Dev hook: seed sample captures, render the main windows to Store listing screenshots, then exit.
        // Usage: ShotLog.exe --screens <outputDir>
        if (e.Args.Any(a => string.Equals(a, "--screens", StringComparison.OrdinalIgnoreCase)))
        {
            RunScreensAndExit(e.Args);
            return;
        }

        // From here on the app is resident, so it needs a floor under it. Registered after the
        // dev hooks above, which report through their own logs and exit.
        InstallCrashHandlers();

        _single = new SingleInstance("ShotLog.SingleInstance.4af19c3e");
        if (!_single.IsFirstInstance)
        {
            _single.SignalFirstInstance();
            Shutdown();
            return;
        }
        _single.SecondInstanceRequested += (_, __) => Dispatcher.Invoke(ShowInbox);

        Settings = new SettingsStore();
        Settings.Load();
        ApplyCulture(Settings.Current.Language);
        EnsureDefaults();

        Captures = new CaptureStore();
        Captures.Load();

        AutoStartService.Apply(Settings.Current.AutoStart);

        _tray = new TrayIconService();
        _tray.CaptureMonitorRequested += (_, __) => CaptureInstant();
        _tray.CaptureNoteRequested += (_, __) => CaptureMonitorWithNote();
        _tray.CaptureRegionRequested += (_, __) => CaptureRegion();
        _tray.CaptureWindowRequested += (_, __) => CaptureActiveWindow();
        _tray.CaptureClipboardRequested += (_, __) => CaptureInstantToClipboard();
        _tray.InboxRequested += (_, __) => ShowInbox();
        _tray.ComposeRequested += (_, __) => ShowCompose();
        _tray.SettingsRequested += (_, __) => ShowSettings();
        _tray.ExitRequested += (_, __) => Shutdown();
        _tray.Show();

        RegisterHotkeys();
    }

    /// <summary>
    /// The app had no floor under it: nothing subscribed to any of the three unhandled-exception
    /// events, so a fault in a UI handler left no trace whatsoever. Some paths happened to survive —
    /// the capture flows wrap everything in their own catch, which absorbs a fault raised while a
    /// window loads and then blames it on the capture — but survival by accident, unrecorded, is not
    /// a floor. Paths without such a catch (a click handler, a binding callback) get no such luck.
    ///
    /// So: record every escape to %APPDATA%\ShotLog\crash.log, and mark the dispatcher's Handled to
    /// keep the tray alive on purpose rather than by coincidence. Staying up is the right trade here —
    /// the stores are fail-soft and never throw, so an abandoned UI action leaves nothing corrupt
    /// behind, while a vanished tray icon silently costs the user every hotkey until they notice.
    /// </summary>
    private void InstallCrashHandlers()
    {
        DispatcherUnhandledException += (_, args) =>
        {
            LogCrash("dispatcher", args.Exception);
            NotifyCrash();
            args.Handled = true;   // keep the tray alive
        };

        // Nothing can be rescued here — the runtime is already tearing down. Leave a record.
        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
            LogCrash("appdomain", args.ExceptionObject as Exception);

        System.Threading.Tasks.TaskScheduler.UnobservedTaskException += (_, args) =>
        {
            LogCrash("task", args.Exception);
            args.SetObserved();
        };
    }

    private static void LogCrash(string source, Exception? ex)
    {
        try
        {
            string dir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ShotLog");
            Directory.CreateDirectory(dir);
            string path = Path.Combine(dir, "crash.log");
            // A fault on a repeating event must not fill the disk.
            try { if (File.Exists(path) && new FileInfo(path).Length > 256 * 1024) File.Delete(path); }
            catch { /* best-effort */ }
            File.AppendAllText(path,
                $"---- {DateTimeOffset.Now:yyyy-MM-dd HH:mm:ss} [{source}]{Environment.NewLine}{ex}{Environment.NewLine}{Environment.NewLine}");
        }
        catch { /* best-effort: the crash logger must never crash */ }
    }

    private bool _crashNotified;

    /// <summary>Tells the user once per session that something broke and where to look. Once, because
    /// a fault on a repeating event would otherwise notify on every occurrence.</summary>
    private void NotifyCrash()
    {
        if (_crashNotified) return;
        _crashNotified = true;
        try { _tray?.Notify("ShotLog", Strings.Notify_Crash); } catch { }
    }

    private void RegisterHotkeys()
    {
        _hotkeys?.Dispose();
        var mgr = new HotkeyManager();
        _hotkeys = mgr;
        var s = Settings.Current;
        var conflicted = new List<string>();
        var malformed = new List<string>();

        void Register(string gesture, Action action)
        {
            // Blank is the user turning this hotkey off in Settings, not a gesture we failed to
            // read. Reporting it as malformed would nag about a choice they made on purpose.
            if (string.IsNullOrWhiteSpace(gesture)) return;

            switch (mgr.TryRegister(gesture, () => Dispatcher.Invoke(action)))
            {
                case HotkeyManager.RegisterResult.Conflict: conflicted.Add(gesture); break;
                case HotkeyManager.RegisterResult.BadGesture: malformed.Add(gesture); break;
            }
        }

        Register(s.InstantHotkey, CaptureInstant);
        Register(s.NoteHotkey, CaptureMonitorWithNote);
        Register(s.RegionHotkey, CaptureRegion);
        Register(s.WindowHotkey, CaptureActiveWindow);
        Register(s.ClipboardHotkey, CaptureInstantToClipboard);
        Register(s.InboxHotkey, ShowInbox);

        // Re-registration is also the moment the gestures can have changed, so refresh what the
        // tray menu advertises from the same place.
        _tray?.SetHotkeyLabels(new TrayHotkeyLabels(
            s.InstantHotkey, s.NoteHotkey, s.RegionHotkey, s.WindowHotkey, s.ClipboardHotkey, s.InboxHotkey));

        // Two different problems with two different fixes, so don't tell the user it's the one
        // it isn't: "another app took it" is wrong advice for a gesture that never parsed.
        if (conflicted.Count > 0) NotifyHotkeysFailed(conflicted);
        if (malformed.Count > 0) NotifyHotkeysMalformed(malformed);
    }

    /// <summary>
    /// Whether this process currently owns the chord — so the settings window can say "the same as
    /// your Region hotkey" instead of blaming a stranger for the user's own binding. Asks the
    /// manager, not AppSettings: the setting still names a gesture that failed to register.
    /// </summary>
    public static bool HoldsChord(uint mods, uint vk)
    {
        var mgr = (Current as App)?._hotkeys;
        if (mgr == null) return false;
        foreach (var (m, v) in mgr.RegisteredChords)
            if (m == mods && v == vk) return true;
        return false;
    }

    /// <summary>Releases the global chords so a hotkey recorder can see the keystrokes. Best-effort:
    /// a settings window that throws on focus would be worse than a stale registration.</summary>
    public static void SuspendHotkeys()
    {
        try { (Current as App)?._hotkeys?.Suspend(); } catch { }
    }

    /// <summary>Puts them back, reporting any the OS would not return (another app claimed one while
    /// we were away). Silence there would look exactly like ShotLog ignoring a keypress.</summary>
    public static void ResumeHotkeys()
    {
        try
        {
            var failed = (Current as App)?._hotkeys?.Resume();
            if (failed is { Count: > 0 }) (Current as App)?.NotifyHotkeysFailed(failed.ToList());
        }
        catch { }
    }

    /// <summary>
    /// A gesture the parser can't read — no other app is involved, so the "already taken" wording
    /// would send the user hunting for a conflict that isn't there. Settings refuses to save one,
    /// so reaching here means a hand-edited settings.json, or a gesture that was legal under an
    /// older build's rules (a bare key, before modifiers were required).
    /// Best-effort, for the same reason as NotifyHotkeysFailed.
    /// </summary>
    private void NotifyHotkeysMalformed(List<string> gestures)
    {
        try
        {
            _tray?.Notify("ShotLog",
                string.Format(Strings.Notify_HotkeyMalformedFormat, string.Join(", ", gestures)));
        }
        catch { }
    }

    /// <summary>
    /// A gesture another app already owns comes back from RegisterHotKey as a plain false —
    /// no exception, no callback, nothing. Left unreported it just looks like ShotLog ignoring
    /// a keypress, so name the gestures that did not take. Best-effort: startup (and a settings
    /// save, which re-registers) must never fail over a notification.
    /// </summary>
    private void NotifyHotkeysFailed(List<string> gestures)
    {
        try
        {
            _tray?.Notify("ShotLog",
                string.Format(Strings.Notify_HotkeyFailedFormat, string.Join(", ", gestures)));
        }
        catch { }
    }

    // ---- preset helpers ----

    private void EnsureDefaults()
    {
        var s = Settings.Current;
        if (s.Presets.Count == 0)
        {
            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), "ShotLog");
            s.Presets.Add(new Preset
            {
                Id = Guid.NewGuid().ToString("N"),
                Name = Strings.Common_DefaultPreset,
                FolderPath = folder,
                Color = "#5AA0FF",
            });
        }
        if (string.IsNullOrEmpty(s.ActivePresetId) || s.Presets.All(p => p.Id != s.ActivePresetId))
            s.ActivePresetId = s.Presets[0].Id;
        Settings.Save();
    }

    public static Preset ActivePreset()
    {
        var s = Settings.Current;
        return s.Presets.FirstOrDefault(p => p.Id == s.ActivePresetId) ?? s.Presets[0];
    }

    /// <summary>
    /// The post-capture line. It normally teaches the memo hotkey, which is the one channel that
    /// reaches a user who only knows the instant one — but that hotkey can now be turned off, and
    /// interpolating an empty gesture leaves "saved (add note )", a sentence pointing nowhere.
    /// </summary>
    private static string SavedNotification(string presetName, string fileName)
    {
        string note = Settings.Current.NoteHotkey;
        return string.IsNullOrWhiteSpace(note)
            ? string.Format(Strings.Notify_SavedNoHotkeyFormat, presetName, fileName)
            : string.Format(Strings.Notify_SavedFormat, presetName, fileName, note);
    }

    public static string ExportRoot()
    {
        var r = Settings.Current.ExportRoot;
        if (!string.IsNullOrWhiteSpace(r)) return r;
        return Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "ShotLog-export");
    }

    // ---- capture flows ----

    /// <summary>Hotkey → capture the active monitor and save straight to the active preset (no UI, no focus steal).</summary>
    private void CaptureInstant()
    {
        string folder = "";   // remembered for the failure message; "" = we never got that far
        try
        {
            var shot = _capture.CaptureActiveMonitor();
            try
            {
                var preset = ActivePreset();
                folder = preset.FolderPath;
                var at = DateTimeOffset.Now;
                string path = CaptureIO.SavePng(shot.Image, preset.FolderPath, at);
                var rec = new CaptureRecord
                {
                    Id = Guid.NewGuid().ToString("N"),
                    CapturedAt = at,
                    ImagePath = path,
                    PresetId = preset.Id,
                    PresetName = preset.Name,
                    Tags = new(preset.DefaultTags),
                };
                Captures.Add(rec);
                Captures.Save();
                if (Settings.Current.SidecarEnabled) CaptureIO.WriteSidecar(rec);
                if (Settings.Current.NotifyOnCapture)
                    _tray?.Notify("ShotLog", SavedNotification(preset.Name, Path.GetFileName(path)));
                _inbox?.ReloadIfVisible();
            }
            finally
            {
                shot.Image.Dispose();
            }
        }
        catch
        {
            // Still never rethrows — a hotkey must not crash the app. But it must not swallow the
            // whole capture either: the dominant real cause is a preset folder that has gone away
            // (drive unplugged, folder deleted, permission revoked), which throws out of SavePng's
            // CreateDirectory. Silent meant the user pressed the hotkey forever, got nothing, and
            // had no way to learn why. Name the folder so the fix is obvious.
            if (string.IsNullOrEmpty(folder)) NotifyCaptureFailed();
            else NotifySaveFailed(folder);
        }
    }

    /// <summary>Hotkey → capture the active monitor straight to the clipboard (no save, no UI).</summary>
    private void CaptureInstantToClipboard()
    {
        try
        {
            var shot = _capture.CaptureActiveMonitor();
            try
            {
                // The clipboard is routinely held by another app (clipboard managers, RDP, Office).
                // Announcing "captured to the clipboard" regardless left the user pasting whatever
                // was there before and blaming the paste. A failure is reported even when the
                // success chirp is switched off — NotifyOnCapture gates good news, not bad.
                if (ClipboardHelper.CopyImage(shot.Image))
                {
                    if (Settings.Current.NotifyOnCapture)
                        _tray?.Notify("ShotLog", Strings.Notify_Clipboard);
                }
                else
                {
                    NotifyClipboardFailed();
                }
            }
            finally { shot.Image.Dispose(); }
        }
        catch { /* never crash on a hotkey */ }
    }

    private void CaptureMonitorWithNote()
    {
        try
        {
            var shot = _capture.CaptureActiveMonitor();
            // QuickNote takes ownership of the bitmap (disposes it on close).
            OpenQuickNote(shot.Image);
        }
        catch { NotifyCaptureFailed(); }
    }

    private void CaptureRegion()
    {
        try
        {
            var shot = _capture.CaptureActiveMonitor();
            try
            {
                var win = new RegionSelectWindow(shot);
                bool ok = win.ShowDialog() == true && win.Result != null;
                if (ok) OpenQuickNote(win.Result!);
            }
            finally
            {
                shot.Image.Dispose();
            }
        }
        catch { NotifyCaptureFailed(); }
    }

    private void CaptureActiveWindow()
    {
        try
        {
            var bmp = _capture.CaptureActiveWindow();
            // null = no foreground window, or its rect was unusable. An explicit user action that
            // does nothing at all is indistinguishable from a broken hotkey, so say so.
            if (bmp != null) OpenQuickNote(bmp);
            else NotifyCaptureFailed();
        }
        catch { NotifyCaptureFailed(); }
    }

    private void OpenQuickNote(System.Drawing.Bitmap bmp)
    {
        var w = new QuickNoteWindow(bmp, Settings, Captures);
        w.Saved += () => _inbox?.ReloadIfVisible();
        w.Show();
        w.Activate();
    }

    /// <summary>
    /// Surface a capture failure to the user. Unlike the instant/clipboard hotkey flows
    /// (which stay silent so a hotkey never nags), the memo/region/window flows are
    /// explicit user actions, so a swallowed exception should not leave them wondering.
    /// Best-effort: must never throw back into a capture handler's catch.
    /// </summary>
    private void NotifyCaptureFailed()
    {
        try { _tray?.Notify("ShotLog", Strings.Notify_CaptureFailed); } catch { }
    }

    /// <summary>
    /// The capture worked but writing it to <paramref name="folder"/> did not. Reported even from the
    /// instant hotkey, and never gated on NotifyOnCapture: that toggle silences the success chirp, and
    /// a user who turned it off still needs to know their captures are going nowhere.
    /// Best-effort: must never throw back into a capture handler's catch.
    /// </summary>
    private void NotifySaveFailed(string folder)
    {
        try { _tray?.Notify("ShotLog", string.Format(Strings.Notify_SaveFailedFormat, folder)); } catch { }
    }

    /// <summary>
    /// The capture worked but the clipboard refused it — a different outcome from a failed capture,
    /// and one the user must hear about, since the next paste will silently produce stale content.
    /// Best-effort: must never throw back into a capture handler's catch.
    /// </summary>
    private void NotifyClipboardFailed()
    {
        try { _tray?.Notify("ShotLog", Strings.Clipboard_CopyFailed); } catch { }
    }

    // ---- management windows (single live instance each) ----

    private void ShowInbox()
    {
        if (_inbox == null)
        {
            _inbox = new InboxWindow(Settings, Captures);
            _inbox.ComposeRequested += ShowCompose;
            _inbox.Closed += (_, __) => _inbox = null;
        }
        _inbox.ReloadList();
        ShowWindow(_inbox);
    }

    private void ShowCompose()
    {
        if (_compose == null)
        {
            _compose = new ComposeWindow(Settings, Captures);
            _compose.Closed += (_, __) => _compose = null;
        }
        _compose.ReloadData();
        ShowWindow(_compose);
    }

    private void ShowSettings()
    {
        if (_settings == null)
        {
            _settings = new SettingsWindow(Settings);
            _settings.Saved += () =>
            {
                RegisterHotkeys();
                AutoStartService.Apply(Settings.Current.AutoStart);
                if (Settings.Current.Language != _currentLang) ApplyLanguageChange();
                _inbox?.ReloadIfVisible();
            };
            _settings.Closed += (_, __) => _settings = null;
        }
        ShowWindow(_settings);
    }

    private static void ShowWindow(Window w)
    {
        if (!w.IsVisible) w.Show();
        if (w.WindowState == WindowState.Minimized) w.WindowState = WindowState.Normal;
        w.Activate();
        w.Topmost = true;
        w.Topmost = false;
    }

    /// <summary>
    /// Headless verification of the capture → save PNG → sidecar → Markdown export pipeline.
    /// Every step is asserted, not merely printed: this log is the project's only verification gate,
    /// so it has to be able to report failure. RESULT=OK is written only when every check passed;
    /// otherwise RESULT=FAIL lists what broke. Several steps below swallow their own errors
    /// (WriteSidecar, the stores), which is exactly why their effects are checked here instead.
    /// Runs before the stores are constructed (see OnStartup), so App.Settings / App.Captures are
    /// still null on this path — nothing reached from here may read them.
    /// </summary>
    private void RunSelfTestAndExit()
    {
        var sb = new StringBuilder();
        var failures = new List<string>();
        void Check(bool ok, string what) { if (!ok) failures.Add(what); }

        string logDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ShotLog");
        try
        {
            // Start from an empty scratch dir so the counts below mean something on a re-run.
            string tmp = Path.Combine(Path.GetTempPath(), "ShotLog-selftest");
            try { if (Directory.Exists(tmp)) Directory.Delete(tmp, recursive: true); } catch { /* best-effort */ }

            var cap = new GdiCaptureService();
            var shot = cap.CaptureActiveMonitor();
            sb.AppendLine($"monitor: {shot.PxWidth}x{shot.PxHeight} px @ scale {shot.Scale}");
            Check(shot.PxWidth > 0 && shot.PxHeight > 0, "monitor geometry is empty");

            string shotsDir = Path.Combine(tmp, "shots");
            var at = DateTimeOffset.Now;
            string png = CaptureIO.SavePng(shot.Image, shotsDir, at);
            shot.Image.Dispose();
            long pngBytes = File.Exists(png) ? new FileInfo(png).Length : 0;
            sb.AppendLine($"png: {png} exists={File.Exists(png)} bytes={pngBytes}");
            Check(File.Exists(png), "png not written");
            Check(pngBytes > 0, "png is empty");

            var rec = new CaptureRecord
            {
                Id = Guid.NewGuid().ToString("N"),
                CapturedAt = at,
                ImagePath = png,
                PresetId = "selftest",
                PresetName = "셀프테스트",
                Memo = "셀프테스트 메모\n둘째 줄",
                Tags = new() { "테스트", "캡처" },
            };
            CaptureIO.WriteSidecar(rec);
            string side = Path.ChangeExtension(png, ".md");
            sb.AppendLine($"sidecar: {side} exists={File.Exists(side)}");
            Check(File.Exists(side), "sidecar not written");

            string outRoot = Path.Combine(tmp, "export");
            var res = MarkdownExporter.Export(new[] { rec }, "셀프 테스트 기록", outRoot, new ExportOptions { IncludeFrontMatter = false });
            sb.AppendLine($"markdown: {res.MarkdownPath} exists={File.Exists(res.MarkdownPath)} images={res.ImageCount}");
            Check(File.Exists(res.MarkdownPath), "markdown not written");
            Check(res.ImageCount == 1, $"expected 1 exported image, got {res.ImageCount}");

            bool parsed = HotkeyManager.TryParse("Ctrl+Alt+S", out _, out _);
            bool bareRejected = !HotkeyManager.TryParse("S", out _, out _);
            sb.AppendLine($"hotkey parse Ctrl+Alt+S = {parsed}, bare \"S\" rejected = {bareRejected}");
            Check(parsed, "hotkey gesture failed to parse");
            // Regressing this hands ShotLog every press of one key, in every app, system-wide.
            Check(bareRejected, "a bare key was accepted as a global hotkey");

            // The recorder's emit path. It writes what TryParse reads, so the two are checked as a
            // pair — a drift here binds the user to a chord they didn't press, silently.
            string? canon = HotkeyManager.Canonicalize(ModifierKeys.Alt | ModifierKeys.Control, Key.S);
            sb.AppendLine($"hotkey canonicalize (Alt|Control, S) = {canon ?? "(null)"}");
            Check(canon == "Ctrl+Alt+S", $"canonical modifier order drifted: {canon ?? "(null)"}");
            Check(canon != null && HotkeyManager.TryParse(canon, out _, out _), "a canonical gesture failed to parse back");

            // A recorded bare key must round-trip to a rejection, not to a binding. Key.ToString()
            // on an out-of-range value yields a number, which TryParseKey's digit sugar would turn
            // into D0 — the Enum.IsDefined guard in Canonicalize is what stops that.
            string? bareCanon = HotkeyManager.Canonicalize(ModifierKeys.None, Key.S);
            Check(bareCanon != null && !HotkeyManager.TryParse(bareCanon, out _, out _),
                  "a bare recorded key round-tripped as a hotkey");
            Check(HotkeyManager.Canonicalize(ModifierKeys.Control, (Key)9999) == null,
                  "an undefined key was given a name");

            Check(HotkeyManager.TryParse("Ctrl+Alt+Shift+D1", out _, out _), "canonical digit gesture failed to parse");
            Check(HotkeyManager.TryParse("Win+Shift+OemQuestion", out _, out _), "Win/Oem gesture failed to parse");

            // Empty means "this hotkey is off". It must stay unparseable (that is the parser's
            // contract) while the callers treat it as a skip rather than as a malformed gesture.
            Check(!HotkeyManager.TryParse("", out _, out _), "an empty gesture parsed as a hotkey");
            Check(!HotkeyManager.IsAvailable(""), "the probe accepted an unparseable gesture");
            // Logged, not asserted: a live probe answers about whatever else is running on this
            // machine, and a gate that flaps is worse than no gate.
            sb.AppendLine($"hotkey probe Ctrl+Alt+Shift+F13 available = {HotkeyManager.IsAvailable("Ctrl+Alt+Shift+F13")}");

            // Store file mechanics, exercised against the scratch dir — never the real stores.
            // These two are what stand between a corrupt file and a deleted one, and neither
            // reports its own failure at runtime, so this is the only place they get checked.
            string storeDir = Path.Combine(tmp, "store");
            Directory.CreateDirectory(storeDir);
            string probe = Path.Combine(storeDir, "probe.json");

            Check(StoreFile.WriteAtomic(probe, "{\"v\":1}"), "atomic first write failed");
            Check(File.Exists(probe) && File.ReadAllText(probe) == "{\"v\":1}", "atomic first write wrote wrong content");
            Check(StoreFile.WriteAtomic(probe, "{\"v\":2}"), "atomic overwrite failed");
            Check(File.ReadAllText(probe) == "{\"v\":2}", "atomic overwrite wrote wrong content");
            Check(!File.Exists(probe + ".tmp"), "atomic write left a .tmp behind");

            StoreFile.BackupCorrupt(probe);
            var baks = Directory.GetFiles(storeDir, "probe.corrupt-*.bak");
            Check(baks.Length == 1, $"expected 1 corrupt backup, got {baks.Length}");
            Check(baks.Length == 1 && File.ReadAllText(baks[0]) == "{\"v\":2}", "corrupt backup lost the original content");
            Check(File.Exists(probe), "corrupt backup removed the original");
            sb.AppendLine($"store: atomic write ok, evacuation ok (baks={baks.Length})");

            if (File.Exists(res.MarkdownPath))
            {
                string md = File.ReadAllText(res.MarkdownPath);
                sb.AppendLine("----- generated markdown -----");
                sb.AppendLine(md);
                // The document is the product here — a file that exists but lost the memo or the
                // image link is a failure the "exists" checks above would happily call a pass.
                Check(md.Contains("셀프테스트 메모"), "memo missing from exported markdown");
                Check(md.Contains("images/"), "image link missing from exported markdown");
                Check(md.Contains("테스트"), "tags missing from exported markdown");
            }

            sb.AppendLine(failures.Count == 0 ? "RESULT=OK" : "RESULT=FAIL " + string.Join(" | ", failures));
        }
        catch (Exception ex)
        {
            sb.AppendLine("RESULT=FAIL " + ex);
        }

        try
        {
            Directory.CreateDirectory(logDir);
            File.WriteAllText(Path.Combine(logDir, "selftest.log"), sb.ToString());
        }
        catch { /* best-effort */ }

        Shutdown();
    }

    /// <summary>Renders shotlog.ico (16…256 px) + review PNGs into the output dir, then exits.</summary>
    private void RunGenIconAndExit(string[] args)
    {
        int idx = Array.FindIndex(args, a => string.Equals(a, "--genicon", StringComparison.OrdinalIgnoreCase));
        string outDir = (idx >= 0 && idx + 1 < args.Length && !args[idx + 1].StartsWith("--"))
            ? args[idx + 1]
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ShotLog", "icon-out");

        var sb = new StringBuilder();
        try
        {
            Directory.CreateDirectory(outDir);
            int[] sizes = { 16, 24, 32, 48, 64, 128, 256 };
            var frames = new List<(int, byte[])>();
            foreach (int sz in sizes)
            {
                using var bmp = AppIconFactory.Render(sz);
                using var ms = new MemoryStream();
                bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                frames.Add((sz, ms.ToArray()));
            }

            string ico = Path.Combine(outDir, "shotlog.ico");
            IcoWriter.Write(ico, frames);
            sb.AppendLine($"ico: {ico} bytes={new FileInfo(ico).Length} frames={frames.Count}");

            using (var p256 = AppIconFactory.Render(256))
                p256.Save(Path.Combine(outDir, "preview-256.png"), System.Drawing.Imaging.ImageFormat.Png);
            SavePreviewStrip(Path.Combine(outDir, "preview-sizes.png"));
            sb.AppendLine("RESULT=OK outDir=" + outDir);
        }
        catch (Exception ex)
        {
            sb.AppendLine("RESULT=FAIL " + ex);
        }

        try
        {
            string logDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ShotLog");
            Directory.CreateDirectory(logDir);
            File.WriteAllText(Path.Combine(logDir, "genicon.log"), sb.ToString());
        }
        catch { /* best-effort */ }

        Shutdown();
    }

    /// <summary>Renders the MSIX logos/tiles/splash + Store promo art, then exits.</summary>
    private void RunGenAssetsAndExit(string[] args)
    {
        int idx = Array.FindIndex(args, a => string.Equals(a, "--genassets", StringComparison.OrdinalIgnoreCase));
        string imagesDir = (idx >= 0 && idx + 1 < args.Length && !args[idx + 1].StartsWith("--"))
            ? args[idx + 1]
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ShotLog", "assets", "Images");
        string promoDir = (idx >= 0 && idx + 2 < args.Length && !args[idx + 2].StartsWith("--"))
            ? args[idx + 2]
            : Path.Combine(Path.GetDirectoryName(imagesDir.TrimEnd('\\', '/')) ?? imagesDir, "promo");

        var sb = new StringBuilder();
        try
        {
            StoreAssetGenerator.Generate(imagesDir, promoDir);
            int images = Directory.GetFiles(imagesDir, "*.png").Length;
            int promo = Directory.GetFiles(promoDir, "*.png").Length;
            sb.AppendLine($"images: {imagesDir} ({images} png)");
            sb.AppendLine($"promo:  {promoDir} ({promo} png)");
            sb.AppendLine("RESULT=OK");
        }
        catch (Exception ex)
        {
            sb.AppendLine("RESULT=FAIL " + ex);
        }

        try
        {
            string logDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ShotLog");
            Directory.CreateDirectory(logDir);
            File.WriteAllText(Path.Combine(logDir, "genassets.log"), sb.ToString());
        }
        catch { /* best-effort */ }

        Shutdown();
    }

    /// <summary>A side-by-side dark/light strip of the icon at several sizes, for visual review.</summary>
    private static void SavePreviewStrip(string path)
    {
        int[] sizes = { 16, 24, 32, 48, 64, 128 };
        const int pad = 18, gap = 18, band = 128;
        int w = pad;
        foreach (int s in sizes) w += s + gap;
        int h = band + pad * 2;

        using var bmp = new System.Drawing.Bitmap(w, h);
        using var g = System.Drawing.Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using (var dark = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(0xFF, 0x0D, 0x11, 0x17)))
            g.FillRectangle(dark, 0, 0, w / 2, h);
        using (var light = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(0xFF, 0xF2, 0xF4, 0xF7)))
            g.FillRectangle(light, w / 2, 0, w - w / 2, h);

        int x = pad;
        foreach (int s in sizes)
        {
            using var ic = AppIconFactory.Render(s);
            g.DrawImage(ic, x, pad + (band - s), s, s);
            x += s + gap;
        }
        bmp.Save(path, System.Drawing.Imaging.ImageFormat.Png);
    }

    /// <summary>Seeds sample captures, renders the main windows onto 1366×768 canvases for the Store listing, then exits.</summary>
    private void RunScreensAndExit(string[] args)
    {
        int idx = Array.FindIndex(args, a => string.Equals(a, "--screens", StringComparison.OrdinalIgnoreCase));
        string outDir = (idx >= 0 && idx + 1 < args.Length && !args[idx + 1].StartsWith("--"))
            ? args[idx + 1]
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ShotLog", "screens");
        // Optional language for localized screenshots: --screens <dir> [ko|en]. Default follows the OS.
        string lang = (idx >= 0 && idx + 2 < args.Length && (args[idx + 2] == "ko" || args[idx + 2] == "en"))
            ? args[idx + 2] : "system";
        ApplyCulture(lang);
        bool en = lang == "en";

        var sb = new StringBuilder();
        try
        {
            Directory.CreateDirectory(outDir);
            string sampleDir = Path.Combine(Path.GetTempPath(), "ShotLog-screens");
            Directory.CreateDirectory(sampleDir);

            // Seed the static stores the windows read from.
            Settings = new SettingsStore();
            Settings.Current.Presets = new()
            {
                new Models.Preset { Id = "p-work", Name = en ? "Work log" : "작업 로그", FolderPath = sampleDir, Color = "#5AA0FF", DefaultTags = new() { en ? "work" : "작업" } },
                new Models.Preset { Id = "p-bug",  Name = en ? "Bug" : "버그",           FolderPath = sampleDir, Color = "#F85149", DefaultTags = new() { en ? "bug" : "버그" } },
                new Models.Preset { Id = "p-idea", Name = en ? "Idea" : "아이디어",       FolderPath = sampleDir, Color = "#7DEFD6", DefaultTags = new() { en ? "idea" : "아이디어" } },
            };
            Settings.Current.ActivePresetId = "p-work";

            Captures = new CaptureStore();
            var seed = en
                ? new (string Label, System.Drawing.Color Tint, string PresetId, string PName, string Memo, string[] Tags)[]
                {
                    ("Dashboard load delay",  System.Drawing.Color.FromArgb(0x5A, 0xA0, 0xFF), "p-bug",  "Bug",      "First load takes 3s+. Suspect a cache miss.", new[] { "bug", "perf" }),
                    ("Checkout flow mockup",  System.Drawing.Color.FromArgb(0x2D, 0xD4, 0xBF), "p-work", "Work log", "Propose cutting 2 steps down to 1.",          new[] { "work", "UX" }),
                    ("Onboarding copy review",System.Drawing.Color.FromArgb(0xE3, 0xB3, 0x41), "p-idea", "Idea",     "Unify the tone of the welcome copy.",         new[] { "idea" }),
                    ("Settings screen layout",System.Drawing.Color.FromArgb(0xF8, 0x51, 0x49), "p-work", "Work log", "Scrollbar covered the button → fixed.",        new[] { "work", "bug" }),
                }
                : new (string Label, System.Drawing.Color Tint, string PresetId, string PName, string Memo, string[] Tags)[]
                {
                    ("대시보드 로딩 지연", System.Drawing.Color.FromArgb(0x5A, 0xA0, 0xFF), "p-bug",  "버그",     "첫 로딩이 3초+ 걸림. 캐시 미스 의심.", new[] { "버그", "성능" }),
                    ("결제 플로우 시안",  System.Drawing.Color.FromArgb(0x2D, 0xD4, 0xBF), "p-work", "작업 로그", "2단계 → 1단계로 단축 제안.",       new[] { "작업", "UX" }),
                    ("온보딩 카피 검토",  System.Drawing.Color.FromArgb(0xE3, 0xB3, 0x41), "p-idea", "아이디어", "환영 문구 톤 통일 필요.",           new[] { "아이디어" }),
                    ("설정 화면 정렬",    System.Drawing.Color.FromArgb(0xF8, 0x51, 0x49), "p-work", "작업 로그", "스크롤바가 버튼에 가림 → 수정함.",   new[] { "작업", "버그" }),
                };
            var now = DateTimeOffset.Now;
            for (int i = 0; i < seed.Length; i++)
            {
                string png = Path.Combine(sampleDir, $"sample-{i}.png");
                using (var s = MakeSampleBitmap(seed[i].Label, seed[i].Tint)) s.Save(png, System.Drawing.Imaging.ImageFormat.Png);
                Captures.Add(new CaptureRecord
                {
                    Id = "s" + i, CapturedAt = now.AddMinutes(-12 * i), ImagePath = png,
                    PresetId = seed[i].PresetId, PresetName = seed[i].PName, Memo = seed[i].Memo, Tags = new(seed[i].Tags),
                });
            }

            var inbox = new InboxWindow(Settings, Captures);
            ShotWindow(inbox, () => inbox.ReloadList(), outDir, "01-inbox.png", sb);

            var compose = new ComposeWindow(Settings, Captures);
            ShotWindow(compose, () => compose.ReloadData(), outDir, "02-compose.png", sb);

            var settingsWin = new SettingsWindow(Settings);
            ShotWindow(settingsWin, null, outDir, "03-settings.png", sb);

            var quick = new QuickNoteWindow(MakeSampleBitmap(en ? "Checkout flow mockup" : "결제 플로우 시안", System.Drawing.Color.FromArgb(0x2D, 0xD4, 0xBF)), Settings, Captures);
            ShotWindow(quick, null, outDir, "04-quicknote.png", sb);

            sb.AppendLine("RESULT=OK outDir=" + outDir);
        }
        catch (Exception ex)
        {
            sb.AppendLine("RESULT=FAIL " + ex);
        }

        try
        {
            string logDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ShotLog");
            Directory.CreateDirectory(logDir);
            File.WriteAllText(Path.Combine(logDir, "screens.log"), sb.ToString());
        }
        catch { /* best-effort */ }

        Shutdown();
    }

    /// <summary>Shows a window off-screen, lets it lay out, renders it, and composites it onto a 1366×768 dark canvas.</summary>
    private static void ShotWindow(Window w, Action? afterShow, string outDir, string file, StringBuilder sb)
    {
        try
        {
            w.WindowStartupLocation = WindowStartupLocation.Manual;
            w.Left = -10000;
            w.Top = -10000;
            w.ShowInTaskbar = false;
            w.Show();
            afterShow?.Invoke();
            w.UpdateLayout();
            w.Dispatcher.Invoke(() => { }, DispatcherPriority.Loaded);
            w.UpdateLayout();

            int pw = Math.Max(1, (int)Math.Ceiling(w.ActualWidth));
            int ph = Math.Max(1, (int)Math.Ceiling(w.ActualHeight));
            var rtb = new RenderTargetBitmap(pw, ph, 96, 96, PixelFormats.Pbgra32);
            rtb.Render(w);
            SaveComposited(rtb, Path.Combine(outDir, file));
            sb.AppendLine($"{file}: {pw}x{ph}");
            w.Close();
        }
        catch (Exception ex)
        {
            sb.AppendLine($"{file}: FAIL {ex.Message}");
        }
    }

    private static void SaveComposited(RenderTargetBitmap shot, string path)
    {
        const int cw = 1366, ch = 768;
        var dv = new DrawingVisual();
        using (var dc = dv.RenderOpen())
        {
            dc.DrawRectangle(new SolidColorBrush(System.Windows.Media.Color.FromRgb(0x0D, 0x11, 0x17)), null, new Rect(0, 0, cw, ch));
            double scale = Math.Min(1.0, Math.Min((cw - 48.0) / shot.PixelWidth, (ch - 48.0) / shot.PixelHeight));
            double dw = shot.PixelWidth * scale, dh = shot.PixelHeight * scale;
            dc.DrawImage(shot, new Rect((cw - dw) / 2, (ch - dh) / 2, dw, dh));
        }
        var outRtb = new RenderTargetBitmap(cw, ch, 96, 96, PixelFormats.Pbgra32);
        outRtb.Render(dv);
        var enc = new PngBitmapEncoder();
        enc.Frames.Add(BitmapFrame.Create(outRtb));
        using var fs = File.Create(path);
        enc.Save(fs);
    }

    /// <summary>A synthetic "app window" image used to populate the sample captures in screenshots.</summary>
    private static System.Drawing.Bitmap MakeSampleBitmap(string label, System.Drawing.Color tint)
    {
        const int w = 1280, h = 800;
        var bmp = new System.Drawing.Bitmap(w, h, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
        var g = System.Drawing.Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        using (var bg = new System.Drawing.Drawing2D.LinearGradientBrush(
                   new System.Drawing.Point(0, 0), new System.Drawing.Point(w, h),
                   System.Drawing.Color.FromArgb(0xFF, 0x12, 0x16, 0x1E),
                   System.Drawing.Color.FromArgb(0xFF, tint.R / 5 + 0x12, tint.G / 5 + 0x12, tint.B / 5 + 0x12)))
            g.FillRectangle(bg, 0, 0, w, h);

        using (var card = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(0xFF, 0x1C, 0x23, 0x2C)))
            g.FillRectangle(card, 80, 90, w - 160, h - 180);
        using (var bar = new System.Drawing.SolidBrush(tint))
            g.FillRectangle(bar, 80, 90, w - 160, 56);
        using (var dot = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(0xCC, 0xFF, 0xFF, 0xFF)))
        {
            g.FillEllipse(dot, 106, 110, 16, 16);
            g.FillEllipse(dot, 134, 110, 16, 16);
            g.FillEllipse(dot, 162, 110, 16, 16);
        }
        using (var title = new System.Drawing.Font("Malgun Gothic", 30, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel))
        using (var white = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(0xFF, 0xE6, 0xED, 0xF3)))
            g.DrawString(label, title, white, 120, 188);
        using (var line = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(0xFF, 0x30, 0x3A, 0x46)))
            for (int r = 0; r < 8; r++)
                g.FillRectangle(line, 120, 252 + r * 46, (w - 320) - (r % 3) * 120, 14);

        g.Dispose();
        return bmp;
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _hotkeys?.Dispose();
        HotkeyManager.DisposeProbe();
        _tray?.Dispose();
        _single?.Dispose();
        base.OnExit(e);
    }
}
