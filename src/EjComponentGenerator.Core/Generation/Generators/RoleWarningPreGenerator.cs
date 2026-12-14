using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Generation.Generators;

/// <summary>
/// {Config}.imspre: a pre-install script that logs a warning when the server has no role, because
/// such a server would silently skip the update. Only written when the spec turns it on.
/// </summary>
public sealed class RoleWarningPreGenerator(ITemplateRenderer renderer) : IFileGenerator
{
    public OutputFile Kind => OutputFile.RoleWarningPre;

    public bool Applies(ComponentSpec spec) => spec.Features.RoleWarningPre;

    public IEnumerable<GeneratedFile> Generate(ComponentSpec spec)
    {
        var configName = PackageNames.Config(spec.Identity);

        var content = renderer.Render("role-warning.imspre.sbn", new { PackageName = $"{configName}-PRE" });

        // Like the other .imspre files, the reference has no byte-order mark.
        yield return new GeneratedFile(
            ComponentPaths.In(spec.Identity, $"{configName}.imspre"),
            content,
            FileEncoding.Utf8,
            LineEnding.CrLf,
            Kind);
    }
}
