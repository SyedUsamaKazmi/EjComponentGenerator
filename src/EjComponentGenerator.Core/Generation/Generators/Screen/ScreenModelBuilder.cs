using System.Globalization;
using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Generation.Generators.Screen;

/// <summary>
/// Turns the spec's fields into the rows the screen XML template draws. This is the only place that
/// decides attribute order and default widths for the screen.
/// </summary>
public static class ScreenModelBuilder
{
    private const string SaveOnValidate = "VBScript: Call SaveComponentValueDataToXML(me)";
    private const string DefaultCacheNamespace = "CustomJustice";
    private static readonly string[] DurationTitles = ["Years", "Months", "Days", "Hours"];

    public static ScreenModel Build(ComponentSpec spec)
    {
        var identity = spec.Identity;
        var screenTitle = string.IsNullOrWhiteSpace(identity.ScreenTitle) ? identity.DisplayName : identity.ScreenTitle;

        var sections = spec.Fields
            .GroupBy(field => field.Section)
            .Select(group => new ScreenSection(
                XmlText.Text(group.Key),
                !string.IsNullOrWhiteSpace(group.Key),
                group.Select(field => BuildRow(identity.Code, screenTitle, field)).ToList()))
            .ToList();

        return new ScreenModel(
            identity.Code,
            ScriptSource(identity),
            spec.Fields.Any(field => field.Control == ControlType.PartyPicker),
            sections);
    }

    /// <summary>Where the screen loads its VBS from; the app package copies the file to the same place.</summary>
    internal static string ScriptSource(ComponentIdentity identity) =>
        $"/CustomExtensions/Dispositions/Scripts/Components/{identity.StateCode}/{identity.Kind}/{identity.FileStem}.vbs";

    private static ScreenRow BuildRow(string code, string screenTitle, FieldSpec field)
    {
        var label = XmlText.Text(field.Label);
        return field.Control switch
        {
            ControlType.Duration => DurationRow(code, screenTitle, field, label),
            ControlType.TextBox => Row(ScreenRowKind.TextBox, label, code, screenTitle, field, TextAttributes(field)),
            ControlType.MaskedEdit => Row(ScreenRowKind.MaskedEdit, label, code, screenTitle, field, MaskAttributes(field)),
            ControlType.DateBox => Row(ScreenRowKind.DateBox, label, code, screenTitle, field, []),
            ControlType.CheckBox => Row(ScreenRowKind.CheckBox, label, code, screenTitle, field, []),
            ControlType.RadioButton => Row(ScreenRowKind.RadioButton, label, code, screenTitle, field, RadioAttributes(field)),
            ControlType.PartyPicker => PartyRow(code, screenTitle, field, label),
            ControlType.Combo => ChoiceRow("tyl:combo", label, code, screenTitle, field),
            ControlType.MultiPicker => ChoiceRow("tyl:multipicker", label, code, screenTitle, field),
            _ => throw new InvalidOperationException($"No screen markup for control {field.Control} (field {field.Name})."),
        };
    }

    private static ScreenRow Row(
        string kind, string label, string code, string screenTitle, FieldSpec field, IEnumerable<(string Name, string Value)> extra)
    {
        var id = FieldIdConvention.IdFor(code, field);
        return Plain(kind, label, id, Attributes(id, screenTitle, field, extra));
    }

    private static ScreenRow PartyRow(string code, string screenTitle, FieldSpec field, string label)
    {
        var id = FieldIdConvention.IdFor(code, field);
        var extra = new (string, string)[]
        {
            ("onbuttonclick", $"VBScript: Call OnClick_{id}(me)"),
            ("rows", "3"),
            ("multiline", "true"),
            ("mode", "other"),
            ("editable", "false"),
        };

        // A party picker saves itself from its dialog handler, so it has no onvalidationcomplete.
        return Plain(ScreenRowKind.PartyPicker, label, id, Attributes(id, screenTitle, field, extra, saveOnValidate: false));
    }

    private static ScreenRow ChoiceRow(string element, string label, string code, string screenTitle, FieldSpec field)
    {
        var id = FieldIdConvention.IdFor(code, field);
        var choice = field.Choice ?? new ChoiceOptions();
        var extra = choice.IncludeEmptyOption ? [("includeemptyoption", "true")] : Array.Empty<(string, string)>();
        var (cacheNamespace, cacheTable) = SplitCacheTable(choice.CacheTable);
        var fromFixedList = choice.Source == OptionSource.Fixed;

        return Plain(ScreenRowKind.Choice, label, id, Attributes(id, screenTitle, field, extra)) with
        {
            ChoiceElement = element,
            Options = fromFixedList
                ? choice.FixedOptions.Select(o => new ScreenOption(
                    XmlText.Attribute(o.Value), XmlText.Attribute(o.Code), XmlText.Attribute(o.Description))).ToList()
                : [],
            CacheNamespace = fromFixedList ? "" : XmlText.Attribute(cacheNamespace),
            CacheTable = fromFixedList ? "" : XmlText.Attribute(cacheTable),
        };
    }

