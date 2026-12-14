using EjComponentGenerator.Core.Generation;
using EjComponentGenerator.Core.Generation.Generators;
using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Tests.Golden;

[TestFixture]
public class PublicAccessPackageGoldenTests
{
    private readonly PublicAccessPackageGenerator _generator = new(new TemplateRenderer());

    private static ComponentSpec IlAwardSpec(bool publicAccess = true) => new()
    {
        Identity = new ComponentIdentity
        {
            Kind = ComponentKind.Judgment,
            FolderName = "ILAward",
            FileStem = "IL_MonetaryAward",
            PackageBaseName = "ILAWD",
        },
        Features = new FeatureFlags { PublicAccess = publicAccess },
    };

    [Test]
    public void Generate_IlAwardValues_MatchesTheRealFileByteForByte()
    {
        var generated = _generator.Generate(IlAwardSpec()).Single();

        GoldenFiles.AssertSameBytes(
            GoldenFiles.Read("IlAward", "Tyler.Meridian.ILAWD.DispositionConfigPA.imspkg"), generated);
    }

    [Test]
    public void Generate_NamesTheFileAfterTheConfigPackage()
    {
        var generated = _generator.Generate(IlAwardSpec()).Single();

        Assert.That(Path.GetFileName(generated.RelativePath), Is.EqualTo("Tyler.Meridian.ILAWD.DispositionConfigPA.imspkg"));
    }

    [Test]
    public void Applies_FollowsThePublicAccessFeature()
    {
        Assert.Multiple(() =>
        {
            Assert.That(_generator.Applies(IlAwardSpec(publicAccess: true)), Is.True);
            Assert.That(_generator.Applies(IlAwardSpec(publicAccess: false)), Is.False);
        });
    }
}
