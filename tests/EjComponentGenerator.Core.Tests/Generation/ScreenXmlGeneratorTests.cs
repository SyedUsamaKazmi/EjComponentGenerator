using System.Xml.Linq;
using EjComponentGenerator.Core.Generation;
using EjComponentGenerator.Core.Generation.Generators;
using EjComponentGenerator.Core.Spec;
using EjComponentGenerator.Core.Tests.Golden;

namespace EjComponentGenerator.Core.Tests.Generation;

[TestFixture]
public class ScreenXmlGeneratorTests
{
    internal static ComponentSpec SampleSpec() => new()
    {
        Identity = new ComponentIdentity
        {
            Code = "NCCONF",
            DisplayName = "NC Confinement",
            ScreenTitle = "NC Confinement",
            Kind = ComponentKind.Sentence,
            StateCode = "NC",
            FolderName = "Confinement",
            FileStem = "Confinement",
        },
        Fields =
        [
            new FieldSpec { Name = "Status", Label = "Status", Section = "Term", TabIndex = 1, Required = true, Control = ControlType.Combo,
                Choice = new ChoiceOptions { Source = OptionSource.ExistingCodeTable, CacheTable = "Justice.uSentStat" } },
            new FieldSpec { Name = "Type", Label = "Type", Section = "Term", TabIndex = 2, Control = ControlType.Combo,
                Choice = new ChoiceOptions
                {
                    Source = OptionSource.Fixed,
                    FixedOptions = [new FixedOption { Value = "1", Code = "1", Description = "Case" }, new FixedOption { Value = "2", Code = "2", Description = "Count" }],
                } },
            new FieldSpec { Name = "Min", Label = "Minimum", Section = "Term", TabIndex = 3, Control = ControlType.Duration, Duration = new DurationOptions() },
            new FieldSpec { Name = "Stayed", Label = "Stayed", Section = "Term", TabIndex = 6, Control = ControlType.CheckBox },
            new FieldSpec { Name = "Start", Label = "Start Date", Section = "Dates", TabIndex = 7, Control = ControlType.DateBox },
            new FieldSpec { Name = "Comment", Label = "Comment", Section = "Dates", TabIndex = 8,
                Text = new TextOptions { Multiline = true, Rows = 3, MaxLength = 8000 } },
        ],
    };

    private static GeneratedFile Generate(ComponentSpec spec) =>
        new ScreenXmlGenerator(new TemplateRenderer()).Generate(spec).Single();

    [Test]
    public void Generate_Sample_WritesUnderScreenbuilderWithTheFileStem()
    {
        var file = Generate(SampleSpec());

        Assert.Multiple(() =>
        {
            Assert.That(file.RelativePath, Does.EndWith(Path.Combine("Screenbuilder", "Confinement.xml")));
            Assert.That(file.Kind, Is.EqualTo(OutputFile.ScreenXml));
            Assert.That(file.Encoding, Is.EqualTo(FileEncoding.Utf8));
            Assert.That(file.LineEnding, Is.EqualTo(LineEnding.CrLf));
        });
    }

    [Test]
    public void Generate_Sample_IsWellFormedXml()
    {
        var wrapped = Generate(SampleSpec()).Content;

        Assert.DoesNotThrow(() => XDocument.Parse(wrapped));
    }

    [Test]
    public void Generate_Sample_MatchesTheReviewedFixtureByteForByte()
    {
        GoldenFiles.AssertSameBytes(GoldenFiles.Read("Generated", "screen-sample.xml"), Generate(SampleSpec()));
    }

    [Test]
    public void Generate_WithAPartyPicker_LoadsThePartyScripts()
    {
        var spec = SampleSpec() with
        {
            Fields = [new FieldSpec { Name = "AwardedTo", Label = "Awarded To", Control = ControlType.PartyPicker }],
        };

        var content = Generate(spec).Content;

        Assert.Multiple(() =>
        {
            Assert.That(content, Does.Contain("/CaseManagement/Parties/Scripts/PartyPicker.vbs"));
            Assert.That(content, Does.Contain("<tyl:sandbox id=\"sbxNCCONFAwardedTo\""));
            Assert.DoesNotThrow(() => XDocument.Parse(content));
        });
    }

    [Test]
    public void Generate_WithoutAPartyPicker_DoesNotLoadThePartyScripts()
    {
        Assert.That(Generate(SampleSpec()).Content, Does.Not.Contain("PartyPicker.vbs"));
    }

    [Test]
    public void Generate_WithARadio_WritesAnInputWithItsLabel()
    {
        var spec = SampleSpec() with
        {
            Fields = [new FieldSpec { Name = "Term", Label = "Term", Control = ControlType.RadioButton, Radio = new RadioOptions { Group = "rdoNCCONFTerm" } }],
        };

        var content = Generate(spec).Content;

        Assert.Multiple(() =>
        {
            Assert.That(content, Does.Contain("<input type=\"radio\" class=\"ssRadio WithLabel\" id=\"rdoNCCONFTerm\""));
            Assert.That(content, Does.Contain("name=\"rdoNCCONFTerm\""));
            Assert.That(content, Does.Contain("<label for=\"rdoNCCONFTerm\" class=\"ssLabel\">Term</label>"));
        });
    }
}
