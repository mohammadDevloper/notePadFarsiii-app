using System;
using System.Text;
using System.Windows.Input;
using ICSharpCode.AvalonEdit;
using ParsEdit.Commands;

namespace ParsEdit.ViewModels;

/// <summary>
/// Simple, student-friendly Find/Replace VM.
/// Works directly against the AvalonEdit TextEditor that owns the document of
/// the currently active tab, so changes flow back into IsDirty via the document's
/// TextChanged event subscribed by <see cref="EditorTabViewModel"/>.
/// </summary>
public sealed class FindReplaceViewModel : ViewModelBase
{
    private readonly TextEditor _editor;

    private string _searchText = "";
    private string _replaceText = "";
    private bool _matchCase;
    private string _statusText = "";

    public FindReplaceViewModel(TextEditor editor, bool replaceMode)
    {
        _editor = editor;
        IsReplaceMode = replaceMode;

        FindNextCommand     = new RelayCommand(_ => FindNext(),     _ => !string.IsNullOrEmpty(SearchText));
        FindPreviousCommand = new RelayCommand(_ => FindPrevious(), _ => !string.IsNullOrEmpty(SearchText));
        ReplaceCommand      = new RelayCommand(_ => ReplaceOnce(),  _ => !string.IsNullOrEmpty(SearchText));
        ReplaceAllCommand   = new RelayCommand(_ => ReplaceAll(),   _ => !string.IsNullOrEmpty(SearchText));
    }

    public bool IsReplaceMode { get; }

    public string SearchText  { get => _searchText;  set => SetField(ref _searchText, value); }
    public string ReplaceText { get => _replaceText; set => SetField(ref _replaceText, value); }
    public bool MatchCase     { get => _matchCase;   set => SetField(ref _matchCase, value); }
    public string StatusText  { get => _statusText;  set => SetField(ref _statusText, value); }

    public ICommand FindNextCommand { get; }
    public ICommand FindPreviousCommand { get; }
    public ICommand ReplaceCommand { get; }
    public ICommand ReplaceAllCommand { get; }

    private StringComparison Comparison =>
        MatchCase ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;

    public void FindNext()
    {
        if (string.IsNullOrEmpty(SearchText)) return;

        var doc = _editor.Document;
        var startIndex = _editor.SelectionLength > 0
            ? _editor.SelectionStart + _editor.SelectionLength
            : _editor.CaretOffset;

        if (startIndex > doc.TextLength) startIndex = doc.TextLength;

        var idx = doc.Text.IndexOf(SearchText, startIndex, Comparison);
        if (idx < 0)
        {
            StatusText = "متنی یافت نشد.";
            return;
        }

        SelectAndReveal(idx);
        StatusText = "";
    }

    public void FindPrevious()
    {
        if (string.IsNullOrEmpty(SearchText)) return;

        var doc = _editor.Document;
        var caret = _editor.SelectionLength > 0
            ? _editor.SelectionStart
            : _editor.CaretOffset;

        if (caret <= 0)
        {
            StatusText = "متنی یافت نشد.";
            return;
        }

        var idx = doc.Text.LastIndexOf(SearchText, caret - 1, caret, Comparison);
        if (idx < 0)
        {
            StatusText = "متنی یافت نشد.";
            return;
        }

        SelectAndReveal(idx);
        StatusText = "";
    }

    private void SelectAndReveal(int offset)
    {
        _editor.Select(offset, SearchText.Length);
        _editor.CaretOffset = offset + SearchText.Length;
        var line = _editor.Document.GetLineByOffset(offset).LineNumber;
        _editor.ScrollTo(line, 0);
    }

    private void ReplaceOnce()
    {
        if (string.IsNullOrEmpty(SearchText)) return;

        // If the current selection is exactly the search text, replace it first.
        if (_editor.SelectionLength == SearchText.Length)
        {
            var selected = _editor.Document.GetText(_editor.SelectionStart, _editor.SelectionLength);
            if (string.Equals(selected, SearchText, Comparison))
            {
                _editor.Document.Replace(_editor.SelectionStart, _editor.SelectionLength, ReplaceText);
                // Replace triggers TextChanged on the document, which flips IsDirty=true
                // in EditorTabViewModel automatically.
            }
        }

        // Then advance to the next occurrence (Notepad-style behavior).
        FindNext();
    }

    private void ReplaceAll()
    {
        if (string.IsNullOrEmpty(SearchText)) return;

        var doc = _editor.Document;
        var text = doc.Text;

        var sb = new StringBuilder(text.Length);
        var prev = 0;
        var count = 0;

        int idx;
        while ((idx = text.IndexOf(SearchText, prev, Comparison)) >= 0)
        {
            sb.Append(text, prev, idx - prev);
            sb.Append(ReplaceText);
            prev = idx + SearchText.Length;
            count++;
        }
        sb.Append(text, prev, text.Length - prev);

        if (count > 0)
        {
            doc.Text = sb.ToString(); // raises TextChanged -> IsDirty = true
        }

        StatusText = count > 0
            ? $"{count} مورد جایگزین شد."
            : "متنی یافت نشد.";
    }
}
