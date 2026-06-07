using System.Windows;
using ParsEdit.Services;
using ParsEdit.ViewModels;
using ParsEdit.Views;

namespace ParsEdit;

public partial class App : Application
{
    public static SettingsService Settings { get; } = new();
    public static RecentFilesService Recent { get; } = new();
    public static ThemeService Theme { get; } = new();
    public static DialogService Dialogs { get; } = new();
    public static FileService Files { get; } = new();
    public static SyntaxService Syntax { get; } = new();

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        Settings.Load();
        Recent.Load();
        Theme.Apply(Settings.Current.Theme);

        var vm = new MainViewModel();
        var win = new MainWindow { DataContext = vm };
        vm.AttachWindow(win);

        // Open files passed on command line (optional convenience)
        foreach (var path in e.Args)
        {
            vm.OpenFromPath(path);
        }

        if (vm.Tabs.Count == 0)
        {
            vm.NewCommand.Execute(null);
        }

        win.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        // Order matters: Recent.Save() copies its in-memory list into
        // Settings.Current.RecentFiles; Settings.Save() then serializes Current to JSON.
        Recent.Save();
        Settings.Save();
        base.OnExit(e);
    }
}
