# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this is

ShotLog is a tray-resident Windows screenshot + memo tool (.NET 8, WPF with WinForms interop, English/Korean UI). Global hotkeys capture the screen; each capture is saved as a timestamped PNG plus a record (memo + tags) in a JSON index. Captures can be reviewed in the Inbox and exported as a portable Markdown document. There is no main window — the app lives in the system tray.

It ships on the Microsoft Store as an MSIX package (publisher SlnU): **https://apps.microsoft.com/detail/9PC70G3LNQ8Q**. Release procedure and its traps live in `docs/store/STORE_RELEASE.md`.

## Build & run

```powershell
dotnet build ShotLog.sln                              # build
dotnet run --project src/ShotLog/ShotLog.csproj       # run (launches tray app)
```

Windows-only: targets `net8.0-windows10.0.19041.0` (runtime floor 17763). Uses both `UseWPF` and `UseWindowsForms` (WPF windows + a WinForms `NotifyIcon` tray). Open `ShotLog.sln` in Visual Studio 2022 to debug.

## Verification

Two layers. **Unit tests** (xUnit, `tests/ShotLog.Tests`) cover pure logic — no UI, no `%APPDATA%` stores. Put new pure logic (parsers, path/string calculations, decisions like `OnboardingGuide`) in a WPF-free static class and test it there. The test project matches the app's TFM and references it directly; it is not part of the MSIX.

```powershell
dotnet test tests/ShotLog.Tests/ShotLog.Tests.csproj
```

The pipeline itself is checked by a headless self-test driven by a CLI flag:

```powershell
dotnet run --project src/ShotLog/ShotLog.csproj -- --selftest
```

This runs the full capture → save PNG → write `.md` sidecar → export Markdown pipeline with no UI and no mutation of the real stores, writing the result (including the generated Markdown) to `%APPDATA%\ShotLog\selftest.log`. See `RunSelfTestAndExit()` in `App.xaml.cs`. When changing the capture/save/export pipeline, run `--selftest` and check `RESULT=OK` in that log.

## Architecture

**`App.xaml.cs` is the orchestrator.** It is the tray-resident `Application` entry point. It owns two static stores (`App.Settings`, `App.Captures`), wires the tray menu and global hotkeys to capture flows, and manages the windows. Start here to understand any flow.

**Five capture flows**, each starting from a hotkey or tray item:
- **Instant** (`CaptureInstant`) — captures the cursor's monitor and saves straight to the active preset with no UI and no focus steal. All exceptions are swallowed (a hotkey must never crash the app).
- **Memo** (`CaptureMonitorWithNote`) — captures, then opens `QuickNoteWindow` to add memo/tags before saving.
- **Region** (`CaptureRegion`) — captures, opens `RegionSelectWindow` to crop, then `QuickNoteWindow`.
- **Window** (`CaptureActiveWindow`) — `PrintWindow` of the foreground window, then `QuickNoteWindow`.
- **Clipboard** (`CaptureInstantToClipboard`) — captures to the clipboard only; writes no file and touches no preset.

**Data model** (`Models/`):
- `CaptureRecord` — the authoritative link between a PNG (`ImagePath`) and its note (`Memo`, `Tags`). `PresetName` is denormalized on purpose so a row still reads correctly if the preset is later renamed/deleted.
- `Preset` — a named save destination (folder + accent color + default tags), shown as a chip at capture time.
- `AppSettings` — presets, the six hotkey gesture strings (instant / memo / region / window / clipboard / inbox), export root, and toggles (sidecar, notify, autostart). **An empty gesture means that hotkey is switched off** — `RegisterHotkeys` skips it rather than reporting it as malformed.

