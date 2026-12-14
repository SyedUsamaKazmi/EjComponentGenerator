using EjComponentGenerator.Core.Spec;
using EjComponentGenerator.Core.Validation.Rules;

namespace EjComponentGenerator.Core.Tests.Validation;

[TestFixture]
public class CaseCategoriesRuleTests
{
    private const string GuidA = "107CC752-D5D5-4299-B660-7A767BDE85FB";
    private const string GuidB = "D35171E6-4A52-497E-BEE9-40B7D7A49E94";

    private readonly CaseCategoriesRule _rule = new();

    private static ComponentSpec WithCategories(params CaseCategory[] categories) =>
        SpecBuilder.Valid() with { CaseCategories = [.. categories] };

    [Test]
    public void Check_OneValidCategory_ReturnsNoIssues()
    {
        Assert.That(_rule.Check(SpecBuilder.Valid()), Is.Empty);
    }

    [Test]
    public void Check_NoCategories_IsAnError()
    {
        Assert.That(_rule.Check(WithCategories()).Single().Message, Does.Contain("At least one"));
    }

    [Test]
    public void Check_SeveralDistinctCategories_AreAccepted()
    {
        var spec = WithCategories(
            new CaseCategory { Key = "CV", ComponentGuid = GuidA },
            new CaseCategory { Key = "FAM", ComponentGuid = GuidB });

        Assert.That(_rule.Check(spec), Is.Empty);
    }

    [Test]
    public void Check_SameKeyTwice_IsAnError()
    {
        var spec = WithCategories(
            new CaseCategory { Key = "CV", ComponentGuid = GuidA },
            new CaseCategory { Key = "cv", ComponentGuid = GuidB });

        Assert.That(_rule.Check(spec).Single().Message, Does.Contain("more than once"));
    }

    [Test]
    public void Check_SameGuidForTwoCategories_IsAnError()
    {
        var spec = WithCategories(
            new CaseCategory { Key = "CV", ComponentGuid = GuidA },
            new CaseCategory { Key = "FAM", ComponentGuid = GuidA.ToLowerInvariant() });

        Assert.That(_rule.Check(spec).Single().Message, Does.Contain("more than one category"));
    }

    [TestCase("")]
    [TestCase("not-a-guid")]
    public void Check_BadGuid_IsAnError(string guid)
    {
        var spec = WithCategories(new CaseCategory { Key = "CR", ComponentGuid = guid });

        Assert.That(_rule.Check(spec).Single().Message, Does.Contain("GUID"));
    }

    [Test]
    public void Check_BlankKey_IsAnError()
    {
        var spec = WithCategories(new CaseCategory { Key = "", ComponentGuid = GuidA });

        Assert.That(_rule.Check(spec).Single().Message, Does.Contain("key is required"));
    }
}
