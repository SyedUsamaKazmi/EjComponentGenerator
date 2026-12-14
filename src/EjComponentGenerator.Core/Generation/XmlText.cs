namespace EjComponentGenerator.Core.Generation;

/// <summary>
/// Escaping for text the user typed before it goes into generated XML. Templates never escape, so
/// every user-supplied string passes through here first.
/// </summary>
public static class XmlText
{
    /// <summary>For attribute values written between double quotes.</summary>
    public static string Attribute(string value) =>
        Text(value).Replace("\"", "&quot;");

    /// <summary>For element text. Quotes are left as typed, matching the existing files.</summary>
    public static string Text(string value) =>
        value.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");
}
