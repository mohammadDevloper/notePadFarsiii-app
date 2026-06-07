using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;

namespace ParsEdit.Services;

/// <summary>
/// Tracks the most recently opened/saved files for the File menu.
/// Capped at 10 items, de-duplicated by path (case-insensitive).
/// Persisted as part of <see cref="ParsEdit.Models.AppSettings"/>.
/// </summary>
public sealed class RecentFilesService
{
    private const int MaxItems = 10;

    public ObservableCollection<string> Items { get; } = new();

    public void Add(string path)
    {
        if (string.IsNullOrWhiteSpace(path)) return;

        // Remove duplicate (case-insensitive) so the new path moves to the top.
        var existing = Items.FirstOrDefault(p => string.Equals(p, path, StringComparison.OrdinalIgnoreCase));
        if (existing is not null) Items.Remove(existing);

        Items.Insert(0, path);

        while (Items.Count > MaxItems)
            Items.RemoveAt(Items.Count - 1);
    }

    public void Remove(string path)
    {
        if (string.IsNullOrWhiteSpace(path)) return;
        var existing = Items.FirstOrDefault(p => string.Equals(p, path, StringComparison.OrdinalIgnoreCase));
        if (existing is not null) Items.Remove(existing);
    }

    public void Clear() => Items.Clear();

    /// <summary>Hydrates the list from settings. Missing files on disk are skipped.</summary>
    public void Load()
    {
        Items.Clear();
        foreach (var p in App.Settings.Current.RecentFiles)
        {
            if (!string.IsNullOrWhiteSpace(p) && File.Exists(p))
                Items.Add(p);
        }
    }

    /// <summary>Flushes the in-memory list back into settings so it persists.</summary>
    public void Save()
    {
        App.Settings.Current.RecentFiles = Items.ToList();
    }
}
