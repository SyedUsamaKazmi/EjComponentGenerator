using EjComponentGenerator.Core.Validation;
using EjComponentGenerator.Core.Validation.Rules;

namespace EjComponentGenerator.Core.Tests.Validation;

[TestFixture]
public class IdentityRuleTests
{
    private readonly IdentityRule _rule = new();

    [Test]
    public void Check_ValidIdentity_ReturnsNoIssues()
    {
        Assert.That(_rule.Check(SpecBuilder.Valid()), Is.Empty);
    }

    [TestCase("")]
    [TestCase("   ")]
    public void Check_MissingCode_IsAnError(string code)
    {
        var issues = _rule.Check(SpecBuilder.WithIdentity(i => i with { Code = code })).ToList();

        Assert.That(issues, Has.Exactly(1).Matches<ValidationIssue>(
            issue => issue.Severity == Severity.Error && issue.Location == "Identity.Code"));
    }

    [Test]
    public void Check_CodeLongerThanTen_IsAnError()
    {
        var issues = _rule.Check(SpecBuilder.WithIdentity(i => i with { Code = "ABCDEFGHIJK" })).ToList();

        Assert.That(issues.Single().Message, Does.Contain("maximum is 10"));
    }

    [Test]
    public void Check_CodeOfExactlyTen_IsAccepted()
    {
        Assert.That(_rule.Check(SpecBuilder.WithIdentity(i => i with { Code = "ILCRIMINAL" })), Is.Empty);
    }

    [TestCase("nc conf")]
    [TestCase("ncconf")]
    [TestCase("1NCCONF")]
    [TestCase("NC-CONF")]
    public void Check_CodeWithBadShape_IsAnError(string code)
    {
        var issues = _rule.Check(SpecBuilder.WithIdentity(i => i with { Code = code })).ToList();

        Assert.That(issues, Has.Some.Matches<ValidationIssue>(issue => issue.Message.Contains("upper-case")));
    }

    [TestCase("Identity.FileStem")]
    [TestCase("Identity.FolderName")]
    [TestCase("Identity.DisplayName")]
    [TestCase("Identity.StateCode")]
    public void Check_BlankRequiredText_IsAnErrorAtThatLocation(string location)
    {
        var spec = SpecBuilder.WithIdentity(i => location switch
        {
            "Identity.FileStem" => i with { FileStem = "" },
            "Identity.FolderName" => i with { FolderName = "" },
            "Identity.DisplayName" => i with { DisplayName = "" },
            _ => i with { StateCode = "" },
        });

        Assert.That(_rule.Check(spec).Select(issue => issue.Location), Does.Contain(location));
    }

    [Test]
    public void Check_FileStemWithUnderscore_IsAccepted()
    {
        var issues = _rule.Check(SpecBuilder.WithIdentity(i => i with { FileStem = "IL_MonetaryAward" }));

        Assert.That(issues, Is.Empty);
    }

    [Test]
    public void Check_FolderNameWithUnderscore_IsStillAnError()
    {
        var issues = _rule.Check(SpecBuilder.WithIdentity(i => i with { FolderName = "IL_Award" }));

        Assert.That(issues.Single().Location, Is.EqualTo("Identity.FolderName"));
    }

    [Test]
    public void Check_FileStemWithSpace_IsAnError()
    {
        var issues = _rule.Check(SpecBuilder.WithIdentity(i => i with { FileStem = "CA Fee" }));

        Assert.That(issues.Single().Location, Is.EqualTo("Identity.FileStem"));
    }
}
