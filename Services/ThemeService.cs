using System;
using System.Linq;
using System.Windows;

namespace ParsEdit.Services;

public sealed class ThemeService
{
    public string Current { get; private set; } = "Light";

    public event EventHandler? ThemeChanged;

    public void Apply(string name)
    {
        // Normalize once and only store the canonical name. Anything that
        // isn't a case-insensitive match for "Dark" is treated as Light, so a
        // bad value in settings.json can never propagate or persist.
        var canonical = string.Equals(name, "Dark", StringComparison.OrdinalIgnoreCase)
            ? "Dark"
            : "Light";

        // Pack URI that explicitly names the ParsEdit assembly so it resolves correctly
        // no matter which assembly is the WPF application entry point.
        var uri = new Uri(
            $"pack://application:,,,/ParsEdit;component/Themes/{canonical}.xaml",
            UriKind.Absolute);

        var dict = new ResourceDictionary { Source = uri };

        var merged = Application.Current.Resources.MergedDictionaries;

        // Remove any previously-loaded theme dictionary (matches by Source filename).
        var stale = merged.FirstOrDefault(d =>
            d.Source is not null &&
            (d.Source.OriginalString.EndsWith("Light.xaml", StringComparison.OrdinalIgnoreCase) ||
             d.Source.OriginalString.EndsWith("Dark.xaml", StringComparison.OrdinalIgnoreCase)));
        if (stale is not null) merged.Remove(stale);

        merged.Insert(0, dict);

        Current = canonical;
        App.Settings.Current.Theme = canonical;
        ThemeChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Toggle() => Apply(Current.Equals("Dark", StringComparison.OrdinalIgnoreCase) ? "Light" : "Dark");
}
