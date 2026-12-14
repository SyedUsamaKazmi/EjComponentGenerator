using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Generation.Generators.Db;

/// <summary>
/// The package header, then one right and one cache table for each code table this package creates.
/// </summary>
public sealed class RightsAndCacheSection(ITemplateRenderer renderer) : IDbPackageSection
{
    public string? Render(ComponentSpec spec) =>
        renderer.Render("db-rights.imssql.sbn", new
        {
            PackageName = $"{PackageNames.Config(spec.Identity)}-DB",
            Tables = spec.CodeTables.Where(table => table.Create).Select(Describe).ToList(),
        });

    private static object Describe(CodeTableSpec table) => new
    {
        RightId = table.RightId,
        RightTypeId = table.RightTypeId,
        RightGroupId = table.RightGroupId,
        GroupDesc = XmlText.Attribute(table.RightGroupDescription),
        GroupHelpDesc = XmlText.Attribute(table.RightGroupHelpDescription),
        CacheTableId = table.CacheTableId,
        DisplayName = XmlText.Attribute(table.DisplayName),
    };
}
