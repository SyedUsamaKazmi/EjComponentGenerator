using EjComponentGenerator.Core.Generation;
using EjComponentGenerator.Core.Generation.Generators.Db;
using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Tests.Golden;

[TestFixture]
public class MenuSectionGoldenTests
{
    private readonly MenuSection _section = new(new TemplateRenderer());

    private static ComponentSpec IlAwardSpec() => new()
    {
        Menu = new MenuSpec
        {
            StateGroup = new MenuGroupSpec { Title = "Illinois", Guid = "76c9c8f3-7a77-422b-91c7-20fb8e523a10" },
            ComponentGroup = new MenuGroupSpec { Title = "Civil", Guid = "a1aa6f7b-90bb-4024-82ca-14d29dd1a8f7" },
            Links =
            [
                new MenuLinkSpec { Title = "Property Types", Guid = "78f35281-4097-4e86-b418-383f32bf7c29", ItemGuid = "11baeb88-1ac0-4ece-a551-d8c844b1663a" },
                new MenuLinkSpec { Title = "Support Types", Guid = "bab3b5ce-4e72-4327-bf2d-f6be0485406b", ItemGuid = "01378c8d-23bf-435b-8bf6-7a6d697f7ad7" },
            ],
        },
        CodeTables =
        [
            new CodeTableSpec
            {
                Name = "uInactvRsn",
                MenuTitle = "Inactive Reasons",
                Description = "Inactive Reason",
                MenuItemGuid = "c323cdf8-a862-4a8e-887a-786ec49626cc",
                RightId = 7619,
                CacheTableId = 100119,
            },
        ],
    };

    private static string Crlf(string text) => text.Replace("\r\n", "\n").Replace("\n", "\r\n");

    [Test]
    public void Render_IlAwardValues_MatchesLines93To120OfTheRealFile()
    {
        // The real file has two blank lines before the block (92 and 93); the first is the section
        // separator, so the section itself starts with the second.
        var expected = GoldenFiles.ReadLines("IlAward", "Tyler.Meridian.ILAWD.DispositionConfig.imssql", 93, 120);

        Assert.That(Crlf(_section.Render(IlAwardSpec())!).TrimEnd('\r', '\n'), Is.EqualTo(expected));
    }

    [Test]
    public void Render_NoLinks_StillEndsAfterTheLastCodeTable()
    {
        var spec = IlAwardSpec() with { Menu = IlAwardSpec().Menu with { Links = [] } };

        var text = _section.Render(spec)!;

        Assert.Multiple(() =>
        {
            Assert.That(text, Does.EndWith("</unity:MenuItem>\n"));
            Assert.That(text, Does.Not.Contain("MenuLink"));
        });
    }

    [Test]
    public void Render_NoMenuGroups_ReturnsNull()
    {
        Assert.That(_section.Render(new ComponentSpec()), Is.Null);
    }

    [Test]
    public void Render_NoCodeTables_HasOnlyTheGroups()
    {
        var spec = IlAwardSpec() with { CodeTables = [], Menu = IlAwardSpec().Menu with { Links = [] } };

        var text = _section.Render(spec)!;

        Assert.Multiple(() =>
        {
            Assert.That(text, Does.Not.Contain("MenuItem"));
            Assert.That(text, Does.EndWith("xmlns:unity=\"unity\" />\n"));
        });
    }
}
