using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ICSharpCode.AvalonEdit;
using ParsEdit.Models;
using ParsEdit.ViewModels;

namespace ParsEdit.Views;

public partial class MainWindow : Window
{
    // Cache of the AvalonEdit instance hosted in each tab. Populated in
    // Editor_Loaded and cleared in Editor_Unloaded. Walking the visual tree
    // from ItemContainerGenerator can transiently return null while the
    // TabControl is generating containers, which made Find/Replace/GoTo Line
    // silently no-op from the Edit menu.
    private readonly Dictionary<EditorTabViewModel, TextEditor> _editors = new();

    public MainWindow()
    {
        InitializeComponent();
        Loaded += (_, _) => BuildLanguageMenu();
    }

    private MainViewModel? Vm => DataContext as MainViewModel;

    /// <summary>
    /// Returns the AvalonEdit instance hosted in the currently selected tab.
    /// Prefers the cached reference; falls back to walking the visual tree.
    /// </summary>
    public TextEditor? GetActiveEditor()
    {
        var tab = Vm?.ActiveTab ?? TabsControl.SelectedItem as EditorTabViewModel;
        if (tab is null) return null;

        if (_editors.TryGetValue(tab, out var cached) && cached is not null)
            return cached;

        var container = TabsControl.ItemContainerGenerator.ContainerFromItem(tab) as TabItem;
        if (container is null) return null;
        var editor = FindVisualChild<TextEditor>(container);
        if (editor is not null) _editors[tab] = editor;
        return editor;
    }

    private static T? FindVisualChild<T>(DependencyObject root) where T : DependencyObject
    {
        if (root is null) return null;
        for (int i = 0; i < System.Windows.Media.VisualTreeHelper.GetChildrenCount(root); i++)
        {
            var child = System.Windows.Media.VisualTreeHelper.GetChild(root, i);
            if (child is T t) return t;
            var d = FindVisualChild<T>(child);
            if (d is not null) return d;
        }
        return null;
    }

    private void Editor_Loaded(object sender, RoutedEventArgs e)
    {
        if (sender is not TextEditor editor) return;
        if (editor.Tag is not EditorTabViewModel tab) return;

        // Cache so GetActiveEditor() is reliable for Find / Replace / GoToLine.
        _editors[tab] = editor;
        editor.Unloaded += (_, _) =>
        {
            if (_editors.TryGetValue(tab, out var cached) && ReferenceEquals(cached, editor))
                _editors.Remove(tab);
        };

        // Apply the current language's highlighting (null for Plain Text -> no highlighting).
        editor.SyntaxHighlighting = App.Syntax.GetDefinition(tab.LanguageMode);

        // Live-update the editor whenever the tab's language changes
        // (manual selection from the menu, or re-detect after Save As).
        tab.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName == nameof(EditorTabViewModel.LanguageMode))
            {
                editor.SyntaxHighlighting = App.Syntax.GetDefinition(tab.LanguageMode);
            }
        };

        editor.TextArea.Caret.PositionChanged += (_, _) =>
        {
            tab.CaretLine = editor.TextArea.Caret.Line;
            tab.CaretColumn = editor.TextArea.Caret.Column;
        };
    }

    private void BuildLanguageMenu()
    {
        if (Vm is null) return;
        LangMenu.Items.Clear();
        foreach (var lang in LanguageInfo.All)
        {
            var item = new MenuItem
            {
                Header = lang.DisplayName,
                Command = Vm.SetLanguageCommand,
                CommandParameter = lang,
                IsCheckable = false
            };
            // Live "check" indicator next to the active language.
            item.SetBinding(MenuItem.IsCheckedProperty, new System.Windows.Data.Binding
            {
                Path = new System.Windows.PropertyPath("ActiveTab.LanguageMode"),
                Converter = new LangEqualsConverter(),
                ConverterParameter = lang,
                Source = Vm
            });
            LangMenu.Items.Add(item);
        }
    }

    /// <summary>Returns true when the bound value equals the converter parameter (reference compare).</summary>
    private sealed class LangEqualsConverter : System.Windows.Data.IValueConverter
    {
        public object Convert(object? value, System.Type targetType, object? parameter, System.Globalization.CultureInfo culture)
            => ReferenceEquals(value, parameter);

        public object ConvertBack(object? value, System.Type targetType, object? parameter, System.Globalization.CultureInfo culture)
            => System.Windows.Data.Binding.DoNothing;
    }

    private void OnWindowClosing(object? sender, CancelEventArgs e)
    {
        if (Vm is null) return;
        if (!Vm.ConfirmCloseAll()) e.Cancel = true;
    }
}
