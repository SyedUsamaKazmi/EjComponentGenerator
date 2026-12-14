namespace EjComponentGenerator.Core.Generation;

/// <summary>
/// Escaping for text the user typed before it goes into generated VBScript. Like <see cref="XmlText"/>,
/// templates never escape, so every user-supplied string passes through here first.
/// </summary>
public static class VbsText
{
    /// <summary>For text placed between double quotes: a quote is doubled and line breaks become spaces.</summary>
    public static string Literal(string value) =>
        OneLine(value).Replace("\"", "\"\"");

    /// <summary>For text placed after an apostrophe: a line break would end the comment, so it becomes a space.</summary>
    public static string Comment(string value) => OneLine(value);

    private static string OneLine(string value) =>
        value.Replace("\r\n", " ").Replace("\r", " ").Replace("\n", " ");
}
