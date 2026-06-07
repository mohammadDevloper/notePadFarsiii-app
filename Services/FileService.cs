using System.IO;
using System.Text;

namespace ParsEdit.Services;

/// <summary>
/// Tiny helper around <see cref="File"/> that always reads/writes plain text.
///
/// Reads detect a UTF-8/UTF-16 BOM if present; otherwise default to UTF-8.
/// Writes use whatever <see cref="Encoding"/> the caller passes in — in
/// ParsEdit that is always UTF-8 (no BOM), as required by the Phase 3 spec.
///
/// Keeping the IO behind one class makes it easy to swap or mock in tests.
/// </summary>
public sealed class FileService
{
    /// <summary>
    /// Reads <paramref name="path"/> as text. <paramref name="detectedEncoding"/>
    /// reports the encoding that <see cref="StreamReader"/> picked (UTF-8 by default).
    /// </summary>
    public string ReadAllText(string path, out Encoding detectedEncoding)
    {
        using var stream = File.OpenRead(path);
        using var reader = new StreamReader(stream, new UTF8Encoding(false), detectEncodingFromByteOrderMarks: true);
        var text = reader.ReadToEnd();
        detectedEncoding = reader.CurrentEncoding;
        return text;
    }

    /// <summary>Writes <paramref name="text"/> to <paramref name="path"/> using the given encoding.</summary>
    public void WriteAllText(string path, string text, Encoding encoding)
    {
        File.WriteAllText(path, text, encoding);
    }
}
