using System.Windows;
using System.Windows.Input;
using ICSharpCode.AvalonEdit;

namespace ParsEdit.Views;

public partial class GoToLineWindow : Window
{
    private readonly TextEditor _editor;

    public GoToLineWindow(TextEditor editor)
    {
        InitializeComponent();
        _editor = editor;

        var max = _editor.Document.LineCount;
        InfoText.Text = $"شماره خط (بین 1 و {max}):";
        LineBox.Text = _editor.TextArea.Caret.Line.ToString();

        Loaded += (_, _) => { LineBox.SelectAll(); LineBox.Focus(); };
    }

    private void Go_Click(object sender, RoutedEventArgs e) => GoToLine();

    private void LineBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter) GoToLine();
        else HideError();
    }

    private void GoToLine()
    {
        var max = _editor.Document.LineCount;

        if (!int.TryParse(LineBox.Text, out var line))
        {
            ShowError("لطفاً یک عدد صحیح وارد کنید.");
            return;
        }

        if (line < 1 || line > max)
        {
            ShowError($"شماره خط نامعتبر است. باید بین 1 و {max} باشد.");
            return;
        }

        var docLine = _editor.Document.GetLineByNumber(line);
        _editor.CaretOffset = docLine.Offset;
        _editor.ScrollTo(line, 0);
        _editor.Focus();
        DialogResult = true;
        Close();
    }

    private void ShowError(string message)
    {
        ErrorText.Text = message;
        ErrorText.Visibility = Visibility.Visible;
        LineBox.SelectAll();
        LineBox.Focus();
    }

    private void HideError()
    {
        if (ErrorText.Visibility == Visibility.Visible)
            ErrorText.Visibility = Visibility.Collapsed;
    }
}
