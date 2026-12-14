namespace EjComponentGenerator.Core.Spec;

/// <summary>
/// The id naming convention used by every existing component: prefix + component code + field name,
/// e.g. mskNCCONFMinimumYears. The engine finds controls by these ids, so they must never be hand-typed.
/// </summary>
public static class FieldIdConvention
{
    private static readonly IReadOnlyDictionary<ControlType, string> Prefixes = new Dictionary<ControlType, string>
    {
        [ControlType.TextBox] = "txt",
        [ControlType.MaskedEdit] = "msk",
        [ControlType.DateBox] = "dbx",
        [ControlType.Combo] = "cbo",
        [ControlType.CheckBox] = "chk",
        [ControlType.RadioButton] = "rdo",
        [ControlType.MultiPicker] = "mpk",
        [ControlType.PartyPicker] = "sbx",
        [ControlType.Duration] = "msk",
    };

    private static readonly string[] DurationSuffixes = ["Years", "Months", "Days"];

    public static string PrefixFor(ControlType control) => Prefixes[control];

    /// <summary>Id of a single control. A duration group has several ids; use <see cref="DurationIds"/>.</summary>
    public static string IdFor(string componentCode, FieldSpec field)
    {
        if (field.Control == ControlType.Duration)
        {
            throw new InvalidOperationException(
                $"Field '{field.Name}' is a duration group and has several ids. Use DurationIds instead.");
        }

        return (field.IdPrefix ?? PrefixFor(field.Control)) + componentCode + field.Name;
    }

    /// <summary>Ids of the integer masks that make up a duration group, in screen order.</summary>
    public static IReadOnlyList<string> DurationIds(string componentCode, FieldSpec field)
    {
        var suffixes = field.Duration?.IncludesHours == true
            ? DurationSuffixes.Append("Hours")
            : DurationSuffixes;

        return suffixes.Select(suffix => PrefixFor(ControlType.Duration) + componentCode + field.Name + suffix).ToList();
    }
}
