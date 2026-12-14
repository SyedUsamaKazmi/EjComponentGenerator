using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Generation.Generators.Db;

/// <summary>
/// One block of the .imssql (rights, tokens, the component registration, menus ...). The package is
/// the sections in order, separated by one blank line. A section returns null when it has nothing to say.
/// </summary>
public interface IDbPackageSection
{
    string? Render(ComponentSpec spec);
}
