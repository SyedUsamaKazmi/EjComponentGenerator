namespace EjComponentGenerator.Core.Generation.Generators.Vbs;

/// <summary>
/// What the screen script template writes. Strings are already escaped for VBScript, so the template
/// only places text.
/// </summary>
public sealed record ScreenScriptModel(
    string Code,
    string DisplayName,
    bool HasOnLoad,
    bool HasValidate,
    bool HasParty,
    string PartyArray,
    string ValidateIds,
    IReadOnlyList<ScriptParty> Parties,
    IReadOnlyList<ScriptHook> Hooks);

/// <summary>A party picker: its control id (as the engine finds it) and the title of its dialog.</summary>
public sealed record ScriptParty(string Id, string Title);

/// <summary>An empty rule hook the developer fills in.</summary>
public sealed record ScriptHook(string Name, string Description, string Fields);
