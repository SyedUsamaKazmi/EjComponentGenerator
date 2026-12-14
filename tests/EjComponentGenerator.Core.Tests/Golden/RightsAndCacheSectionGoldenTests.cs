using EjComponentGenerator.Core.Generation;
using EjComponentGenerator.Core.Generation.Generators.Db;
using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Tests.Golden;

[TestFixture]
public class RightsAndCacheSectionGoldenTests
{
    private readonly RightsAndCacheSection _section = new(new TemplateRenderer());

    private static ComponentSpec IlAwardSpec() => new()
    {
        Identity = new ComponentIdentity { PackageBaseName = "ILAWD", FileStem = "IL_MonetaryAward" },
        CodeTables =
        [
            new CodeTableSpec
            {
                Name = "uInactvRsn",
                DisplayName = "Inactive Reason",
                RightId = 7619,
                RightTypeId = 45,
                RightGroupId = 4209,
                RightGroupDescription = "Maintain Inactive Reason",
                RightGroupHelpDescription = "The ability to Add, View, Modify and Obsolete Inactive Reason codes.",
                CacheTableId = 100119,
            },
        ],
    };

    private static string Crlf(string text) => text.Replace("\r\n", "\n").Replace("\n", "\r\n");

    [Test]
    public void Render_IlAwardValues_MatchesTheFirstEightLinesOfTheRealFile()
    {
        var expected = GoldenFiles.ReadLines("IlAward", "Tyler.Meridian.ILAWD.DispositionConfig.imssql", 1, 8);

        Assert.That(Crlf(_section.Render(IlAwardSpec())!).TrimEnd('\r', '\n'), Is.EqualTo(expected));
    }

    [Test]
    public void Render_SkipsCodeTablesThatOnlyReferenceAnExistingTable()
    {
        var spec = IlAwardSpec() with
        {
            CodeTables = [.. IlAwardSpec().CodeTables, new CodeTableSpec { Name = "uCore", Create = false, RightId = 1, CacheTableId = 2 }],
        };

        var text = _section.Render(spec)!;

        Assert.Multiple(() =>
        {
            Assert.That(text, Does.Contain("7619"));
            Assert.That(text, Does.Not.Contain("cachetableid=\"2\""));
        });
    }

    [Test]
    public void Render_EscapesTextTheUserTyped()
    {
        var table = IlAwardSpec().CodeTables[0] with { DisplayName = "Fees & \"Fines\"" };

        var text = _section.Render(IlAwardSpec() with { CodeTables = [table] })!;

        Assert.That(text, Does.Contain("desc=\"Fees &amp; &quot;Fines&quot;\""));
    }
}
