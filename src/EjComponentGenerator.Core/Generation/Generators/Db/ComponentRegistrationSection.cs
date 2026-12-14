using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Generation.Generators.Db;

/// <summary>
/// The atlas:dispcomp block: the component itself, one casecat per case category and one dispcompext
/// per stored control. Every component has one, so this section never returns null.
/// </summary>
public sealed class ComponentRegistrationSection(ITemplateRenderer renderer) : IDbPackageSection
{
    public string? Render(ComponentSpec spec)
    {
        var identity = spec.Identity;
        var packaging = spec.Packaging;

        return renderer.Render("db-dispcomp.imssql.sbn", new
        {
            Desc = XmlText.Attribute(identity.DisplayName),
            ScreenPath = ScreenPath(identity),
            Code = identity.Code,
            IsTerm = packaging.IsTermComponent ? "1" : "0",
            packaging.SortOrder,
            OnLoadRequired = Flag(packaging.OnLoadRequired),
            ValidationRequired = Flag(packaging.ValidationRequired),
            CaseCategories = spec.CaseCategories.Select(c => new { c.Key, Guid = c.ComponentGuid }).ToList(),
            Fields = spec.Fields.SelectMany(field => StoredControls(identity.Code, field)).ToList(),
        });
    }

    /// <summary>sbdocname: where the screen XML is installed, as the engine looks it up.</summary>
    internal static string ScreenPath(ComponentIdentity identity) =>
        $"/CustomExtensions/Dispositions/ScreenBuilder/Components/{identity.StateCode}/{identity.Kind}/{identity.FileStem}.xml";

    private static string Flag(bool value) => value ? "true" : "false";

    /// <summary>A duration group stores one value per part (years, months, days...); other controls store one.</summary>
    private static IEnumerable<object> StoredControls(string code, FieldSpec field) =>
        field.Control == ControlType.Duration
            ? FieldIdConvention.DurationIds(code, field).Select(id => Describe(id, null))
            : [Describe(FieldIdConvention.IdFor(code, field), field.Choice)];

    private static object Describe(string fieldName, ChoiceOptions? choice)
    {
        var table = CacheTable(choice);
        return new
        {
            Name = fieldName,
            CacheAttributes = table is null
                ? ""
                : $" cachetablenamespace=\"{XmlText.Attribute(table.Value.Namespace)}\" cachetablename=\"{XmlText.Attribute(table.Value.Name)}\"",
            HasUserCode = Flag(table is not null),
        };
    }

    /// <summary>Splits "Justice.uSupport" into namespace and name. Fixed option lists have no table.</summary>
    private static (string Namespace, string Name)? CacheTable(ChoiceOptions? choice)
    {
        if (choice is null || choice.Source == OptionSource.Fixed || string.IsNullOrWhiteSpace(choice.CacheTable))
        {
            return null;
        }

        var dot = choice.CacheTable.IndexOf('.');
        return dot < 0 ? ("", choice.CacheTable) : (choice.CacheTable[..dot], choice.CacheTable[(dot + 1)..]);
    }
}
