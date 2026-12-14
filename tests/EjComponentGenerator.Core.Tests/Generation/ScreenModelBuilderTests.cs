using EjComponentGenerator.Core.Generation.Generators.Screen;
using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Tests.Generation;

[TestFixture]
public class ScreenModelBuilderTests
{
    private static ComponentSpec SpecWith(params FieldSpec[] fields) => new()
    {
        Identity = new ComponentIdentity
        {
            Code = "NCCONF",
            DisplayName = "NC Confinement",
            ScreenTitle = "NC Confinement",
            Kind = ComponentKind.Sentence,
            StateCode = "NC",
            FileStem = "Confinement",
        },
        Fields = [.. fields],
    };

    private static ScreenRow OnlyRow(params FieldSpec[] fields) =>
        ScreenModelBuilder.Build(SpecWith(fields)).Sections.Single().Rows.Single();

    [Test]
    public void Build_Identity_GivesCodeAndScriptSource()
    {
        var model = ScreenModelBuilder.Build(SpecWith());

        Assert.Multiple(() =>
        {
            Assert.That(model.Code, Is.EqualTo("NCCONF"));
            Assert.That(
                model.ScriptSource,
                Is.EqualTo("/CustomExtensions/Dispositions/Scripts/Components/NC/Sentence/Confinement.vbs"));
        });
    }

    [Test]
    public void Build_FieldsInSeveralSections_GroupsByFirstAppearance()
    {
        var model = ScreenModelBuilder.Build(SpecWith(
            new FieldSpec { Name = "A", Section = "Term", Label = "A" },
            new FieldSpec { Name = "B", Section = "Fine", Label = "B" },
            new FieldSpec { Name = "C", Section = "Term", Label = "C" }));

        Assert.Multiple(() =>
        {
            Assert.That(model.Sections.Select(s => s.Title), Is.EqualTo(new[] { "Term", "Fine" }));
            Assert.That(model.Sections[0].Rows.Select(r => r.Label), Is.EqualTo(new[] { "A", "C" }));
        });
    }

    [Test]
    public void Build_EmptySectionName_HasNoTitle()
    {
        var model = ScreenModelBuilder.Build(SpecWith(new FieldSpec { Name = "A", Label = "A" }));

        Assert.That(model.Sections.Single().HasTitle, Is.False);
    }

    [Test]
    public void Build_TextBox_WritesAttributesInFixedOrder()
    {
        var row = OnlyRow(new FieldSpec
        {
            Name = "Comment",
            Label = "Comment",
            TabIndex = 4,
            Text = new TextOptions { Multiline = true, Rows = 3, MaxLength = 8000, EditIcon = true },
        });

        Assert.Multiple(() =>
        {
            Assert.That(row.Kind, Is.EqualTo(ScreenRowKind.TextBox));
            Assert.That(
                row.Attributes,
                Is.EqualTo(
                    "id=\"txtNCCONFComment\" errortag=\"txtNCCONFComment\" tabindex=\"4\" required=\"false\" " +
                    "errorlabel=\"NC Confinement - Comment\" multiline=\"true\" rows=\"3\" maxlength=\"8000\" " +
                    "editicon=\"true\" titlebar=\"Edit Comment\" style=\"width:160px\" " +
                    "onvalidationcomplete=\"VBScript: Call SaveComponentValueDataToXML(me)\""));
        });
    }

    [Test]
    public void Build_RequiredAndDisabledField_WritesBothFlags()
    {
        var row = OnlyRow(new FieldSpec
        {
            Name = "Start", Label = "Start", Control = ControlType.DateBox, Required = true, Disabled = true,
        });

        Assert.Multiple(() =>
        {
            Assert.That(row.Attributes, Does.Contain("required=\"true\""));
            Assert.That(row.Attributes, Does.Contain("disabled=\"true\""));
            Assert.That(row.Attributes, Does.Contain("style=\"width:100px\""));
        });
    }

    [Test]
    public void Build_FieldWithOwnWidth_UsesIt()
    {
        var row = OnlyRow(new FieldSpec { Name = "A", Label = "A", Width = "250px" });

        Assert.That(row.Attributes, Does.Contain("style=\"width:250px\""));
    }

    [Test]
    public void Build_FieldWithIdPrefix_UsesItInTheId()
    {
        var row = OnlyRow(new FieldSpec { Name = "Page", Label = "Page", IdPrefix = "msk" });

        Assert.That(row.Id, Is.EqualTo("mskNCCONFPage"));
    }

    [Test]
    public void Build_MaskedEdit_WritesMaskAndLimits()
    {
        var row = OnlyRow(new FieldSpec
        {
            Name = "Amount",
            Label = "Amount",
            Control = ControlType.MaskedEdit,
            Mask = new MaskOptions { Kind = MaskKind.Currency, Precision = 2, MinValue = 0 },
        });

        Assert.Multiple(() =>
        {
            Assert.That(row.Kind, Is.EqualTo(ScreenRowKind.MaskedEdit));
            Assert.That(row.Attributes, Does.Contain("mask=\"currency\" precision=\"2\" minvalue=\"0\""));
        });
    }

    [Test]
    public void Build_StdTimeMask_KeepsTheEngineSpelling()
    {
        var row = OnlyRow(new FieldSpec
        {
            Name = "At", Label = "At", Control = ControlType.MaskedEdit, Mask = new MaskOptions { Kind = MaskKind.StdTime },
        });

        Assert.That(row.Attributes, Does.Contain("mask=\"stdTime\""));
    }