**Persistence** — two JSON files under `%APPDATA%\ShotLog\`, each managed by a store with best-effort IO (every read/write is wrapped in try/catch and never throws):
- `settings.json` ↔ `SettingsStore` / `AppSettings`
- `captures.json` ↔ `CaptureStore` / `List<CaptureRecord>`

Records are reference types: mutate one in place, then call `Save()`. Beyond the JSON index there are two derived Markdown outputs:
- **Sidecar** (`CaptureIO.WriteSidecar`) — an optional same-named `.md` written next to each PNG so the memo is visible in Explorer.
- **Export** (`MarkdownExporter`) — bundles selected captures into a folder of standard Markdown plus a sibling `images/` copy, deliberately platform-neutral (renders in GitHub / VS Code / Obsidian). `BuildPreview` produces the same text without copying files, for the live preview pane.

**Capture backend is abstracted** behind `ICaptureService`. The only implementation is `GdiCaptureService` (GDI `CopyFromScreen` + `PrintWindow`). The interface exists so a `Windows.Graphics.Capture` backend (for exclusive-fullscreen games, which can come back black under GDI) can be slotted in later. `MonitorShot` carries pixel geometry + DPI scale so a region can be cropped from a full-monitor capture.

**Native interop** lives in `Infrastructure/Native.cs` (P/Invoke). `MonitorHelper` resolves the cursor's monitor geometry in **physical pixels for capture** and **DIPs for window placement** — keep that distinction when touching capture or window positioning. `HotkeyManager` registers global hotkeys against a message-only window and parses gesture strings like `"Ctrl+Alt+S"`. It also emits them (`Canonicalize`, kept beside `TryParse` so the two vocabularies cannot drift), probes whether a chord is free (`IsAvailable`, on its own static probe window), and can hand the whole set back to the OS and take it again (`Suspend`/`Resume`).

**Hotkeys are recorded, not typed.** `Settings/HotkeyBox.xaml` is the field: it captures a real key press and writes a canonical gesture string, so `SettingsWindow` still reads and writes plain strings. The control is deliberately dumb — all policy (duplicate detection, availability probing, excluding chords this process already owns) lives in `SettingsWindow.RevalidateHotkeys`, which walks `HotkeyFields()`. Two rules there are load-bearing:
- **Recording suspends the global hotkeys** (`App.SuspendHotkeys` / `ResumeHotkeys`, driven from `HotkeyBox.BeginRecording` / `EndRecording`). `RegisterHotKey` routes a registered chord to its owning window and never delivers it to the focused one, so without this you cannot re-bind a hotkey you already use — pressing it fires a capture over the settings window instead. It is scoped to the seconds a field is armed, *not* to the settings window's lifetime: that window is modeless and can sit open indefinitely. `EndRecording` is the single exit so the chords always come back.
- **Duplicates are judged before the probe.** This process's own chords would otherwise come back "in use by another app" — hence `App.HoldsChord`, which asks the manager for what is actually registered rather than trusting `AppSettings` (they diverge whenever a registration failed).

**Lifecycle infrastructure** (`Infrastructure/`):
- `SingleInstance` — named-mutex single instance; a second launch signals the first to show the Inbox instead of starting a new process.
- **Onboarding** (`Onboarding/`) — `WelcomeWindow` opens once on first run (`AppSettings.HasSeenWelcome`; users whose settings.json predates the flag are absorbed as seen via `SettingsStore.FileExistedAtLoad`) and again from the tray's "Hotkeys & Tips". It asks the user to press the real memo hotkey; `App` tells it a capture was saved (`MarkCaptured`). The same `HotkeyGuide` table is the empty-Inbox state — from the second launch on, SingleInstance opens the Inbox, so that is where a user who skipped the welcome lands. Only gestures this process actually holds (`App.TryGesture` → `HoldsChord`) are offered as "press this".
- `AutoStartService` — start-with-Windows, with the backend chosen **at runtime**: packaged (MSIX/Store) builds use the `windows.startupTask` extension, because the HKCU `Run` key is virtualized inside the container and would never actually launch; unpackaged (dev/portable) builds use the HKCU `Run` key. A user who disables the task in Task Manager locks it (`DisabledByUser`) and it cannot be re-enabled programmatically — the Settings checkbox goes disabled instead.
- `TrayIconService` — the `NotifyIcon` and its context menu, surfaced to `App` as events.

## UI conventions

- Feature folders, each with XAML windows: `Capture/`, `Compose/`, `Inbox/`, `Onboarding/`, `Settings/`. Management windows (Inbox, Compose, Settings) are kept as a single live instance each by `App`.
- No MVVM framework. Windows are mostly code-behind; the few `*VM` classes (`ComposeItemVM`, `InboxItemVM`, `PresetEditVM`) are lightweight item view-models, not a full MVVM stack.
- **All user-facing strings are localized (English + Korean), never hard-coded.** They live in one key table in `_gen_strings.py`, which generates `Resources/Strings.resx` (neutral = English), `Strings.ko.resx` and the typed `Strings` accessor — so the three can never drift. To add a string: add the `(key, english, korean)` row, re-run `python _gen_strings.py`, then use `Strings.Your_Key`. Never hand-edit the generated files. Language is switchable at runtime in Settings; because WPF `x:Static` bindings do not re-evaluate, `App.ApplyLanguageChange` rebuilds the tray menu and closes open windows so they recreate in the new language.

## Gotchas

- **Bitmap ownership.** Captured `System.Drawing.Bitmap`s must be disposed exactly once. Instant capture disposes in a `finally`; `QuickNoteWindow` and `RegionSelectWindow` take ownership and dispose on close. When adding a flow that creates or passes a bitmap, be explicit about who disposes it.
- **Mosaic / blur rewrite the pixels, they do not cover them.** `AnnotationWindow` writes them into its `WriteableBitmap` background via `Redactor` (pure, unit-tested). Never re-implement them as an element on the `InkCanvas`: children are selectable, so the Select tool could drag the patch aside, and the hidden content would still be under it in the baked PNG.
- **Never throw on a hotkey or on store IO** — the codebase deliberately swallows these; follow that pattern rather than adding throwing paths to capture handlers or `Load`/`Save`.
- Several infra files (`SettingsStore`, `HotkeyManager`, `AutoStartService`) were ported from a prior project ("OrbitDock") and note it in comments.
- `design/mockup.html` is a static HTML design reference, not part of the build.
