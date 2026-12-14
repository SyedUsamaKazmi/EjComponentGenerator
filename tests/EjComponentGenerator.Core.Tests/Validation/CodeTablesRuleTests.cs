using EjComponentGenerator.Core.Spec;
using EjComponentGenerator.Core.Validation.Rules;

namespace EjComponentGenerator.Core.Tests.Validation;

[TestFixture]
public class CodeTablesRuleTests
{
    private readonly CodeTablesRule _rule = new();

    private static CodeTableSpec CompleteTable() => new()
    {
        Name = "uNCAddOrdr",
        DisplayName = "Additional Orders",
        CacheTableId = 100119,
        RightId = 7619,
        RightGroupId = 4209,
        RightTypeId = 45,
        MenuGroupGuid = "a1aa6f7b-90bb-4024-82ca-14d29dd1a8f7",
        MenuItemGuid = "c323cdf8-a862-4a8e-887a-786ec49626cc",
    };

    private static ComponentSpec WithTables(params CodeTableSpec[] tables) =>
        SpecBuilder.Valid() with { CodeTables = [.. tables] };

    [Test]
    public void Check_NoCodeTables_ReturnsNoIssues()
    {
        Assert.That(_rule.Check(SpecBuilder.Valid()), Is.Empty);
    }

    [Test]
    public void Check_CompleteNewTable_ReturnsNoIssues()
    {
        Assert.That(_rule.Check(WithTables(CompleteTable())), Is.Empty);
    }

    [Test]
    public void Check_ReferenceOnlyTable_NeedsNoIds()
    {
        var reference = new CodeTableSpec { Name = "uSentStat", Namespace = "Justice", Create = false };

        Assert.That(_rule.Check(WithTables(reference)), Is.Empty);
    }

    [TestCase("CacheTableId")]
    [TestCase("RightId")]
    [TestCase("RightGroupId")]
    [TestCase("RightTypeId")]
    public void Check_NewTableMissingAnId_IsAnErrorNamingThatId(string missing)
    {
        var table = missing switch
        {
            "CacheTableId" => CompleteTable() with { CacheTableId = null },
            "RightId" => CompleteTable() with { RightId = null },
            "RightGroupId" => CompleteTable() with { RightGroupId = 0 },
            _ => CompleteTable() with { RightTypeId = -1 },
        };

        var message = _rule.Check(WithTables(table)).Single().Message;

        Assert.That(message, Does.Contain(missing switch
        {
            "CacheTableId" => "cache table ID",
            "RightId" => "right ID",
            "RightGroupId" => "right group ID",
            _ => "right type ID",
        }));
    }

    [Test]
    public void Check_NameWithTrailingSpace_IsAnError()
    {
        var issues = _rule.Check(WithTables(CompleteTable() with { Name = "uNCAddOrdr " }));

        Assert.That(issues.Single().Message, Does.Contain("no spaces"));
    }

    [TestCase("")]
    [TestCase("nope")]
    public void Check_BadMenuGuid_IsAnError(string guid)
    {
        var issues = _rule.Check(WithTables(CompleteTable() with { MenuItemGuid = guid }));

        Assert.That(issues.Single().Message, Does.Contain("menu item GUID"));
    }

    [Test]
    public void Check_SameTableTwice_IsAnError()
    {
        var issues = _rule.Check(WithTables(CompleteTable(), CompleteTable()));

        Assert.That(issues.Single().Message, Does.Contain("more than once"));
    }
}
