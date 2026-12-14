using EjComponentGenerator.Core.Generation.Generators.Vbs;
using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Tests.Generation;

[TestFixture]
public class ScreenScriptModelBuilderTests
{
    private static ComponentSpec SpecWith(params FieldSpec[] fields) => ScreenXmlGeneratorTests.SampleSpec() with { Fields = [.. fields] };

    [Test]
    public void Build_RequiredFields_AreTheOnesValidated()
    {
        var model = ScreenScriptModelBuilder.Build(SpecWith(
            new FieldSpec { Name = "A", Control = ControlType.DateBox, Required = true },
            new FieldSpec { Name = "B", Control = ControlType.DateBox },
            new FieldSpec { Name = "C", Control = ControlType.Combo, Required = true }));

        Assert.That(model.ValidateIds, Is.EqualTo("\"dbxNCCONFA\", \"cboNCCONFC\""));
    }

    [Test]
    public void Build_RequiredCheckBox_IsNotValidated()
    {
        var model = ScreenScriptModelBuilder.Build(SpecWith(
            new FieldSpec { Name = "A", Control = ControlType.CheckBox, Required = true }));

        Assert.That(model.ValidateIds, Is.Empty);
    }

    [Test]
    public void Build_RequiredDuration_ValidatesEachBox()
    {
        var model = ScreenScriptModelBuilder.Build(SpecWith(
            new FieldSpec { Name = "Min", Control = ControlType.Duration, Required = true, Duration = new DurationOptions() }));

        Assert.That(model.ValidateIds, Is.EqualTo("\"mskNCCONFMinYears\", \"mskNCCONFMinMonths\", \"mskNCCONFMinDays\""));
    }

    [Test]
    public void Build_PartyPickers_AreListedWithDialogTitles()
    {
        var model = ScreenScriptModelBuilder.Build(SpecWith(
            new FieldSpec { Name = "AwardedTo", Label = "Awarded To", Control = ControlType.PartyPicker },
            new FieldSpec { Name = "AwardedAgainst", Label = "Awarded Against", Control = ControlType.PartyPicker }));

        Assert.Multiple(() =>
        {
            Assert.That(model.HasParty, Is.True);
            Assert.That(model.PartyArray, Is.EqualTo("\"sbxNCCONFAwardedTo\", \"sbxNCCONFAwardedAgainst\""));
            Assert.That(model.Parties[0], Is.EqualTo(new ScriptParty("sbxNCCONFAwardedTo", "Select Awarded To")));
        });
    }

    [Test]
    public void Build_NoPartyPickers_HasNoPartySection()
    {
        var model = ScreenScriptModelBuilder.Build(SpecWith(new FieldSpec { Name = "A" }));

        Assert.That(model.HasParty, Is.False);
    }

    [Test]
    public void Build_PackagingFlags_DecideWhichEngineHooksExist()
    {
        var spec = SpecWith() with { Packaging = new PackagingSpec { OnLoadRequired = false, ValidationRequired = true } };

        var model = ScreenScriptModelBuilder.Build(spec);

        Assert.Multiple(() =>
        {
            Assert.That(model.HasOnLoad, Is.False);
            Assert.That(model.HasValidate, Is.True);
        });
    }

    [Test]
    public void Build_Hooks_AreNamedWithCodeKindAndNumber()
    {
        var spec = SpecWith() with
        {
            Hooks =
            [
                new RuleHook { Kind = "EnableWhen", FieldNames = ["A", "B"], Note = "enable B when A is set" },
                new RuleHook { Kind = "EnableWhen", FieldNames = ["C"] },
            ],
        };

        var hooks = ScreenScriptModelBuilder.Build(spec).Hooks;

        Assert.Multiple(() =>
        {
            Assert.That(hooks.Select(h => h.Name), Is.EqualTo(new[] { "NCCONFEnableWhen1", "NCCONFEnableWhen2" }));
            Assert.That(hooks[0].Description, Is.EqualTo("EnableWhen: enable B when A is set"));
            Assert.That(hooks[0].Fields, Is.EqualTo("A, B"));
            Assert.That(hooks[1].Description, Is.EqualTo("EnableWhen"));
        });
    }
}
