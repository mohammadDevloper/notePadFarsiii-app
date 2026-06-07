using System.Collections.Generic;

namespace ParsEdit.Models;

/// <summary>
/// Describes a supported syntax-highlighting language.
/// Names map to AvalonEdit's built-in highlighting definitions
/// (e.g. "C#", "HTML", "CSS", "JavaScript", "XML", "JSON" via custom).
/// </summary>
public sealed class LanguageInfo
{
    public string DisplayName { get; init; } = "Plain Text";
    public string? HighlightingName { get; init; }
    public List<string> Extensions { get; init; } = new();

    public static readonly LanguageInfo PlainText = new()
    {
        DisplayName = "Plain Text",
        HighlightingName = null,
        Extensions = { ".txt", ".log", ".md" }
    };

    public static readonly LanguageInfo CSharp = new()
    {
        DisplayName = "C#",
        HighlightingName = "C#",
        Extensions = { ".cs" }
    };

    public static readonly LanguageInfo Html = new()
    {
        DisplayName = "HTML",
        HighlightingName = "HTML",
        Extensions = { ".html", ".htm" }
    };

    public static readonly LanguageInfo Css = new()
    {
        DisplayName = "CSS",
        HighlightingName = "CSS",
        Extensions = { ".css" }
    };

    public static readonly LanguageInfo JavaScript = new()
    {
        DisplayName = "JavaScript",
        HighlightingName = "JavaScript",
        Extensions = { ".js", ".mjs" }
    };

    public static readonly LanguageInfo Json = new()
    {
        DisplayName = "JSON",
        HighlightingName = "Json",
        Extensions = { ".json" }
    };

    public static readonly LanguageInfo Xml = new()
    {
        DisplayName = "XML",
        HighlightingName = "XML",
        Extensions = { ".xml", ".xaml", ".csproj", ".config" }
    };

    public static IReadOnlyList<LanguageInfo> All { get; } = new[]
    {
        PlainText, CSharp, Html, Css, JavaScript, Json, Xml
    };
}
