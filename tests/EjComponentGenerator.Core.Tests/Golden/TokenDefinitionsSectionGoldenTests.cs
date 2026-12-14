using EjComponentGenerator.Core.Generation;
using EjComponentGenerator.Core.Generation.Generators.Db;
using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Tests.Golden;

[TestFixture]
public class TokenDefinitionsSectionGoldenTests
{
    private readonly TokenDefinitionsSection _section = new(new TemplateRenderer());

    private static TokenSpec AwardedTo() => new()
    {
        TokenGuid = "8A8F007A-328E-4D36-9A2E-7CD3C7FC25A1",
        Word = "ILJAwardedTo",
        Name = "IL Judgment - Awarded To",
        Description = "The party, or parties, that are entered on the IL Judgment Component in the Awarded To field.",
        ScriptParm = "2,sbxILAWDAwardedTo",
        BaseMask = "8193",
        TokenCats = "1055",
        MergeCats = "2,4,6",
        HelpText = "The party, or parties, that are entered on the IL Judgment Component in the Awarded To field. If more than one party is selected in the Awarded To multi picker then the names will be separated with a comma and a space. <Name1>, <Name2>, <Name3>  Example: Jim Edwards, Sally Frank, Jill Templeton.",
    };

    private static TokenSpec AwardedAgainst() => new()
    {
        TokenGuid = "5A457D67-45A6-4E1B-8A2A-9E6BCBE4D63C",
        Word = "ILJAwardedAgainst",
        Name = "IL Judgment - Awarded Against",
        Description = "The party, or parties, that are entered on the IL Judgment Component in the Awarded Against field.",
        ScriptParm = "2,sbxILAWDAwardedAgainst",
        BaseMask = "8193",
        TokenCats = "1055",
        MergeCats = "2,4,6",
        HelpText = "The party, or parties, that are entered on the IL Judgment Component in the Awarded Against field on the IL Judgment Component. If more than one party is selected in the Awarded Against multi picker then the names will be separated with a comma and a space. <Name1>, <Name2>, <Name3>  Example: Jim Edwards, Sally Frank, Jill Templeton.",
    };

    private static ComponentSpec Spec(params TokenSpec[] tokens) => new()
    {
        TokenScript = new TokenScriptSpec { Guid = "B4547FB7-66F1-4E3B-A207-B65B6266AD7B" },
        Tokens = [.. tokens],
    };

    private static string Crlf(string text) => text.Replace("\r\n", "\n").Replace("\n", "\r\n");

    [Test]
    public void Render_FirstTwoIlAwardTokens_MatchLines15To21OfTheRealFile()
    {
        var expected = GoldenFiles.ReadLines("IlAward", "Tyler.Meridian.ILAWD.DispositionConfig.imssql", 15, 21);

        Assert.That(Crlf(_section.Render(Spec(AwardedTo(), AwardedAgainst()))!).TrimEnd('\r', '\n'), Is.EqualTo(expected));
    }

    [Test]
    public void Render_SkipsDisabledTokens()
    {
        var text = _section.Render(Spec(AwardedTo(), AwardedAgainst() with { Enabled = false }))!;

        Assert.Multiple(() =>
        {
            Assert.That(text, Does.Contain("ILJAwardedTo"));
            Assert.That(text, Does.Not.Contain("ILJAwardedAgainst"));
        });
    }

    [Test]
    public void Render_NoEnabledTokens_ReturnsNull()
    {
        Assert.That(_section.Render(Spec(AwardedTo() with { Enabled = false })), Is.Null);
    }
}
