using System;
using System.IO;
using System.Linq;
using System.Xml;
using ICSharpCode.AvalonEdit.Highlighting;
using ICSharpCode.AvalonEdit.Highlighting.Xshd;
using ParsEdit.Models;

namespace ParsEdit.Services;

/// <summary>
/// Provides AvalonEdit highlighting definitions for the languages we support.
/// AvalonEdit ships with definitions for C#, HTML, CSS, JavaScript, XML, etc.
/// We register a minimal JSON definition ourselves since it isn't built-in.
/// </summary>
public sealed class SyntaxService
{
    public SyntaxService()
    {
        RegisterJson();
    }

    public IHighlightingDefinition? GetDefinition(LanguageInfo lang)
    {
        if (string.IsNullOrEmpty(lang.HighlightingName)) return null;
        return HighlightingManager.Instance.GetDefinition(lang.HighlightingName);
    }

    public LanguageInfo DetectByExtension(string? path)
    {
        if (string.IsNullOrWhiteSpace(path)) return LanguageInfo.PlainText;
        var ext = Path.GetExtension(path).ToLowerInvariant();
        var match = LanguageInfo.All.FirstOrDefault(l => l.Extensions.Contains(ext));
        return match ?? LanguageInfo.PlainText;
    }

    private static void RegisterJson()
    {
        if (HighlightingManager.Instance.GetDefinition("Json") is not null) return;

        const string xshd = """
<?xml version="1.0"?>
<SyntaxDefinition name="Json" xmlns="http://icsharpcode.net/sharpdevelop/syntaxdefinition/2008">
  <Color name="String"  foreground="#A31515" />
  <Color name="Number"  foreground="#098658" />
  <Color name="Keyword" foreground="#0000FF" fontWeight="bold"/>
  <Color name="Punct"   foreground="#444444" />
  <RuleSet>
    <Span color="String" multiline="false">
      <Begin>"</Begin>
      <End>"</End>
      <RuleSet>
        <Span begin="\\" end="."/>
      </RuleSet>
    </Span>
    <Keywords color="Keyword">
      <Word>true</Word>
      <Word>false</Word>
      <Word>null</Word>
    </Keywords>
    <Rule color="Number">
      \b -? (\d+(\.\d+)? | \.\d+) ([eE][+-]?\d+)? \b
    </Rule>
    <Rule color="Punct">[{}\[\]:,]</Rule>
  </RuleSet>
</SyntaxDefinition>
""";

        using var sr = new StringReader(xshd);
        using var xr = XmlReader.Create(sr);
        var def = HighlightingLoader.Load(xr, HighlightingManager.Instance);
        HighlightingManager.Instance.RegisterHighlighting("Json", new[] { ".json" }, def);
    }
}
