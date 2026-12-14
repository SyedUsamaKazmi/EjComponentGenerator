using EjComponentGenerator.Core.Generation;
using EjComponentGenerator.Core.Generation.Generators;
using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Tests.Golden;

[TestFixture]
public class CdsSystemGoldenTests
{
    private readonly CdsSystemGenerator _generator = new(new TemplateRenderer());

    private static ComponentSpec WithNewTable() => new()
    {
        Identity = new ComponentIdentity { Kind = ComponentKind.Sentence, FolderName = "ILCriminal" },
        CodeTables = [new CodeTableSpec { Name = "uILCSAdmin", Create = true }],
    };

    [Test]
    public void Generate_MatchesTheRealFileByteForByte()
    {
        var generated = _generator.Generate(WithNewTable()).Single();

        GoldenFiles.AssertSameBytes(GoldenFiles.Read("IlCriminal", "cds-system.xml"), generated);
    }

    [Test]
    public void Generate_IsTheSameForEveryComponent()
    {
        var other = WithNewTable() with { Identity = new ComponentIdentity { Kind = ComponentKind.Judgment, FolderName = "Other" } };

        Assert.That(_generator.Generate(other).Single().Content, Is.EqualTo(_generator.Generate(WithNewTable()).Single().Content));
    }

    [Test]
    public void Applies_OnlyWhenATableIsCreated()
    {
        var referenceOnly = new ComponentSpec { CodeTables = [new CodeTableSpec { Create = false }] };

        Assert.Multiple(() =>
        {
            Assert.That(_generator.Applies(WithNewTable()), Is.True);
            Assert.That(_generator.Applies(referenceOnly), Is.False);
        });
    }
}
