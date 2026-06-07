using System;
using System.IO;
using System.Text.Json;
using ParsEdit.Models;

namespace ParsEdit.Services;

/// <summary>
/// In-memory settings cache backed by a single JSON file on disk.
///
/// File location: <c>%AppData%/ParsEdit/settings.json</c>.
/// Format: indented JSON of <see cref="AppSettings"/>.
///
/// Lifecycle:
///   - <see cref="Load"/> is called once at <c>App.OnStartup</c>. On first run
///     the file is missing → <see cref="Current"/> stays at defaults.
///   - The rest of the app reads and mutates <see cref="Current"/> directly.
///   - <see cref="Save"/> is called from <c>App.OnExit</c> and from
///     <c>SettingsViewModel.Apply()</c> so changes survive a restart.
///
/// All IO is best-effort: errors are swallowed so the UX never fails because
/// the AppData folder is read-only or the JSON file is corrupt. In those
/// cases we fall back to defaults.
/// </summary>
public sealed class SettingsService
{
    private static readonly string Folder =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ParsEdit");

    private static readonly string FilePath = Path.Combine(Folder, "settings.json");

    public AppSettings Current { get; private set; } = new();

    public void Load()
    {
        try
        {
            if (!File.Exists(FilePath)) return;

            var json = File.ReadAllText(FilePath);
            var loaded = JsonSerializer.Deserialize<AppSettings>(json);
            if (loaded is not null) Current = loaded;
        }
        catch
        {
            // Best-effort: keep defaults if the file is missing or invalid.
            Current = new AppSettings();
        }

        // Safety net: anything other than the two known theme names falls back
        // to Light. Without this, a corrupted/edited JSON could force the app
        // into a bad state on every start.
        if (!string.Equals(Current.Theme, "Dark", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(Current.Theme, "Light", StringComparison.OrdinalIgnoreCase))
        {
            Current.Theme = "Light";
        }
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(Folder);
            var json = JsonSerializer.Serialize(Current, new JsonSerializerOptions
            {
                WriteIndented = true
            });
            File.WriteAllText(FilePath, json);
        }
        catch
        {
            // Silent for the student project — settings are a UX nicety, not critical data.
        }
    }
}
