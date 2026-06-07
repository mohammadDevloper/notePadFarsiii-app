using System.Collections.Generic;

namespace ParsEdit.Models;

/// <summary>
/// All user-tunable settings, serialized to JSON under
/// <c>%AppData%/ParsEdit/settings.json</c>.
/// </summary>
public sealed class AppSettings
{
    // These defaults are also the contract for a first-run user (no settings.json).
    public string Theme { get; set; } = "Light";           // "Light" | "Dark" — default Light
    public bool WordWrap { get; set; } = true;             // default ON
    public bool ShowLineNumbers { get; set; } = true;
    public string FontFamily { get; set; } = "Consolas";
    public double FontSize { get; set; } = 14;             // also the default zoom level
    public bool RtlByDefault { get; set; } = true;         // open new tabs as RTL
    public List<string> RecentFiles { get; set; } = new(); // capped at 10 by RecentFilesService
}
