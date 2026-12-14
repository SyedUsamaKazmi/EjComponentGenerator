using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Generation.Generators;

/// <summary>
/// EJ_nnnn.imspre: blocks installing the package on an Odyssey version that is too old.
/// Only written when the spec says which version to block.
/// </summary>
public sealed class VersionGateGenerator(ITemplateRenderer renderer) : IFileGenerator
{
    public OutputFile Kind => OutputFile.PreCheck;

    public bool Applies(ComponentSpec spec) =>
        !string.IsNullOrWhiteSpace(spec.Packaging.MaxBlockedOdysseyVersion)
        && !string.IsNullOrWhiteSpace(spec.Packaging.MinRequiredOdysseyVersion)
        && !string.IsNullOrWhiteSpace(spec.Packaging.EjNumber);

    public IEnumerable<GeneratedFile> Generate(ComponentSpec spec)
    {
        var content = renderer.Render("version-gate.imspre.sbn", new
        {
            EjNumber = spec.Packaging.EjNumber,
            MaxBlockedVersion = spec.Packaging.MaxBlockedOdysseyVersion,
            MinRequiredVersion = spec.Packaging.MinRequiredOdysseyVersion,
        });

        // The reference .imspre files have no byte-order mark, unlike the .imspkg files.
        yield return new GeneratedFile(
            ComponentPaths.In(spec.Identity, $"{spec.Packaging.EjNumber}.imspre"),
            content,
            FileEncoding.Utf8,
            LineEnding.CrLf,
            Kind);
    }
}
