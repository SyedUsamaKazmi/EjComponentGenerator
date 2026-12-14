using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Generation.Generators.Db;

/// <summary>
/// The "2016 automated menu conversion" block: the state and component menu groups, one editor entry
/// per code table this package creates, and links to core code tables the component also uses.
/// </summary>
public sealed class MenuSection(ITemplateRenderer renderer) : IDbPackageSection
{
    public string? Render(ComponentSpec spec)
    {
        var menu = spec.Menu;
        if (string.IsNullOrWhiteSpace(menu.StateGroup.Guid) || string.IsNullOrWhiteSpace(menu.ComponentGroup.Guid))
        {
            return null;
        }

        var text = renderer.Render("db-menu.imssql.sbn", new
        {
            StateTitle = XmlText.Attribute(menu.StateGroup.Title),
            StateGuid = menu.StateGroup.Guid,
            RootGuid = menu.ComponentsRootGuid,
            GroupTitle = XmlText.Attribute(menu.ComponentGroup.Title),
            GroupGuid = menu.ComponentGroup.Guid,
            Items = spec.CodeTables.Where(table => table.Create).Select(Describe).ToList(),
            Links = menu.Links.Select(link => new
            {
                Title = XmlText.Attribute(link.Title),
                link.Guid,
                link.ItemGuid,
            }).ToList(),
        });

        // Every block in the template ends with a blank line; the package assembler adds its own.
        return text.TrimEnd('\r', '\n') + "\n";
    }

    private static object Describe(CodeTableSpec table) => new
    {
        Title = XmlText.Attribute(table.MenuTitle),
        Guid = table.MenuItemGuid,
        Description = XmlText.Attribute(table.Description),
        RightId = table.RightId,
        table.Namespace,
        CacheTableId = table.CacheTableId,
    };
}
