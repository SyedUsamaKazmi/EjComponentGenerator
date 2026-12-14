using EjComponentGenerator.Core.Generation;
using EjComponentGenerator.Core.Generation.Generators;
using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Tests.Golden;

[TestFixture]
public class RoleWarningPreGoldenTests
{
    private readonly RoleWarningPreGenerator _generator = new(new TemplateRenderer());

    private static ComponentSpec IlAwardSpec(bool enabled = true) => new()
    {
        Identity = new ComponentIdentity { Kind = ComponentKind.Judgment, FolderName = "ILAward", PackageBaseName = "ILAWD" },
        Features = new FeatureFlags { RoleWarningPre = enabled },
    };

    [Test]
    public void Generate_IlAwardValues_MatchesTheRealFileByteForByte()
    {
        var generated = _generator.Generate(IlAwardSpec()).Single();

        GoldenFiles.AssertSameBytes(GoldenFiles.Read("IlAward", "Tyler.Meridian.ILAWD.DispositionConfig.imspre"), generated);
    }

    [Test]
    public void Generate_NamesTheFileAfterTheConfigPackage()
    {
        var generated = _generator.Generate(IlAwardSpec()).Single();

        Assert.That(Path.GetFileName(generated.RelativePath), Is.EqualTo("Tyler.Meridian.ILAWD.DispositionConfig.imspre"));
    }

    [Test]
    public void Applies_FollowsTheRoleWarningFeature()
    {
        Assert.Multiple(() =>
        {
            Assert.That(_generator.Applies(IlAwardSpec(enabled: true)), Is.True);
            Assert.That(_generator.Applies(IlAwardSpec(enabled: false)), Is.False);
        });
    }
}
