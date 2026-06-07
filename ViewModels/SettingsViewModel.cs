using System.Collections.Generic;
using System.Windows.Input;
using ParsEdit.Commands;

namespace ParsEdit.ViewModels;

public sealed class SettingsViewModel : ViewModelBase
{
    public SettingsViewModel()
    {
        var s = App.Settings.Current;
        _theme = s.Theme;
        _fontFamily = s.FontFamily;
        _fontSize = s.FontSize;
        _wordWrap = s.WordWrap;
        _showLineNumbers = s.ShowLineNumbers;
        _rtlByDefault = s.RtlByDefault;

        SaveCommand = new RelayCommand(_ => Apply());
    }

    public IReadOnlyList<string> Themes { get; } = new[] { "Light", "Dark" };

    public IReadOnlyList<string> FontFamilies { get; } = new[]
    {
        "Consolas", "Cascadia Mono", "Courier New", "Segoe UI", "Vazirmatn", "Tahoma", "B Nazanin"
    };

    private string _theme;
    public string Theme { get => _theme; set => SetField(ref _theme, value); }

    private string _fontFamily;
    public string FontFamily { get => _fontFamily; set => SetField(ref _fontFamily, value); }

    private double _fontSize;
    public double FontSize { get => _fontSize; set => SetField(ref _fontSize, value); }

    private bool _wordWrap;
    public bool WordWrap { get => _wordWrap; set => SetField(ref _wordWrap, value); }

    private bool _showLineNumbers;
    public bool ShowLineNumbers { get => _showLineNumbers; set => SetField(ref _showLineNumbers, value); }

    private bool _rtlByDefault;
    public bool RtlByDefault { get => _rtlByDefault; set => SetField(ref _rtlByDefault, value); }

    public ICommand SaveCommand { get; }

    private void Apply()
    {
        var s = App.Settings.Current;
        s.Theme = Theme;
        s.FontFamily = FontFamily;
        s.FontSize = FontSize;
        s.WordWrap = WordWrap;
        s.ShowLineNumbers = ShowLineNumbers;
        s.RtlByDefault = RtlByDefault;

        App.Theme.Apply(Theme);
        // Sync the live recent-files list into AppSettings BEFORE serializing,
        // otherwise mid-session opens could be lost on the next disk write.
        App.Recent.Save();
        App.Settings.Save();

        if (App.Current.MainWindow?.DataContext is MainViewModel mvm)
        {
            mvm.FontFamily = FontFamily;
            mvm.FontSize = FontSize;
            mvm.WordWrap = WordWrap;
            mvm.ShowLineNumbers = ShowLineNumbers;
        }
    }
}
