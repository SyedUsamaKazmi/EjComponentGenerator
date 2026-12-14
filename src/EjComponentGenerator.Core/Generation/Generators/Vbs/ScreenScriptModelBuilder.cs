using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Generation.Generators.Vbs;

/// <summary>Turns the spec into what the screen script template writes.</summary>
public static class ScreenScriptModelBuilder
{
    private static readonly ControlType[] ValidatedControls =
    [
        ControlType.TextBox, ControlType.MaskedEdit, ControlType.DateBox, ControlType.Combo,
        ControlType.MultiPicker, ControlType.PartyPicker, ControlType.Duration,
    ];

    public static ScreenScriptModel Build(ComponentSpec spec)
    {
        var code = spec.Identity.Code;
        var parties = spec.Fields
            .Where(field => field.Control == ControlType.PartyPicker)
            .Select(field => new ScriptParty(
                FieldIdConvention.IdFor(code, field),
                VbsText.Literal($"Select {field.Label}")))
            .ToList();

        return new ScreenScriptModel(
            code,
            VbsText.Comment(spec.Identity.DisplayName),
            spec.Packaging.OnLoadRequired,
            spec.Packaging.ValidationRequired,
            parties.Count > 0,
            Quoted(parties.Select(party => party.Id)),
            Quoted(RequiredIds(code, spec.Fields)),
            parties,
            spec.Hooks.Select((hook, index) => ToHook(code, hook, index + 1)).ToList());
    }

    /// <summary>Ids of the controls that must be checked when the component is validated.</summary>
    private static IEnumerable<string> RequiredIds(string code, IEnumerable<FieldSpec> fields) =>
        fields
            .Where(field => field.Required && ValidatedControls.Contains(field.Control))
            .SelectMany(field => field.Control == ControlType.Duration
                ? FieldIdConvention.DurationIds(code, field)
                : [FieldIdConvention.IdFor(code, field)]);

    private static ScriptHook ToHook(string code, RuleHook hook, int number) => new(
        $"{code}{hook.Kind}{number}",
        VbsText.Comment(string.IsNullOrWhiteSpace(hook.Note) ? hook.Kind : $"{hook.Kind}: {hook.Note}"),
        VbsText.Comment(string.Join(", ", hook.FieldNames)));

    private static string Quoted(IEnumerable<string> ids) =>
        string.Join(", ", ids.Select(id => $"\"{VbsText.Literal(id)}\""));
}
