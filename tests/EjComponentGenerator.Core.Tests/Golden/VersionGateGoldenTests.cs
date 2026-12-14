using EjComponentGenerator.Core.Generation;
using EjComponentGenerator.Core.Generation.Generators;
using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Tests.Golden;

[TestFixture]
public class VersionGateGoldenTests
{
    private readonly VersionGateGenerator _generator = new(new TemplateRenderer());

    private static ComponentSpec Spec(string ejNumber, string folder, ComponentKind kind) => new()
    {
        Identity = new ComponentIdentity { Kind = kind, FolderName = folder },
        Packaging = new PackagingSpec
        {
            EjNumber = ejNumber,
            MaxBlockedOdysseyVersion = "2025.0",
            MinRequiredOdysseyVersion = "2025.1.0",
        },
    };

    [Test]
    public void Generate_CaJudgmentValues_MatchesTheRealFileByteForByte()
    {
        var generated = _generator.Generate(Spec("EJ_7542", "CaliforniaJudgment", ComponentKind.Judgment)).Single();

        GoldenFiles.AssertSameBytes(GoldenFiles.Read("CaJudgment", "EJ_7542.imspre"), generated);
    }

    [Test]
    public void Generate_NcConfinementValues_MatchesTheRealFileByteForByte()
    {
        var generated = _generator.Generate(Spec("EJ_13154", "Confinement", ComponentKind.Sentence)).Single();

        GoldenFiles.AssertSameBytes(GoldenFiles.Read("NcConfinement", "EJ_13154.imspre"), generated);
    }

    [Test]
    public void Generate_NamesTheFileAfterTheEjNumber()
    {
        var generated = _generator.Generate(Spec("EJ_9", "X", ComponentKind.Sentence)).Single();

        Assert.That(Path.GetFileName(generated.RelativePath), Is.EqualTo("EJ_9.imspre"));
    }

    [TestCase(null, "2025.1.0", "EJ_1")]
    [TestCase("2025.0", null, "EJ_1")]
    [TestCase("2025.0", "2025.1.0", "")]
    public void Applies_MissingAnInput_IsFalse(string? blocked, string? required, string ejNumber)
    {
        var spec = new ComponentSpec
        {
            Packaging = new PackagingSpec
            {
                MaxBlockedOdysseyVersion = blocked,
                MinRequiredOdysseyVersion = required,
                EjNumber = ejNumber,
            },
        };

        Assert.That(_generator.Applies(spec), Is.False);
    }

    [Test]
    public void Applies_AllThreeInputs_IsTrue()
    {
        Assert.That(_generator.Applies(Spec("EJ_1", "X", ComponentKind.Sentence)), Is.True);
    }
}
