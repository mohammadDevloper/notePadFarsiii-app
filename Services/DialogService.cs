using System.Windows;
using Microsoft.Win32;
using ParsEdit.Views;

namespace ParsEdit.Services;

/// <summary>
/// Wraps every modal interaction with the user (file pickers, error popups,
/// unsaved-changes confirmation). Centralizing dialogs here keeps the
/// ViewModels free of any direct WPF dependency.
/// </summary>
public sealed class DialogService
{
    /// <summary>
    /// File-type filter used by both Open and Save dialogs. Listed in the
    /// same order as the languages supported by syntax highlighting.
    /// </summary>
    private const string DefaultFilter =
        "All Files (*.*)|*.*|" +
        "Text Files (*.txt)|*.txt|" +
        "C# (*.cs)|*.cs|" +
        "HTML (*.html;*.htm)|*.html;*.htm|" +
        "CSS (*.css)|*.css|" +
        "JavaScript (*.js)|*.js|" +
        "JSON (*.json)|*.json|" +
        "XML (*.xml;*.xaml)|*.xml;*.xaml";

    /// <summary>Shows the Open File dialog. Returns null if the user cancels.</summary>
    public string[]? OpenFiles()
    {
        var dlg = new OpenFileDialog
        {
            Filter = DefaultFilter,
            CheckFileExists = true,
            Multiselect = true
        };
        return dlg.ShowDialog() == true ? dlg.FileNames : null;
    }

    /// <summary>Shows the Save As dialog. Returns null if the user cancels.</summary>
    public string? SaveFileAs(string? suggestedName)
    {
        var dlg = new SaveFileDialog
        {
            Filter = DefaultFilter,
            FileName = suggestedName ?? "Untitled.txt",
            AddExtension = true
        };
        return dlg.ShowDialog() == true ? dlg.FileName : null;
    }

    /// <summary>
    /// Shows the Persian Save / Don't Save / Cancel prompt used when the user
    /// tries to close a tab (or the whole window) with unsaved changes.
    /// </summary>
    public UnsavedChangesResult ConfirmUnsaved(string message)
    {
        var dlg = new SaveConfirmWindow(message);
        if (App.Current.MainWindow is { IsLoaded: true } owner && owner.IsVisible)
            dlg.Owner = owner;
        dlg.ShowDialog();
        return dlg.Result;
    }

    /// <summary>Standard Persian-friendly error popup.</summary>
    public void ShowError(string title, string message)
    {
        MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Error);
    }
}
