using EjComponentGenerator.Core.Generation.Generators.Screen;
using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Generation.Generators;

/// <summary>
/// Screenbuilder/{FileStem}.xml: the WPF screen, one table per section with a label and a control
/// per row. Layout is the tool's own standard one (DECISIONS #18), not a copy of a hand-made screen.
/// The H5 twin is a separate generator.
/// </summary>
public sealed class ScreenXmlGenerator(ITemplateRenderer renderer) : IFileGenerator
{
    public OutputFile Kind => OutputFile.ScreenXml;

    public bool Applies(ComponentSpec spec) => true;

    public IEnumerable<GeneratedFile> Generate(ComponentSpec spec)
    {
        var content = renderer.Render("screen.xml.sbn", ScreenModelBuilder.Build(spec));

        // The reference screens have no byte-order mark and use CRLF.
        yield return new GeneratedFile(
            ComponentPaths.In(spec.Identity, "Screenbuilder", $"{spec.Identity.FileStem}.xml"),
            content,
            FileEncoding.Utf8,
            LineEnding.CrLf,
            Kind);
    }
}
