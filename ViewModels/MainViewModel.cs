using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows.Input;
using ParsEdit.Commands;
using ParsEdit.Models;
using ParsEdit.Views;

namespace ParsEdit.ViewModels;

/// <summary>
/// Top-level ViewModel for the main editor window.
///
/// Responsibilities:
///   - Owns the list of open tabs (<see cref="Tabs"/>) and the currently active one.
///   - Exposes commands for every menu/shortcut action (file ops, zoom, theme, search…).
///   - Centralizes the unsaved-changes flow used by both close-tab and close-window.
///   - Computes the status-bar strings (line, column, zoom, wrap, direction, encoding,
///     language, save-state) and re-publishes them via <see cref="RaiseStatusChanged"/>
///     whenever the active tab changes or one of its observable properties changes.
///
/// Lifetime: one instance per <see cref="MainWindow"/>, created in <see cref="App.OnStartup"/>.
/// </summary>
public sealed class MainViewModel : ViewModelBase
{
    private EditorTabViewModel? _activeTab;
    private double _fontSize;
    private string _fontFamily = "Consolas";
    private bool _wordWrap;
    private bool _showLineNumbers;
    private MainWindow? _window;

    public MainViewModel()
    {
        Tabs = new ObservableCollection<EditorTabViewModel>();

        var s = App.Settings.Current;
        _fontSize = s.FontSize;
        _fontFamily = s.FontFamily;
        _wordWrap = s.WordWrap;
        _showLineNumbers = s.ShowLineNumbers;

        NewCommand        = new RelayCommand(_ => NewTab());
        OpenCommand       = new RelayCommand(_ => Open());
        SaveCommand       = new RelayCommand(_ => Save(ActiveTab), _ => ActiveTab is not null);
        SaveAsCommand     = new RelayCommand(_ => SaveAs(ActiveTab), _ => ActiveTab is not null);
        CloseTabCommand   = new RelayCommand(p => CloseTab(p as EditorTabViewModel ?? ActiveTab));
        ExitCommand       = new RelayCommand(_ => App.Current.MainWindow?.Close());

        ToggleRtlCommand  = new RelayCommand(_ => { if (ActiveTab != null) ActiveTab.IsRightToLeft = !ActiveTab.IsRightToLeft; },
                                              _ => ActiveTab is not null);
        ToggleThemeCommand = new RelayCommand(_ => App.Theme.Toggle());

        ZoomInCommand     = new RelayCommand(_ => FontSize = Math.Min(48, FontSize + 1));
        ZoomOutCommand    = new RelayCommand(_ => FontSize = Math.Max(8, FontSize - 1));
        ZoomResetCommand  = new RelayCommand(_ => FontSize = 14);

        FindCommand       = new RelayCommand(_ => OpenFindReplace(false), _ => ActiveTab is not null);
        ReplaceCommand    = new RelayCommand(_ => OpenFindReplace(true), _ => ActiveTab is not null);
        GoToLineCommand   = new RelayCommand(_ => OpenGoToLine(), _ => ActiveTab is not null);

        SettingsCommand   = new RelayCommand(_ => OpenSettings());
        AboutCommand      = new RelayCommand(_ => OpenAbout());
        ShortcutsCommand  = new RelayCommand(_ => OpenShortcuts());

        OpenRecentCommand = new RelayCommand(p => { if (p is string s2) OpenFromPath(s2); });
        ClearRecentCommand = new RelayCommand(_ => App.Recent.Clear(), _ => App.Recent.Items.Count > 0);

        SetLanguageCommand = new RelayCommand(p =>
        {
            if (ActiveTab is null || p is not LanguageInfo li) return;
            ActiveTab.LanguageMode = li;
        });
    }

    public ObservableCollection<EditorTabViewModel> Tabs { get; }

    public EditorTabViewModel? ActiveTab
    {
        get => _activeTab;
        set
        {
            if (SetField(ref _activeTab, value)) RaiseStatusChanged();
        }
    }

    public double FontSize
    {
        get => _fontSize;
        set
        {
            if (SetField(ref _fontSize, value))
            {
                App.Settings.Current.FontSize = value;
                OnPropertyChanged(nameof(StatusZoom));
            }
        }
    }

    public string FontFamily
    {
        get => _fontFamily;
        set { if (SetField(ref _fontFamily, value)) App.Settings.Current.FontFamily = value; }
    }

    public bool WordWrap
    {
        get => _wordWrap;
        set
        {
            if (SetField(ref _wordWrap, value))
            {
                App.Settings.Current.WordWrap = value;
                OnPropertyChanged(nameof(StatusWordWrap));
            }
        }
    }

