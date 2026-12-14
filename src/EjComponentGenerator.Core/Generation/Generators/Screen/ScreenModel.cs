namespace EjComponentGenerator.Core.Generation.Generators.Screen;

/// <summary>
/// What the screen XML template draws. Every string is already escaped for XML, so the template
/// only places text and never decides anything about the spec.
/// </summary>
public sealed record ScreenModel(
    string Code,
    string ScriptSource,
    bool HasPartyPicker,
    IReadOnlyList<ScreenSection> Sections);

/// <summary>One table on the screen. Fields with the same Section text share a table.</summary>
public sealed record ScreenSection(string Title, bool HasTitle, IReadOnlyList<ScreenRow> Rows);

/// <summary>
/// One row of a section table. <see cref="Kind"/> picks the markup in the template; the other values
/// are filled only for the kinds that use them (strict templates need every property to exist).
/// </summary>
public sealed record ScreenRow(
    string Kind,
    string Label,
    string Attributes,
    string Id,
    string ChoiceElement,
    IReadOnlyList<ScreenOption> Options,
    string CacheNamespace,
    string CacheTable,
    IReadOnlyList<ScreenPart> Parts);

public sealed record ScreenOption(string Value, string Code, string Description);

/// <summary>One integer box of a duration row (Years, Months, Days, Hours).</summary>
public sealed record ScreenPart(string Attributes);

/// <summary>The row kinds the template knows. Kept in one place so the builder and template agree.</summary>
public static class ScreenRowKind
{
    public const string TextBox = "textbox";
    public const string MaskedEdit = "maskededit";
    public const string DateBox = "datebox";
    public const string Choice = "choice";
    public const string CheckBox = "checkbox";
    public const string RadioButton = "radio";
    public const string PartyPicker = "party";
    public const string Duration = "duration";
}