    private static ScreenRow DurationRow(string code, string screenTitle, FieldSpec field, string label)
    {
        var ids = FieldIdConvention.DurationIds(code, field);
        var parts = ids.Select((id, index) => new ScreenPart(
            Attributes(
                id,
                screenTitle,
                field with { Label = $"{field.Label} {DurationTitles[index]}", TabIndex = field.TabIndex + index, Width = "27px" },
                [("mask", "integer"), ("minvalue", "0"), ("maxlength", "3"), ("title", DurationTitles[index])])))
            .ToList();

        return Plain(ScreenRowKind.Duration, label, ids[0], "") with { Parts = parts };
    }

    private static ScreenRow Plain(string kind, string label, string id, string attributes) =>
        new(kind, label, attributes, id, "", [], "", "", []);

    private static string Attributes(
        string id, string screenTitle, FieldSpec field, IEnumerable<(string Name, string Value)> extra, bool saveOnValidate = true)
    {
        var list = new List<(string Name, string Value)>
        {
            ("id", id),
            ("errortag", id),
            ("tabindex", field.TabIndex.ToString(CultureInfo.InvariantCulture)),
            ("required", field.Required ? "true" : "false"),
            ("errorlabel", $"{screenTitle} - {field.Label}"),
        };
        list.AddRange(extra);
        list.Add(("style", $"width:{WidthOf(field)}"));
        if (field.Disabled)
        {
            list.Add(("disabled", "true"));
        }

        if (saveOnValidate)
        {
            list.Add(("onvalidationcomplete", SaveOnValidate));
        }

        return string.Join(" ", list.Select(a => $"{a.Name}=\"{XmlText.Attribute(a.Value)}\""));
    }

    private static string WidthOf(FieldSpec field) =>
        !string.IsNullOrWhiteSpace(field.Width) ? field.Width : field.Control switch
        {
            ControlType.DateBox => "100px",
            ControlType.MaskedEdit => "100px",
            ControlType.PartyPicker => "289px",
            ControlType.MultiPicker => "250px",
            _ => "160px",
        };

    private static IEnumerable<(string, string)> TextAttributes(FieldSpec field)
    {
        var text = field.Text ?? new TextOptions();
        if (text.Multiline)
        {
            yield return ("multiline", "true");
            yield return ("rows", text.Rows.ToString(CultureInfo.InvariantCulture));
        }

        if (text.MaxLength > 0)
        {
            yield return ("maxlength", text.MaxLength.ToString(CultureInfo.InvariantCulture));
        }

        if (text.EditIcon)
        {
            yield return ("editicon", "true");
            yield return ("titlebar", $"Edit {field.Label}");
        }

        if (text.SpellCheck)
        {
            yield return ("allowspellcheck", "true");
        }
    }

    private static IEnumerable<(string, string)> MaskAttributes(FieldSpec field)
    {
        var mask = field.Mask ?? new MaskOptions();
        yield return ("mask", mask.Kind == MaskKind.StdTime ? "stdTime" : mask.Kind.ToString().ToLowerInvariant());

        if (mask.Precision is { } precision)
        {
            yield return ("precision", precision.ToString(CultureInfo.InvariantCulture));
        }

        if (mask.MinValue is { } min)
        {
            yield return ("minvalue", min.ToString(CultureInfo.InvariantCulture));
        }

        if (mask.MaxValue is { } max)
        {
            yield return ("maxvalue", max.ToString(CultureInfo.InvariantCulture));
        }

        if (mask.MaxLength is { } length)
        {
            yield return ("maxlength", length.ToString(CultureInfo.InvariantCulture));
        }
    }

    private static IEnumerable<(string, string)> RadioAttributes(FieldSpec field)
    {
        yield return ("name", field.Radio?.Group ?? "");
    }

    private static (string Namespace, string Table) SplitCacheTable(string cacheTable)
    {
        var dot = cacheTable.IndexOf('.');
        return dot < 0 ? (DefaultCacheNamespace, cacheTable) : (cacheTable[..dot], cacheTable[(dot + 1)..]);
    }
}