    public bool ShowLineNumbers
    {
        get => _showLineNumbers;
        set { if (SetField(ref _showLineNumbers, value)) App.Settings.Current.ShowLineNumbers = value; }
    }

    public Services.RecentFilesService Recent => App.Recent;
    public Models.AppSettings Settings => App.Settings.Current;

    // ===== Status bar bindings =====
    public string StatusLine => ActiveTab is null ? "—" : $"خط {ActiveTab.CaretLine}";
    public string StatusColumn => ActiveTab is null ? "—" : $"ستون {ActiveTab.CaretColumn}";
    public string StatusEncoding => ActiveTab?.EncodingName ?? "UTF-8";
    public string StatusLanguage => ActiveTab?.LanguageName ?? "Plain Text";
    public string StatusSaveState => ActiveTab is null
        ? ""
        : (ActiveTab.IsDirty ? "ذخیره نشده" : "ذخیره شده");

    /// <summary>Zoom indicator for the status bar (uses the active font size as zoom level).</summary>
    public string StatusZoom => $"بزرگنمایی: {FontSize:0}pt";

    /// <summary>Word-wrap on/off indicator for the status bar.</summary>
    public string StatusWordWrap => WordWrap ? "شکست خط: روشن" : "شکست خط: خاموش";

    /// <summary>Text direction indicator for the status bar (per active tab).</summary>
    public string StatusDirection =>
        ActiveTab is null ? "—" : (ActiveTab.IsRightToLeft ? "جهت: RTL" : "جهت: LTR");

    public void RaiseStatusChanged()
    {
        OnPropertyChanged(nameof(StatusLine));
        OnPropertyChanged(nameof(StatusColumn));
        OnPropertyChanged(nameof(StatusEncoding));
        OnPropertyChanged(nameof(StatusLanguage));
        OnPropertyChanged(nameof(StatusSaveState));
        OnPropertyChanged(nameof(StatusZoom));
        OnPropertyChanged(nameof(StatusWordWrap));
        OnPropertyChanged(nameof(StatusDirection));
    }

    // ===== Commands =====
    public ICommand NewCommand { get; }
    public ICommand OpenCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand SaveAsCommand { get; }
    public ICommand CloseTabCommand { get; }
    public ICommand ExitCommand { get; }

    public ICommand ToggleRtlCommand { get; }
    public ICommand ToggleThemeCommand { get; }

    public ICommand ZoomInCommand { get; }
    public ICommand ZoomOutCommand { get; }
    public ICommand ZoomResetCommand { get; }

    public ICommand FindCommand { get; }
    public ICommand ReplaceCommand { get; }
    public ICommand GoToLineCommand { get; }

    public ICommand SettingsCommand { get; }
    public ICommand AboutCommand { get; }
    public ICommand ShortcutsCommand { get; }
    public ICommand OpenRecentCommand { get; }
    public ICommand ClearRecentCommand { get; }
    public ICommand SetLanguageCommand { get; }

    public void AttachWindow(MainWindow window) => _window = window;

