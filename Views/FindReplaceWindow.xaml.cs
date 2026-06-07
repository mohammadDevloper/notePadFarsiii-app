using System.Windows;
using ICSharpCode.AvalonEdit;
using ParsEdit.ViewModels;

namespace ParsEdit.Views;

public partial class FindReplaceWindow : Window
{
    public FindReplaceWindow(TextEditor editor, bool replaceMode)
    {
        InitializeComponent();
        DataContext = new FindReplaceViewModel(editor, replaceMode);
        Title = replaceMode ? "جایگزینی" : "جستجو";
        Loaded += (_, _) => FindBox.Focus();
        // Phase 10 fix: dialog is non-modal (Show), so WPF won't auto-restore
        // focus to the editor when the user closes it. Do it explicitly so
        // they can keep typing without an extra mouse click.
        Closed += (_, _) =>
        {
            if (editor is not null && editor.IsVisible) editor.Focus();
        };
    }
}
