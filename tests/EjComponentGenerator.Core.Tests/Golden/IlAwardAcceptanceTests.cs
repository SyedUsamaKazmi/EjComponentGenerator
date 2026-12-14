using EjComponentGenerator.Core.Generation;
using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Tests.Golden;

/// <summary>
/// The acceptance test from the product owner: generate IL Award from its spec and the output must be
/// the real component, byte for byte. It covers the packaging and registration files built so far;
/// the screen, scripts and XSL files are not generated yet, so they are not compared.
/// </summary>
[TestFixture]
public class IlAwardAcceptanceTests
{
    private static readonly string[] Expected =
    [
        "Tyler.Meridian.ILAWD.DispositionConfig.imspkg",
        "Tyler.Meridian.ILAWD.DispositionConfig.imssql",
        "Tyler.Meridian.ILAWD.DispositionConfig.imspre",
        "Tyler.Meridian.ILAWD.DispositionConfigPA.imspkg",
        "publish.bat",
        Path.Combine("UserCodes", "uInactvRsn.xml"),
        Path.Combine("UserCodes", "cds-system.xml"),
    ];

    private static ComponentSpec SpecFromFixture() =>
        SpecSerializer.FromJson(System.Text.Encoding.UTF8.GetString(GoldenFiles.Read("IlAward", "spec.json")));

    private static GenerationResult Generate() => GeneratorSet.Service().Generate(SpecFromFixture());

    [Test]
    public void Generate_FromTheSpec_PassesValidation()
    {
        var result = Generate();

        Assert.That(result.Validation.Errors.Select(e => e.ToString()), Is.Empty);
    }

    [Test]
    public void Generate_FromTheSpec_ProducesExactlyTheFilesTheComponentHas()
    {
        var root = ComponentPaths.Root(SpecFromFixture().Identity);

        var produced = Generate().Files.Select(f => Path.GetRelativePath(root, f.RelativePath)).ToList();

        Assert.That(produced, Is.EquivalentTo(Expected));
    }

    [TestCaseSource(nameof(Expected))]
    public void Generate_FromTheSpec_EachFileMatchesTheRealOneByteForByte(string relative)
    {
        var file = Generate().Files.Single(f => f.RelativePath.EndsWith(relative, StringComparison.Ordinal));

        GoldenFiles.AssertSameBytes(GoldenFiles.Read("IlAward", Path.GetFileName(relative)), file);
    }
}
