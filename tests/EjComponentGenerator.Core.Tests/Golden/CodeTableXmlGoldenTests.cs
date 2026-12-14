using EjComponentGenerator.Core.Generation;
using EjComponentGenerator.Core.Generation.Generators;
using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Tests.Golden;

[TestFixture]
public class CodeTableXmlGoldenTests
{
    private readonly CodeTableXmlGenerator _generator = new(new TemplateRenderer());

    private static ComponentSpec With(CodeTableSpec table) => new()
    {
        Identity = new ComponentIdentity { Kind = ComponentKind.Sentence, FolderName = "Folder" },
        CodeTables = [table],
    };

    private static CodeTableSpec ConfinementTypes() => new()
    {
        Name = "uCAConfTyp",
        CacheTableId = 816,
        RightId = 7627,
        DisplayName = "Confinement Types",
        Description = "The types of confinement recorded for a sentence.",
        HelpContext = "CM;10316",
        IncludeIdInFileName = true,
    };

    private static CodeTableSpec InactiveReason() => new()
    {
        Name = "uInactvRsn",
        CacheTableId = 100119,
        RightId = 7619,
        DisplayName = "Inactive Reason",
        Description = "Inactive Reason",
        HelpContext = "",
    };

    [Test]
    public void Generate_CaConfinementTypes_MatchesTheRealFileByteForByte()
    {
        var generated = _generator.Generate(With(ConfinementTypes())).Single();

        GoldenFiles.AssertSameBytes(GoldenFiles.Read("CaConfDet", "uCAConfTyp-816.xml"), generated);
    }

    [Test]
    public void Generate_IlInactiveReasonWithEmptyHelpContext_MatchesTheRealFileByteForByte()
    {
        var generated = _generator.Generate(With(InactiveReason())).Single();

        GoldenFiles.AssertSameBytes(GoldenFiles.Read("IlAward", "uInactvRsn.xml"), generated);
    }

    [Test]
    public void Generate_FileNameIncludesTheIdOnlyWhenAsked()
    {
        var withId = _generator.Generate(With(ConfinementTypes())).Single();
        var withoutId = _generator.Generate(With(InactiveReason())).Single();

        Assert.Multiple(() =>
        {
            Assert.That(Path.GetFileName(withId.RelativePath), Is.EqualTo("uCAConfTyp-816.xml"));
            Assert.That(Path.GetFileName(withoutId.RelativePath), Is.EqualTo("uInactvRsn.xml"));
        });
    }

    [Test]
    public void Generate_SkipsTablesThatOnlyReferenceACoreTable()
    {
        var reference = new CodeTableSpec { Name = "uSentStat", Namespace = "Justice", Create = false };

        Assert.That(_generator.Generate(With(reference)), Is.Empty);
    }

    [Test]
    public void Applies_OnlyWhenATableIsCreated()
    {
        Assert.Multiple(() =>
        {
            Assert.That(_generator.Applies(With(InactiveReason())), Is.True);
            Assert.That(_generator.Applies(With(new CodeTableSpec { Create = false })), Is.False);
            Assert.That(_generator.Applies(new ComponentSpec()), Is.False);
        });
    }
}
