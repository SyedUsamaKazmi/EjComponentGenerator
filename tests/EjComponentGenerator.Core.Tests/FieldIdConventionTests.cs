using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Tests;

[TestFixture]
public class FieldIdConventionTests
{
    [TestCase(ControlType.TextBox, "txt")]
    [TestCase(ControlType.MaskedEdit, "msk")]
    [TestCase(ControlType.DateBox, "dbx")]
    [TestCase(ControlType.Combo, "cbo")]
    [TestCase(ControlType.CheckBox, "chk")]
    [TestCase(ControlType.RadioButton, "rdo")]
    [TestCase(ControlType.MultiPicker, "mpk")]
    [TestCase(ControlType.PartyPicker, "sbx")]
    public void PrefixFor_KnownControl_ReturnsExistingComponentPrefix(ControlType control, string expected)
    {
        Assert.That(FieldIdConvention.PrefixFor(control), Is.EqualTo(expected));
    }

    [Test]
    public void PrefixFor_EveryControlType_HasAPrefix()
    {
        foreach (var control in Enum.GetValues<ControlType>())
        {
            Assert.That(() => FieldIdConvention.PrefixFor(control), Throws.Nothing, $"No prefix for {control}");
        }
    }

    [Test]
    public void IdFor_CombinesPrefixCodeAndName()
    {
        var field = new FieldSpec { Name = "MinimumYears", Control = ControlType.MaskedEdit };

        Assert.That(FieldIdConvention.IdFor("NCCONF", field), Is.EqualTo("mskNCCONFMinimumYears"));
    }

    [Test]
    public void IdFor_WithPrefixOverride_UsesTheOverride()
    {
        var field = new FieldSpec { Name = "DateVacated", Control = ControlType.DateBox, IdPrefix = "db" };

        Assert.That(FieldIdConvention.IdFor("ILAWD", field), Is.EqualTo("dbILAWDDateVacated"));
    }

    [Test]
    public void IdFor_WithoutPrefixOverride_UsesTheConvention()
    {
        var field = new FieldSpec { Name = "DateVacated", Control = ControlType.DateBox };

        Assert.That(FieldIdConvention.IdFor("NCCONF", field), Is.EqualTo("dbxNCCONFDateVacated"));
    }

    [Test]
    public void IdFor_DurationField_Throws()
    {
        var field = new FieldSpec { Name = "Term", Control = ControlType.Duration };

        Assert.Throws<InvalidOperationException>(() => FieldIdConvention.IdFor("ILCRIMINAL", field));
    }

    [Test]
    public void DurationIds_WithoutHours_ReturnsYearsMonthsDays()
    {
        var field = new FieldSpec { Name = "ConfTerm", Control = ControlType.Duration, Duration = new DurationOptions() };

        Assert.That(
            FieldIdConvention.DurationIds("ILCRIMINAL", field),
            Is.EqualTo(new[] { "mskILCRIMINALConfTermYears", "mskILCRIMINALConfTermMonths", "mskILCRIMINALConfTermDays" }));
    }

    [Test]
    public void DurationIds_WithHours_AppendsHoursLast()
    {
        var field = new FieldSpec
        {
            Name = "ConfTerm",
            Control = ControlType.Duration,
            Duration = new DurationOptions { IncludesHours = true },
        };

        var ids = FieldIdConvention.DurationIds("ILCRIMINAL", field);

        Assert.Multiple(() =>
        {
            Assert.That(ids, Has.Count.EqualTo(4));
            Assert.That(ids[^1], Is.EqualTo("mskILCRIMINALConfTermHours"));
        });
    }
}
