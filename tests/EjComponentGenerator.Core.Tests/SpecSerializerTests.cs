using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Tests;

[TestFixture]
public class SpecSerializerTests
{
    private static ComponentSpec Sample() => new()
    {
        Identity = new ComponentIdentity
        {
            Code = "CAFEECALC",
            DisplayName = "CA Fee Calculation",
            Kind = ComponentKind.Sentence,
            StateCode = "CA",
            FolderName = "FeeCalculation",
            FileStem = "CAFeeCalculation",
        },
        CaseCategories = [new CaseCategory { Key = "CR", ComponentGuid = "107CC752-D5D5-4299-B660-7A767BDE85FB" }],
        Fields =
        [
            new FieldSpec
            {
                Name = "DownAmount",
                Control = ControlType.MaskedEdit,
                Mask = new MaskOptions { Kind = MaskKind.Currency, Precision = 2, MinValue = 0 },
            },
            new FieldSpec
            {
                Name = "Type",
                Control = ControlType.Combo,
                Choice = new ChoiceOptions { Source = OptionSource.ExistingCodeTable, CacheTable = "Justice.uSentStat" },
            },
        ],
        Output = new OutputSpec { Files = [OutputFile.ScreenXml, OutputFile.AppPackage] },
    };

    [Test]
    public void ToJson_ThenFromJson_ProducesTheSameJson()
    {
        var original = Sample();

        var restored = SpecSerializer.FromJson(SpecSerializer.ToJson(original));

        // Records compare their List members by reference, so compare the serialized form.
        Assert.That(SpecSerializer.ToJson(restored), Is.EqualTo(SpecSerializer.ToJson(original)));
    }

    [Test]
    public void FromJson_RestoresNestedOptions()
    {
        var restored = SpecSerializer.FromJson(SpecSerializer.ToJson(Sample()));

        Assert.Multiple(() =>
        {
            Assert.That(restored.Identity.Code, Is.EqualTo("CAFEECALC"));
            Assert.That(restored.Fields[0].Mask?.Kind, Is.EqualTo(MaskKind.Currency));
            Assert.That(restored.Fields[1].Choice?.CacheTable, Is.EqualTo("Justice.uSentStat"));
            Assert.That(restored.Output.Files, Is.EquivalentTo(new[] { OutputFile.ScreenXml, OutputFile.AppPackage }));
        });
    }

    [Test]
    public void ToJson_StoresEnumsAsStrings()
    {
        var json = SpecSerializer.ToJson(Sample());

        Assert.Multiple(() =>
        {
            Assert.That(json, Does.Contain("\"control\": \"MaskedEdit\""));
            Assert.That(json, Does.Contain("\"kind\": \"Sentence\""));
        });
    }

    [Test]
    public void FromJson_NullDocument_Throws()
    {
        Assert.Throws<InvalidDataException>(() => SpecSerializer.FromJson("null"));
    }
}
