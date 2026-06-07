using System.Text;

namespace ParsEdit.Models;

/// <summary>
/// Pure model that represents a document opened in a tab.
/// </summary>
public sealed class EditorDocument
{
    public string? FilePath { get; set; }
    public Encoding Encoding { get; set; } = new UTF8Encoding(false);
    public LanguageInfo LanguageMode { get; set; } = LanguageInfo.PlainText;
    public bool IsRightToLeft { get; set; }

    public string DisplayName =>
        string.IsNullOrEmpty(FilePath) ? "بدون عنوان" : System.IO.Path.GetFileName(FilePath);
}
