using EjComponentGenerator.Core.Generation.Generators.Db;
using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Generation.Generators;

/// <summary>
/// {Config}.imssql: registers the component, its tokens, rights, cache tables and menu entries.
/// The file is its sections in order, one blank line between them, then the closing tag.
/// </summary>
public sealed class DbPackageGenerator(IReadOnlyList<IDbPackageSection> sections) : IFileGenerator
{
    /// <summary>The standard section order. The one place that says what an .imssql contains.</summary>
    public static DbPackageGenerator Create(ITemplateRenderer renderer) => new(
    [
        new RightsAndCacheSection(renderer),
        new TokenScriptSection(renderer),
        new TokenDefinitionsSection(renderer),
        new ComponentRegistrationSection(renderer),
        new MenuSection(renderer),
    ]);

    public OutputFile Kind => OutputFile.DbPackage;

    public bool Applies(ComponentSpec spec) => true;

    public IEnumerable<GeneratedFile> Generate(ComponentSpec spec)
    {
        var rendered = sections.Select(section => section.Render(spec)).OfType<string>();
        var content = string.Join("\n", rendered) + "\n</package>";

        // The reference .imssql has no byte-order mark, like the other non-.imspkg files.
        yield return new GeneratedFile(
            ComponentPaths.In(spec.Identity, $"{PackageNames.Config(spec.Identity)}.imssql"),
            content,
            FileEncoding.Utf8,
            LineEnding.CrLf,
            Kind);
    }
}