    // ===== Operations =====
    public EditorTabViewModel NewTab()
    {
        var tab = new EditorTabViewModel
        {
            LanguageMode = Models.LanguageInfo.PlainText,
            IsRightToLeft = App.Settings.Current.RtlByDefault
        };
        tab.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName is nameof(EditorTabViewModel.CaretLine)
                or nameof(EditorTabViewModel.CaretColumn)
                or nameof(EditorTabViewModel.IsDirty)
                or nameof(EditorTabViewModel.EncodingName)
                or nameof(EditorTabViewModel.LanguageName)
                or nameof(EditorTabViewModel.IsRightToLeft))
            {
                if (ReferenceEquals(tab, ActiveTab)) RaiseStatusChanged();
            }
        };
        Tabs.Add(tab);
        ActiveTab = tab;
        return tab;
    }

    public void Open()
    {
        var files = App.Dialogs.OpenFiles();
        if (files is null) return;
        foreach (var f in files) OpenFromPath(f);
    }

    public void OpenFromPath(string path)
    {
        // Phase 7: silently ignore missing files and prune them from the recent list,
        // since OpenFromPath is called for both the file dialog (file is guaranteed
        // to exist) and the "Recent files" menu (the file may have been deleted/moved).
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
        {
            App.Recent.Remove(path);
            return;
        }

        // If already open, just focus its tab.
        var existing = Tabs.FirstOrDefault(t =>
            !string.IsNullOrEmpty(t.FilePath) &&
            string.Equals(t.FilePath, path, StringComparison.OrdinalIgnoreCase));
        if (existing is not null)
        {
            ActiveTab = existing;
            return;
        }

        EditorTabViewModel? tab = null;
        try
        {
            tab = NewTab();
            tab.LoadFromDisk(path);
            App.Recent.Add(path);
        }
        catch (Exception ex)
        {
            // Phase 10 fix: roll back the half-created empty tab so the user
            // isn't left with an "Untitled" tab plus an error popup.
            if (tab is not null) Tabs.Remove(tab);
            ActiveTab = Tabs.LastOrDefault();
            App.Dialogs.ShowError("خطا در باز کردن فایل", ex.Message);
        }
    }

    public bool Save(EditorTabViewModel? tab)
    {
        if (tab is null) return false;
        if (string.IsNullOrEmpty(tab.FilePath)) return SaveAs(tab);
        try
        {
            tab.SaveToDisk(tab.FilePath);
            App.Recent.Add(tab.FilePath);
            RaiseStatusChanged();
            return true;
        }
        catch (Exception ex)
        {
            App.Dialogs.ShowError("خطا در ذخیره", ex.Message);
            return false;
        }
    }

    public bool SaveAs(EditorTabViewModel? tab)
    {
        if (tab is null) return false;
        var path = App.Dialogs.SaveFileAs(tab.Title);
        if (path is null) return false;
        try
        {
            tab.SaveToDisk(path);
            App.Recent.Add(path);
            RaiseStatusChanged();
            return true;
        }
        catch (Exception ex)
        {
            App.Dialogs.ShowError("خطا در ذخیره", ex.Message);
            return false;
        }
    }

    /// <summary>Returns false if the user cancels the close.</summary>
    public bool CloseTab(EditorTabViewModel? tab)
    {
        if (tab is null) return true;

        if (tab.IsDirty)
        {
            var r = App.Dialogs.ConfirmUnsaved(
                $"تغییرات «{tab.Title}» ذخیره نشده‌اند. آیا می‌خواهید ذخیره کنید؟");

            switch (r)
            {
                case Services.UnsavedChangesResult.Cancel:
                    return false;
                case Services.UnsavedChangesResult.Save:
                    if (!Save(tab)) return false;
                    break;
                case Services.UnsavedChangesResult.DontSave:
                    // proceed to close without saving
                    break;
            }
        }

        var wasActive = ReferenceEquals(tab, ActiveTab);
        Tabs.Remove(tab);
        if (wasActive) ActiveTab = Tabs.LastOrDefault();
        return true;
    }

    public bool ConfirmCloseAll()
    {
        foreach (var tab in Tabs.ToList())
        {
            if (!CloseTab(tab)) return false;
        }
        return true;
    }

    private void OpenFindReplace(bool replaceMode)
    {
        if (ActiveTab is null || _window is null) return;
        var editor = _window.GetActiveEditor();
        if (editor is null)
        {
            // Layout race: a tab exists in the VM but its editor hasn't materialized
            // yet (e.g. user opened the menu before the TabControl finished generating
            // its container). Defer one dispatcher frame and retry.
            _window.Dispatcher.BeginInvoke(new Action(() =>
            {
                var ed = _window.GetActiveEditor();
                if (ed is null)
                {
                    App.Dialogs.ShowError("جستجو", "ویرایشگر فعال در دسترس نیست. لطفاً ابتدا روی متن کلیک کنید.");
                    return;
                }
                new FindReplaceWindow(ed, replaceMode) { Owner = _window }.Show();
            }), System.Windows.Threading.DispatcherPriority.Background);
            return;
        }

        new FindReplaceWindow(editor, replaceMode) { Owner = _window }.Show();
    }

    private void OpenGoToLine()
    {
        if (ActiveTab is null || _window is null) return;
        var editor = _window.GetActiveEditor();
        if (editor is null)
        {
            _window.Dispatcher.BeginInvoke(new Action(() =>
            {
                var ed = _window.GetActiveEditor();
                if (ed is null)
                {
                    App.Dialogs.ShowError("رفتن به خط", "ویرایشگر فعال در دسترس نیست. لطفاً ابتدا روی متن کلیک کنید.");
                    return;
                }
                new GoToLineWindow(ed) { Owner = _window }.ShowDialog();
            }), System.Windows.Threading.DispatcherPriority.Background);
            return;
        }

        new GoToLineWindow(editor) { Owner = _window }.ShowDialog();
    }

    private void OpenSettings()
    {
        var dlg = new SettingsWindow { Owner = _window };
        dlg.ShowDialog();
    }

    private void OpenAbout()
    {
        var dlg = new AboutWindow { Owner = _window };
        dlg.ShowDialog();
    }

    private void OpenShortcuts()
    {
        var dlg = new ShortcutsWindow { Owner = _window };
        dlg.ShowDialog();
    }
}
