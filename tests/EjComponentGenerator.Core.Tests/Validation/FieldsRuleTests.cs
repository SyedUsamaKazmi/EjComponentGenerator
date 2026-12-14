using EjComponentGenerator.Core.Spec;
using EjComponentGenerator.Core.Validation;
using EjComponentGenerator.Core.Validation.Rules;

namespace EjComponentGenerator.Core.Tests.Validation;

[TestFixture]
public class FieldsRuleTests
{
    private readonly FieldsRule _rule = new();

    private static ComponentSpec WithFields(params FieldSpec[] fields) => SpecBuilder.Valid() with { Fields = [.. fields] };

    private static FieldSpec Combo(ChoiceOptions? choice) =>
        new() { Name = "Status", Control = ControlType.Combo, Choice = choice };

    [Test]
    public void Check_ValidTextBox_ReturnsNoIssues()
    {
        Assert.That(_rule.Check(SpecBuilder.Valid()), Is.Empty);
    }

    [Test]
    public void Check_DuplicateNamesIgnoringCase_IsAnError()
    {
        var spec = WithFields(
            new FieldSpec { Name = "Comment", Control = ControlType.TextBox },
            new FieldSpec { Name = "comment", Control = ControlType.DateBox });

        Assert.That(_rule.Check(spec).Single().Message, Does.Contain("more than once"));
    }

    [TestCase("")]
    [TestCase("Has Space")]
    [TestCase("1Starts")]
    [TestCase("Under_score")]
    public void Check_BadName_IsAnError(string name)
    {
        var spec = WithFields(new FieldSpec { Name = name, Control = ControlType.TextBox });

        Assert.That(_rule.Check(spec), Has.Some.Matches<ValidationIssue>(i => i.Message.Contains("letters and digits")));
    }

    [Test]
    public void Check_MaskedEditWithoutMask_IsAnError()
    {
        var spec = WithFields(new FieldSpec { Name = "Amount", Control = ControlType.MaskedEdit });

        Assert.That(_rule.Check(spec).Single().Message, Does.Contain("mask"));
    }

    [Test]
    public void Check_MaskedEditWithMask_IsAccepted()
    {
        var spec = WithFields(new FieldSpec
        {
            Name = "Amount",
            Control = ControlType.MaskedEdit,
            Mask = new MaskOptions { Kind = MaskKind.Currency },
        });

        Assert.That(_rule.Check(spec), Is.Empty);
    }

    [Test]
    public void Check_ComboWithoutChoice_IsAnError()
    {
        Assert.That(_rule.Check(WithFields(Combo(null))).Single().Message, Does.Contain("where its values come from"));
    }

    [Test]
    public void Check_FixedComboWithNoOptions_IsAnError()
    {
        var spec = WithFields(Combo(new ChoiceOptions { Source = OptionSource.Fixed }));

        Assert.That(_rule.Check(spec).Single().Message, Does.Contain("at least one option"));
    }

    [Test]
    public void Check_FixedComboWithDuplicateValues_IsAnError()
    {
        var spec = WithFields(Combo(new ChoiceOptions
        {
            Source = OptionSource.Fixed,
            FixedOptions =
            [
                new FixedOption { Value = "1", Description = "A" },
                new FixedOption { Value = "1", Description = "B" },
            ],
        }));

        Assert.That(_rule.Check(spec).Single().Message, Does.Contain("'1'"));
    }

    [TestCase("uSentStat")]
    [TestCase("Justice. uSentStat")]
    [TestCase("Justice.uSentStat ")]
    public void Check_CodeTableNotNamespaceDotTable_IsAnError(string cacheTable)
    {
        var spec = WithFields(Combo(new ChoiceOptions { Source = OptionSource.ExistingCodeTable, CacheTable = cacheTable }));

        Assert.That(_rule.Check(spec).Single().Message, Does.Contain("Namespace.Table"));
    }

    [Test]
    public void Check_ComboOnExistingCodeTable_IsAccepted()
    {
        var spec = WithFields(Combo(new ChoiceOptions { Source = OptionSource.ExistingCodeTable, CacheTable = "Justice.uSentStat" }));

        Assert.That(_rule.Check(spec), Is.Empty);
    }

    [Test]
    public void Check_RadioWithoutGroup_IsAnError()
    {
        var spec = WithFields(new FieldSpec { Name = "Pick", Control = ControlType.RadioButton });

        Assert.That(_rule.Check(spec).Single().Message, Does.Contain("group"));
    }

    [Test]
    public void Check_DurationWithoutOptions_IsAnError()
    {
        var spec = WithFields(new FieldSpec { Name = "Term", Control = ControlType.Duration });

        Assert.That(_rule.Check(spec).Single().Message, Does.Contain("duration"));
    }
}
