using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Generation.Generators;

/// <summary>
/// UserCodes/cds-system.xml: the shared CustomJustice cache definition that every package with
/// custom code tables ships. It has no per-component values, so it is a fixed file.
/// </summary>
public sealed class CdsSystemGenerator(ITemplateRenderer renderer) : IFileGenerator
{
    public OutputFile Kind => OutputFile.CodeTableXml;

    public bool Applies(ComponentSpec spec) => spec.CodeTables.Any(table => table.Create);

    public IEnumerable<GeneratedFile> Generate(ComponentSpec spec)
    {
        var content = renderer.Render("cds-system.xml.sbn", new { });

        yield return new GeneratedFile(
            ComponentPaths.In(spec.Identity, "UserCodes", "cds-system.xml"),
            content,
            FileEncoding.Utf8,
            LineEnding.CrLf,
            Kind);
    }
}
