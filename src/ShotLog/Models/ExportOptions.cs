namespace ShotLog.Models;

/// <summary>Where (if anywhere) each capture's timestamp is rendered in the exported document.</summary>
public enum TimestampMode
{
    /// <summary>A section heading above the memo/image (## 2026-07-05 14:07:03).</summary>
    Heading,
    /// <summary>A small italic caption directly under the image.</summary>
    Caption,
    /// <summary>Not shown at all; captures are separated by a horizontal rule.</summary>
    None,
}

/// <summary>
/// Rendering options for <see cref="ShotLog.Infrastructure.MarkdownExporter"/>, shared by the Markdown and
/// HTML paths so the two can't drift. Bundled into one record to keep the exporter signatures small.
/// </summary>
public sealed record ExportOptions
{
    /// <summary>Emit a YAML front-matter block (title/date/tags) at the top.</summary>
    public bool IncludeFrontMatter { get; init; }

    /// <summary>Downscale width in px for exported/rendered images; 0 = keep original.</summary>
    public int ImageWidth { get; init; }

    /// <summary>Where each capture's timestamp appears.</summary>
    public TimestampMode Timestamp { get; init; } = TimestampMode.Heading;

    /// <summary>.NET date/time format string for the timestamp (e.g. "yyyy-MM-dd HH:mm:ss").</summary>
    public string TimestampFormat { get; init; } = "yyyy-MM-dd HH:mm:ss";
}
