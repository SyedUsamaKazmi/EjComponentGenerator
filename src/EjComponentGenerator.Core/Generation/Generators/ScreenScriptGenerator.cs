using EjComponentGenerator.Core.Generation.Generators.Vbs;
using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Generation.Generators;

/// <summary>
/// Scripts/{FileStem}.vbs: the engine hooks (OnLoad, ValidateComponent), the party picker handlers and one
/// empty function per rule hook. Business rules are left to the developer (DECISIONS #8, #16).
/// </summary>
public sealed class ScreenScriptGenerator(ITemplateRenderer renderer) : IFileGenerator
{
    public OutputFile Kind => OutputFile.ScreenScriptVbs;

    public bool Applies(ComponentSpec spec) => true;

    public IEnumerable<GeneratedFile> Generate(ComponentSpec spec)
    {
        var content = renderer.Render("screen-script.vbs.sbn", ScreenScriptModelBuilder.Build(spec));

        yield return new GeneratedFile(
            ComponentPaths.In(spec.Identity, "Scripts", $"{spec.Identity.FileStem}.vbs"),
            content,
            FileEncoding.Utf8,
            LineEnding.CrLf,
            Kind);
    }
}
