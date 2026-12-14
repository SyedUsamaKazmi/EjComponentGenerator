using EjComponentGenerator.Core.Generation;
using EjComponentGenerator.Core.Generation.Generators.Db;
using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Tests.Golden;

[TestFixture]
public class TokenScriptSectionGoldenTests
{
    private readonly TokenScriptSection _section = new(new TemplateRenderer());

    private static ComponentSpec IlAwardSpec() => new()
    {
        Identity = new ComponentIdentity { PackageBaseName = "ILAWD", FileStem = "IL_MonetaryAward" },
        Tokens = [new TokenSpec { Word = "ILJAmount" }],
        TokenScript = new TokenScriptSpec
        {
            Guid = "B4547FB7-66F1-4E3B-A207-B65B6266AD7B",
            ShortDescription = "IL Civil Form Tokens Script",
            Description = "Renders the values for the IL Civil Form Tokens",
        },
    };

    private static string Crlf(string text) => text.Replace("\r\n", "\n").Replace("\n", "\r\n");

    [Test]
    public void Render_IlAwardValues_MatchesLines10To13OfTheRealFile()
    {
        var expected = GoldenFiles.ReadLines("IlAward", "Tyler.Meridian.ILAWD.DispositionConfig.imssql", 10, 13);

        Assert.That(Crlf(_section.Render(IlAwardSpec())!).TrimEnd('\r', '\n'), Is.EqualTo(expected));
    }

    [Test]
    public void Render_WithAnAssetNameOverride_UsesIt()
    {
        var spec = IlAwardSpec() with
        {
            TokenScript = IlAwardSpec().TokenScript with { AssetName = "Tyler.Odyssey.CAJudgmentComponent.TokenScript" },
        };

        Assert.That(_section.Render(spec), Does.Contain("source=\"Tyler.Odyssey.CAJudgmentComponent.TokenScript.vbs\""));
    }

    [Test]
    public void Render_NoEnabledTokens_ReturnsNull()
    {
        var spec = IlAwardSpec() with { Tokens = [new TokenSpec { Word = "X", Enabled = false }] };

        Assert.That(_section.Render(spec), Is.Null);
    }
}
