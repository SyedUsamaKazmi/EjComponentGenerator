using EjComponentGenerator.Core.Generation;
using EjComponentGenerator.Core.Generation.Generators;
using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Tests.Golden;

[TestFixture]
public class PublishBatGoldenTests
{
    private readonly PublishBatGenerator _generator = new(new TemplateRenderer());

    private static ComponentSpec IlCriminal() => new()
    {
        Identity = new ComponentIdentity { Kind = ComponentKind.Sentence, FolderName = "ILCriminal" },
        Packaging = new PackagingSpec
        {
            EjNumber = "EJ_7060",
            ConsoleLabel = "EJ IL Criminal",
            ConsoleGroup = "Case Manager/Sentence & Judgment Components/IL",
        },
    };

    [Test]
    public void Generate_IlCriminalValues_MatchesTheRealFileByteForByte()
    {
        var generated = _generator.Generate(IlCriminal()).Single();

        GoldenFiles.AssertSameBytes(GoldenFiles.Read("IlCriminal", "publish.bat"), generated);
    }

    [Test]
    public void Generate_IlAwardValues_MatchesTheRealFileByteForByte()
    {
        var spec = new ComponentSpec
        {
            Identity = new ComponentIdentity { Kind = ComponentKind.Judgment, FolderName = "ILAward" },
            Packaging = new PackagingSpec
            {
                EjNumber = "7058",
                ConsoleLabel = "IL Civil Judgment Component",
                ConsoleGroup = "Case Manager/Sentence & Judgment Components/IL",
                PublishBatEndsWithNewline = false,
            },
        };

        var generated = _generator.Generate(spec).Single();

        GoldenFiles.AssertSameBytes(GoldenFiles.Read("IlAward", "publish.bat"), generated);
    }

    [Test]
    public void Generate_PlacesTheFileInTheComponentFolder()
    {
        var generated = _generator.Generate(IlCriminal()).Single();

        Assert.That(
            generated.RelativePath,
            Is.EqualTo(Path.Combine("PublishedIMS", "All", "Case Manager", "Disposition", "Sentence", "ILCriminal", "publish.bat")));
    }

    [Test]
    public void Applies_WithoutEjNumber_IsFalse()
    {
        Assert.That(_generator.Applies(new ComponentSpec()), Is.False);
    }
}
