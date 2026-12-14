using EjComponentGenerator.Core.Generation;
using EjComponentGenerator.Core.Generation.Generators;
using EjComponentGenerator.Core.Spec;
using EjComponentGenerator.Core.Tests.Golden;

namespace EjComponentGenerator.Core.Tests.Generation;

[TestFixture]
public class ScreenScriptGeneratorTests
{
    private static ComponentSpec SampleSpec() => ScreenXmlGeneratorTests.SampleSpec() with
    {
        Fields =
        [
            new FieldSpec { Name = "AwardedTo", Label = "Awarded To", Control = ControlType.PartyPicker, Required = true },
            new FieldSpec { Name = "Start", Label = "Start", Control = ControlType.DateBox, Required = true },
        ],
        Hooks = [new RuleHook { Kind = "EnableWhen", FieldNames = ["Start"], Note = "enable when set" }],
    };

    private static GeneratedFile Generate(ComponentSpec spec) =>
        new ScreenScriptGenerator(new TemplateRenderer()).Generate(spec).Single();

    [Test]
    public void Generate_Sample_WritesUnderScriptsWithTheFileStem()
    {
        var file = Generate(SampleSpec());

        Assert.Multiple(() =>
        {
            Assert.That(file.RelativePath, Does.EndWith(Path.Combine("Scripts", "Confinement.vbs")));
            Assert.That(file.Kind, Is.EqualTo(OutputFile.ScreenScriptVbs));
            Assert.That(file.Encoding, Is.EqualTo(FileEncoding.Utf8));
            Assert.That(file.LineEnding, Is.EqualTo(LineEnding.CrLf));
        });
    }

    [Test]
    public void Generate_Sample_MatchesTheReviewedFixtureByteForByte()
    {
        GoldenFiles.AssertSameBytes(GoldenFiles.Read("Generated", "screen-script-sample.vbs"), Generate(SampleSpec()));
    }

    [Test]
    public void Generate_Sample_StartsValidationAsValidAndOnlyAndsResults()
    {
        var content = Generate(SampleSpec()).Content;

        Assert.Multiple(() =>
        {
            Assert.That(content, Does.Contain("Dim bValid : bValid = True"));
            Assert.That(content, Does.Contain("bValid = bValid And Not eval("));
        });
    }

    [Test]
    public void Generate_SampleHook_BecomesAnEmptyFunctionWithItsNote()
    {
        var content = Generate(SampleSpec()).Content;

        Assert.Multiple(() =>
        {
            Assert.That(content, Does.Contain("' EnableWhen: enable when set"));
            Assert.That(content, Does.Contain("Function NCCONFEnableWhen1(oElement)\r\n  ' TODO: write the rule.\r\nEnd Function".Replace("\r\n", "\n")));
        });
    }

    [Test]
    public void Generate_NoPartyPickers_HasNoPartyHelpers()
    {
        var spec = SampleSpec() with { Fields = [new FieldSpec { Name = "Start", Label = "Start", Control = ControlType.DateBox }] };

        var content = Generate(spec).Content;

        Assert.Multiple(() =>
        {
            Assert.That(content, Does.Not.Contain("SelectParties"));
            Assert.That(content, Does.Not.Contain("SetPartyCompValNodes"));
        });
    }

    [Test]
    public void Generate_OnLoadNotRequired_LeavesOutOnLoad()
    {
        var spec = SampleSpec() with { Packaging = new PackagingSpec { OnLoadRequired = false } };

        var content = Generate(spec).Content;

        Assert.Multiple(() =>
        {
            Assert.That(content, Does.Not.Contain("Function OnLoad_NCCONF"));
            Assert.That(content, Does.Contain("Function ValidateComponent_NCCONF"));
        });
    }

    [Test]
    public void Generate_NoHooksAndNoParties_StillEndsWithOneLineBreak()
    {
        var spec = SampleSpec() with { Fields = [], Hooks = [] };

        var content = Generate(spec).Content;

        Assert.That(content, Does.EndWith("End Function\n").And.Not.EndWith("\n\n"));
    }
}
