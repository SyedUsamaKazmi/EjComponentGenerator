namespace EjComponentGenerator.Core.Spec;

/// <summary>
/// One screen field. Settings common to every control live here; settings that only apply to one
/// kind of control live in the matching options record, which stays null for other controls.
/// The id is derived (see <c>FieldIdConvention</c>), never stored.
/// </summary>
public sealed record FieldSpec
{
    /// <summary>PascalCase name without prefix or component code, e.g. MinimumYears.</summary>
    public string Name { get; init; } = "";
    /// <summary>
    /// Replaces the standard id prefix for this field. Null uses the convention. Needed because IL Award
    /// names its date boxes dbILAWD... while every other component uses dbx.
    /// </summary>
    public string? IdPrefix { get; init; }
    public ControlType Control { get; init; } = ControlType.TextBox;
    public string Label { get; init; } = "";
    /// <summary>Section heading this field is grouped under on the screen and in the display XSL.</summary>
    public string Section { get; init; } = "";
    public int TabIndex { get; init; } = 1;
    public bool Required { get; init; }
    public bool Disabled { get; init; }
    public string Width { get; init; } = "";

    /// <summary>Show the value in the Case Manager display (DispTab) XSL.</summary>
    public bool ShowInDisplay { get; init; } = true;
    /// <summary>Emit the value in the IXML integration transform.</summary>
    public bool ShowInIxml { get; init; } = true;

    public TextOptions? Text { get; init; }
    public MaskOptions? Mask { get; init; }
    public ChoiceOptions? Choice { get; init; }
    public RadioOptions? Radio { get; init; }
    public CheckOptions? Check { get; init; }
    public DurationOptions? Duration { get; init; }
}

/// <summary>tyl:textbox settings.</summary>
public sealed record TextOptions
{
    public bool Multiline { get; init; }
    public int Rows { get; init; } = 3;
    public int MaxLength { get; init; }
    /// <summary>Shows the pop-out editor icon.</summary>
    public bool EditIcon { get; init; }
    public bool SpellCheck { get; init; }
}

/// <summary>tyl:maskededit settings.</summary>
public sealed record MaskOptions
{
    public MaskKind Kind { get; init; } = MaskKind.Integer;
    public decimal? MinValue { get; init; }
    public decimal? MaxValue { get; init; }
    public int? Precision { get; init; }
    public int? MaxLength { get; init; }
}

/// <summary>tyl:combo and tyl:multipicker settings: where the values come from.</summary>
public sealed record ChoiceOptions
{
    public OptionSource Source { get; init; } = OptionSource.Fixed;
    public List<FixedOption> FixedOptions { get; init; } = [];
    /// <summary>Namespace.Table, e.g. Justice.uSentStat. Used when <see cref="Source"/> is a code table.</summary>
    public string CacheTable { get; init; } = "";
    public string CacheFilter { get; init; } = "";
    public bool IncludeEmptyOption { get; init; }
}

public sealed record FixedOption
{
    public string Value { get; init; } = "";
    public string Code { get; init; } = "";
    public string Description { get; init; } = "";
}

/// <summary>Radio buttons sharing a group name are mutually exclusive.</summary>
public sealed record RadioOptions
{
    public string Group { get; init; } = "";
}

public sealed record CheckOptions
{
    /// <summary>Text shown in the display XSL and tokens when the box is ticked.</summary>
    public string TrueText { get; init; } = "";
}

/// <summary>A years/months/days(/hours) group rendered as one row of integer masks.</summary>
public sealed record DurationOptions
{
    public bool IncludesHours { get; init; }
}
