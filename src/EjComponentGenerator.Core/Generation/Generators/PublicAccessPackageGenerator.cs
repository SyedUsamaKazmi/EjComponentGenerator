using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Generation.Generators;

/// <summary>
/// {Config}PA.imspkg: installs the Public Access XSL. Only written when the component ships one.
/// </summary>
public sealed class PublicAccessPackageGenerator(ITemplateRenderer renderer) : IFileGenerator
{
    public OutputFile Kind => OutputFile.PublicAccessPackage;

    public bool Applies(ComponentSpec spec) => spec.Features.PublicAccess;

    public IEnumerable<GeneratedFile> Generate(ComponentSpec spec)
    {
        var configName = PackageNames.Config(spec.Identity);

        var content = renderer.Render("public-access.imspkg.sbn", new
        {
            PackageName = $"{configName}-PA",
            XslName = $"{spec.Identity.FileStem}PA.xsl",
        });

        yield return new GeneratedFile(
            ComponentPaths.In(spec.Identity, $"{configName}PA.imspkg"),
            content,
            FileEncoding.Utf8Bom,
            LineEnding.CrLf,
            Kind);
    }
}
