using System;
using System.IO;

namespace ShotLog.Infrastructure;

/// <summary>
/// Shared on-disk mechanics for the two JSON stores (<see cref="SettingsStore"/>, <see cref="CaptureStore"/>).
/// Both obey the same two rules, and both used to get them wrong in the same way:
///  • A file that fails to parse is evacuated (<see cref="BackupCorrupt"/>) before the store falls back to
///    defaults — otherwise the next Save() promotes "corrupt" into "permanently deleted", and the user
///    cannot tell that from a first run.
///  • A save never truncates the live file (<see cref="WriteAtomic"/>): content lands in a sibling .tmp
///    and replaces the target in one step, so a crash mid-write leaves the previous version intact.
/// Everything here is best-effort and never throws — the store IO rule (see CLAUDE.md).
/// </summary>
internal static class StoreFile
{
    /// <summary>
    /// Copies a file that failed to parse aside as <c>&lt;name&gt;.corrupt-&lt;timestamp&gt;.bak</c> so a later
    /// Save() can't erase it for good. No-op when the file doesn't exist (that's a genuine first run).
    /// </summary>
    public static void BackupCorrupt(string filePath)
    {
        try
        {
            if (!File.Exists(filePath)) return;
            string dir = Path.GetDirectoryName(filePath) ?? "";
            string name = Path.GetFileNameWithoutExtension(filePath);
            string bak = Path.Combine(dir, $"{name}.corrupt-{DateTime.Now:yyyyMMdd-HHmmss}.bak");
            File.Copy(filePath, bak, overwrite: true);
        }
        catch
        {
            // best-effort
        }
    }

    /// <summary>
    /// Writes <paramref name="content"/> to <paramref name="filePath"/> without ever leaving it truncated:
    /// writes a sibling .tmp, then swaps it in. Returns false (leaving any existing file untouched) if the
    /// write fails — a failed save must not become a destroyed one.
    /// </summary>
    public static bool WriteAtomic(string filePath, string content)
    {
        string tmp = filePath + ".tmp";
        try
        {
            string? dir = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

            File.WriteAllText(tmp, content);   // UTF-8 without BOM, as the stores have always written

            // File.Replace needs an existing target; a first save just moves the temp into place.
            if (File.Exists(filePath)) File.Replace(tmp, filePath, destinationBackupFileName: null);
            else File.Move(tmp, filePath);
            return true;
        }
        catch
        {
            try { if (File.Exists(tmp)) File.Delete(tmp); } catch { /* best-effort */ }
            return false;
        }
    }
}
