using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using ShotLog.Models;

namespace ShotLog.Infrastructure;

/// <summary>Loads/saves <see cref="AppSettings"/> as JSON under %APPDATA%\ShotLog\. Ported from OrbitDock.</summary>
public sealed class SettingsStore
{
    private static readonly string Dir =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ShotLog");

    public static string FilePath => Path.Combine(Dir, "settings.json");

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() },
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    public AppSettings Current { get; private set; } = new();

    /// <summary>Whether settings.json was already on disk when <see cref="Load"/> ran — i.e. this is
    /// not the first launch. True even if the file turned out corrupt: the user is not new.</summary>
    public bool FileExistedAtLoad { get; private set; }

    public void Load()
    {
        try
        {
            FileExistedAtLoad = File.Exists(FilePath);
            if (FileExistedAtLoad)
            {
                var json = File.ReadAllText(FilePath);
                Current = JsonSerializer.Deserialize<AppSettings>(json, JsonOptions) ?? new AppSettings();
            }
            else
            {
                Current = new AppSettings();
                Save(); // seed-on-first-run
            }
        }
        catch
        {
            // The trap captures.json was pulled out of, still set here: a corrupt settings.json
            // silently became a default one, and App.EnsureDefaults() Save()s on every startup —
            // so the reset was written straight back, taking every preset, hotkey and folder with
            // it, indistinguishable from a first run. Evacuate the bad file so it stays recoverable.
            // Best-effort: Load() must never throw (store IO rule).
            StoreFile.BackupCorrupt(FilePath);
            Current = new AppSettings();
        }
    }

    /// <summary>Best-effort: never throws, and never truncates the live file (see <see cref="StoreFile"/>).</summary>
    public void Save() => StoreFile.WriteAtomic(FilePath, JsonSerializer.Serialize(Current, JsonOptions));
}
