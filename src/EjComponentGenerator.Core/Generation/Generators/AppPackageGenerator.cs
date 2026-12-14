using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Generation.Generators;

/// <summary>
/// {Config}.imspkg: the app package that copies the component's files onto the server.
/// Built from the IL Award reference. Optional parts (dependency packages, H5 assets,
/// cache flush) are added by later steps.
/// </summary>
public sealed class AppPackageGenerator(ITemplateRenderer renderer) : IFileGenerator
{
    public OutputFile Kind => OutputFile.AppPackage;

    public bool Applies(ComponentSpec spec) => true;

    public IEnumerable<GeneratedFile> Generate(ComponentSpec spec)
    {
        var identity = spec.Identity;
        var configName = PackageNames.Config(identity);

        var content = renderer.Render("app-package.imspkg.sbn", new
        {
            PackageName = $"{configName}-APP",
            ConfigName = configName,
            CodeTables = spec.CodeTables
                .Where(table => table.Create)
                .Select(table => new { table.Name, FileName = CodeTableXmlGenerator.FileName(table) })
                .ToList(),
            IxmlSource = spec.Packaging.IxmlSourceFileName ?? $"{identity.FileStem}Component.xsl",
            IxmlAsset = spec.Packaging.IxmlAssetName ?? $"{PackageStem(identity)}.xsl",
            identity.FileStem,
            identity.StateCode,
            Kind = identity.Kind.ToString(),
            DisplayXsl = spec.Packaging.DisplayXslFileName ?? $"{identity.FileStem}.xsl",
        });

        yield return new GeneratedFile(
            ComponentPaths.In(identity, $"{configName}.imspkg"),
            content,
            FileEncoding.Utf8Bom,
            LineEnding.CrLf,
            Kind);
    }

    private static string PackageStem(ComponentIdentity identity) =>
        string.IsNullOrWhiteSpace(identity.PackageBaseName) ? identity.FileStem : identity.PackageBaseName;
}