    [Test]
    public void Build_ComboWithFixedOptions_ListsTheOptions()
    {
        var row = OnlyRow(new FieldSpec
        {
            Name = "Type",
            Label = "Type",
            Control = ControlType.Combo,
            Choice = new ChoiceOptions
            {
                Source = OptionSource.Fixed,
                IncludeEmptyOption = true,
                FixedOptions = [new FixedOption { Value = "1", Code = "C", Description = "Case & Count" }],
            },
        });

        Assert.Multiple(() =>
        {
            Assert.That(row.Kind, Is.EqualTo(ScreenRowKind.Choice));
            Assert.That(row.ChoiceElement, Is.EqualTo("tyl:combo"));
            Assert.That(row.Attributes, Does.Contain("includeemptyoption=\"true\""));
            Assert.That(row.Options.Single(), Is.EqualTo(new ScreenOption("1", "C", "Case &amp; Count")));
            Assert.That(row.CacheTable, Is.Empty);
        });
    }

    [TestCase("Justice.uSentStat", "Justice", "uSentStat")]
    [TestCase("uNCAddOrdr", "CustomJustice", "uNCAddOrdr")]
    public void Build_ComboOverACodeTable_SplitsNamespaceAndTable(string cacheTable, string expectedNamespace, string expectedTable)
    {
        var row = OnlyRow(new FieldSpec
        {
            Name = "Status",
            Label = "Status",
            Control = ControlType.Combo,
            Choice = new ChoiceOptions { Source = OptionSource.ExistingCodeTable, CacheTable = cacheTable },
        });

        Assert.Multiple(() =>
        {
            Assert.That(row.CacheNamespace, Is.EqualTo(expectedNamespace));
            Assert.That(row.CacheTable, Is.EqualTo(expectedTable));
            Assert.That(row.Options, Is.Empty);
        });
    }

    [Test]
    public void Build_MultiPicker_UsesTheMultiPickerElement()
    {
        var row = OnlyRow(new FieldSpec
        {
            Name = "Orders",
            Label = "Orders",
            Control = ControlType.MultiPicker,
            Choice = new ChoiceOptions { Source = OptionSource.NewCodeTable, CacheTable = "uNCAddOrdr" },
        });

        Assert.Multiple(() =>
        {
            Assert.That(row.ChoiceElement, Is.EqualTo("tyl:multipicker"));
            Assert.That(row.Attributes, Does.Contain("style=\"width:250px\""));
        });
    }

    [Test]
    public void Build_Duration_MakesOneBoxPerPartWithOwnTabIndex()
    {
        var row = OnlyRow(new FieldSpec
        {
            Name = "Min", Label = "Minimum", Control = ControlType.Duration, TabIndex = 10, Duration = new DurationOptions(),
        });

        Assert.Multiple(() =>
        {
            Assert.That(row.Kind, Is.EqualTo(ScreenRowKind.Duration));
            Assert.That(row.Parts, Has.Count.EqualTo(3));
            Assert.That(row.Parts[0].Attributes, Does.StartWith("id=\"mskNCCONFMinYears\""));
            Assert.That(row.Parts[1].Attributes, Does.Contain("tabindex=\"11\""));
            Assert.That(row.Parts[2].Attributes, Does.Contain("title=\"Days\""));
            Assert.That(row.Parts[0].Attributes, Does.Contain("errorlabel=\"NC Confinement - Minimum Years\""));
        });
    }

    [Test]
    public void Build_DurationWithHours_AddsAFourthBox()
    {
        var row = OnlyRow(new FieldSpec
        {
            Name = "Min", Label = "Minimum", Control = ControlType.Duration, Duration = new DurationOptions { IncludesHours = true },
        });

        Assert.That(row.Parts[3].Attributes, Does.Contain("id=\"mskNCCONFMinHours\""));
    }

    [Test]
    public void Build_PartyPicker_PointsAtItsClickHandlerAndFlagsTheScreen()
    {
        var model = ScreenModelBuilder.Build(SpecWith(
            new FieldSpec { Name = "AwardedTo", Label = "Awarded To", Control = ControlType.PartyPicker }));
        var row = model.Sections.Single().Rows.Single();

        Assert.Multiple(() =>
        {
            Assert.That(model.HasPartyPicker, Is.True);
            Assert.That(row.Kind, Is.EqualTo(ScreenRowKind.PartyPicker));
            Assert.That(row.Attributes, Does.Contain("onbuttonclick=\"VBScript: Call OnClick_sbxNCCONFAwardedTo(me)\""));
            Assert.That(row.Attributes, Does.Not.Contain("onvalidationcomplete"));
        });
    }

    [Test]
    public void Build_Radio_CarriesItsGroupName()
    {
        var row = OnlyRow(new FieldSpec
        {
            Name = "Term", Label = "Term", Control = ControlType.RadioButton, Radio = new RadioOptions { Group = "rdoNCCONFTerm" },
        });

        Assert.That(row.Attributes, Does.Contain("name=\"rdoNCCONFTerm\""));
    }

    [Test]
    public void Build_LabelWithMarkup_IsEscaped()
    {
        var row = OnlyRow(new FieldSpec { Name = "A", Label = "Fees <&> Costs" });

        Assert.Multiple(() =>
        {
            Assert.That(row.Label, Is.EqualTo("Fees &lt;&amp;&gt; Costs"));
            Assert.That(row.Attributes, Does.Contain("errorlabel=\"NC Confinement - Fees &lt;&amp;&gt; Costs\""));
        });
    }

    [Test]
    public void Build_NoScreenTitle_FallsBackToTheDisplayName()
    {
        var spec = SpecWith(new FieldSpec { Name = "A", Label = "A" });
        spec = spec with { Identity = spec.Identity with { ScreenTitle = "" } };

        var row = ScreenModelBuilder.Build(spec).Sections.Single().Rows.Single();

        Assert.That(row.Attributes, Does.Contain("errorlabel=\"NC Confinement - A\""));
    }
}
