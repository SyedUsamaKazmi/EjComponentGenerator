using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Generation.Generators;

/// <summary>publish.bat: identical across components except the project number, label and group.</summary>
public sealed class PublishBatGenerator(ITemplateRenderer renderer) : IFileGenerator
{
    public OutputFile Kind => OutputFile.PublishBat;

    public bool Applies(ComponentSpec spec) => !string.IsNullOrWhiteSpace(spec.Packaging.EjNumber);

    public IEnumerable<GeneratedFile> Generate(ComponentSpec spec)
    {
        var content = renderer.Render("publish.bat.sbn", new
        {
            EjNumber = spec.Packaging.EjNumber,
            ConsoleLabel = spec.Packaging.ConsoleLabel,
            ConsoleGroup = spec.Packaging.ConsoleGroup,
        });

        if (!spec.Packaging.PublishBatEndsWithNewline)
        {
            content = content.TrimEnd('\r', '\n');
        }

        // .bat files are always plain CRLF text; the encoding choice for XML does not apply.
        yield return new GeneratedFile(
            ComponentPaths.In(spec.Identity, "publish.bat"), content, FileEncoding.Utf8, LineEnding.CrLf, Kind);
    }
}
