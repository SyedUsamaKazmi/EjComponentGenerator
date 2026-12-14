using EjComponentGenerator.Core.Generation;
using EjComponentGenerator.Core.Generation.Generators.Db;
using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Tests.Golden;

[TestFixture]
public class ComponentRegistrationSectionGoldenTests
{
    private readonly ComponentRegistrationSection _section = new(new TemplateRenderer());

    private static FieldSpec Field(string name, ControlType control, string? idPrefix = null, string? cacheTable = null) => new()
    {
        Name = name,
        Control = control,
        IdPrefix = idPrefix,
        Choice = cacheTable is null ? null : new ChoiceOptions { Source = OptionSource.ExistingCodeTable, CacheTable = cacheTable },
    };

    /// <summary>The 19 stored controls of IL Award, in the order the real file lists them.</summary>
    private static List<FieldSpec> IlAwardFields() =>
    [
        Field("AwardedTo", ControlType.PartyPicker),
        Field("AwardedAgainst", ControlType.PartyPicker),
        Field("Amount", ControlType.MaskedEdit),
        Field("Additionals", ControlType.TextBox),
        Field("ReleaseBook", ControlType.MaskedEdit),
        Field("Page", ControlType.MaskedEdit),
        Field("DateVacated", ControlType.DateBox, "db"),
        Field("DateReleased", ControlType.DateBox, "db"),
        Field("DateEntered", ControlType.DateBox, "db"),
        Field("DateDocketed", ControlType.DateBox, "db"),
        Field("DateExpires", ControlType.DateBox, "db"),
        Field("DateInactive", ControlType.DateBox, "db"),
        Field("InactiveReason", ControlType.Combo, cacheTable: "CustomJustice.uInactvRsn"),
        Field("SupportType", ControlType.Combo, cacheTable: "Justice.uSupport"),
        Field("Frequency", ControlType.Combo, cacheTable: "Operations.sTimeUnit"),
        Field("PropertySale", ControlType.MaskedEdit),
        Field("PropertyType", ControlType.Combo, cacheTable: "Justice.uProperty"),
        Field("AdminEndDate", ControlType.DateBox, "db"),
    ];

    private static ComponentSpec IlAwardSpec() => new()
    {
        Identity = new ComponentIdentity
        {
            Code = "ILAWD",
            DisplayName = "IL Civil Judgment Component",
            Kind = ComponentKind.Judgment,
            StateCode = "IL",
            FileStem = "IL_MonetaryAward",
        },
        CaseCategories =
        [
            new CaseCategory { Key = "CV", ComponentGuid = "D35171E6-4A52-497E-BEE9-40B7D7A49E94" },
            new CaseCategory { Key = "FAM", ComponentGuid = "D9FD3B83-CB22-4E9B-8852-4020C70281EE" },
            new CaseCategory { Key = "PR", ComponentGuid = "0BDFEBEC-893F-4171-A0E4-8617ABE96919" },
        ],
        Fields = IlAwardFields(),
    };

    private static string Crlf(string text) => text.Replace("\r\n", "\n").Replace("\n", "\r\n");

    [Test]
    public void Render_IlAwardValues_MatchesLines68To91OfTheRealFile()
    {
        var expected = GoldenFiles.ReadLines("IlAward", "Tyler.Meridian.ILAWD.DispositionConfig.imssql", 68, 91);

        Assert.That(Crlf(_section.Render(IlAwardSpec())!).TrimEnd('\r', '\n'), Is.EqualTo(expected));
    }

    [Test]
    public void Render_DurationGroup_RegistersEachPart()
    {
        var spec = IlAwardSpec() with
        {
            Identity = IlAwardSpec().Identity with { Code = "NCCONF" },
            Fields = [new FieldSpec { Name = "Term", Control = ControlType.Duration, Duration = new DurationOptions { IncludesHours = true } }],
        };

        var text = _section.Render(spec)!;

        Assert.Multiple(() =>
        {
            Assert.That(text, Does.Contain("fieldname=\"mskNCCONFTermYears\""));
            Assert.That(text, Does.Contain("fieldname=\"mskNCCONFTermMonths\""));
            Assert.That(text, Does.Contain("fieldname=\"mskNCCONFTermDays\""));
            Assert.That(text, Does.Contain("fieldname=\"mskNCCONFTermHours\""));
        });
    }

    [Test]
    public void Render_ComboWithFixedOptions_HasNoCacheTable()
    {
        var spec = IlAwardSpec() with
        {
            Fields = [new FieldSpec { Name = "Kind", Control = ControlType.Combo, Choice = new ChoiceOptions { Source = OptionSource.Fixed } }],
        };

        Assert.That(_section.Render(spec), Does.Contain("fieldname=\"cboILAWDKind\" hasusercode=\"false\""));
    }

    [Test]
    public void Render_TermComponentAndFlags_AreWrittenAsTheEngineExpectsThem()
    {
        var spec = IlAwardSpec() with
        {
            Packaging = new PackagingSpec { IsTermComponent = true, SortOrder = 4, OnLoadRequired = false, ValidationRequired = false },
        };

        var text = _section.Render(spec)!;

        Assert.That(text, Does.Contain("istermcomponent=\"1\" sortorder=\"4\" onloadrequired=\"false\" validationrequired=\"false\""));
    }
}
