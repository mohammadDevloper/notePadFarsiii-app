using System;
using System.Text;
using System.Windows;
using ICSharpCode.AvalonEdit.Document;
using ParsEdit.Models;

namespace ParsEdit.ViewModels;

/// <summary>
/// ViewModel for a single editor tab.
///
/// Each tab owns:
///   - an AvalonEdit <see cref="TextDocument"/> (bound directly into the view),
///   - file metadata (path, encoding, language mode, RTL/LTR direction),
///   - caret position (line/column) so the status bar can show it,
///   - an <see cref="IsDirty"/> flag, flipped on by the document's
///     <c>TextChanged</c> event and flipped off after a successful save or load.
///
/// The class is intentionally view-agnostic: it owns no WPF controls, only data
/// and notifications. <see cref="LoadFromDisk"/> / <see cref="SaveToDisk"/>
/// always use UTF-8 (no BOM) and auto-detect the syntax language from extension.
/// </summary>
public sealed class EditorTabViewModel : ViewModelBase
{
    private readonly EditorDocument _doc = new();
    private bool _isDirty;
    private int _caretLine = 1;
    private int _caretColumn = 1;

    public EditorTabViewModel()
    {
        Document = new TextDocument();
        Document.TextChanged += (_, _) => IsDirty = true;
    }

    /// <summary>AvalonEdit document — bind directly via TextEditor.Document.</summary>
    public TextDocument Document { get; }

    public string? FilePath
    {
        get => _doc.FilePath;
        set
        {
            _doc.FilePath = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(Title));
            OnPropertyChanged(nameof(TitleWithStar));
        }
    }

    public Encoding Encoding
    {
        get => _doc.Encoding;
        set { _doc.Encoding = value; OnPropertyChanged(); OnPropertyChanged(nameof(EncodingName)); }
    }

    public string EncodingName => Encoding.WebName.ToUpperInvariant();

    /// <summary>
    /// Currently active syntax-highlighting language for this tab.
    /// Setting it raises PropertyChanged so the view can swap highlighting and
    /// the status bar can update its language indicator.
    /// </summary>
    public LanguageInfo LanguageMode
    {
        get => _doc.LanguageMode;
        set
        {
            if (ReferenceEquals(_doc.LanguageMode, value)) return;
            _doc.LanguageMode = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(LanguageName));
        }
    }

    public string LanguageName => LanguageMode.DisplayName;

    public bool IsRightToLeft
    {
        get => _doc.IsRightToLeft;
        set
        {
            _doc.IsRightToLeft = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(FlowDirection));
            OnPropertyChanged(nameof(DirectionName));
        }
    }

    public FlowDirection FlowDirection
        => IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;

    /// <summary>Short label used by the status bar (e.g. "RTL" / "LTR").</summary>
    public string DirectionName => IsRightToLeft ? "RTL" : "LTR";

    public bool IsDirty
    {
        get => _isDirty;
        set
        {
            if (SetField(ref _isDirty, value))
                OnPropertyChanged(nameof(TitleWithStar));
        }
    }

    public string Title => _doc.DisplayName;

    public string TitleWithStar => IsDirty ? Title + " *" : Title;

    public int CaretLine
    {
        get => _caretLine;
        set => SetField(ref _caretLine, value);
    }

    public int CaretColumn
    {
        get => _caretColumn;
        set => SetField(ref _caretColumn, value);
    }

    public string Text
    {
        get => Document.Text;
        set { Document.Text = value; IsDirty = false; }
    }

    public void LoadFromDisk(string path)
    {
        var text = App.Files.ReadAllText(path, out _);
        FilePath = path;
        // Phase 3 spec: always treat opened content as UTF-8.
        Encoding = new UTF8Encoding(false);
        // Phase 4: auto-detect syntax highlighting from the file extension.
        LanguageMode = App.Syntax.DetectByExtension(path);
        Text = text;
    }

    public void SaveToDisk(string path)
    {
        // Phase 3 spec: always save as UTF-8 (no BOM).
        Encoding = new UTF8Encoding(false);
        App.Files.WriteAllText(path, Document.Text, Encoding);
        FilePath = path;
        // Phase 4: re-detect language if the file was saved with a new extension.
        LanguageMode = App.Syntax.DetectByExtension(path);
        IsDirty = false;
    }
}
