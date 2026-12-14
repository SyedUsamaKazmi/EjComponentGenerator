using EjComponentGenerator.Core.Spec;
using EjComponentGenerator.Core.Validation.Rules;

namespace EjComponentGenerator.Core.Tests.Validation;

[TestFixture]
public class CollectionsRuleTests
{
    private readonly CollectionsRule _rule = new();

    private static CollectionSpec ValidCollection() => new()
    {
        ItemName = "JailCredit",
        TableName = "ConfinementJailCredit",
        Schema = "StateNorthCarolina",
        SaveProviderId = 90130,
        LoadProviderId = 90278,
        Fields = [new CollectionField { Name = "NumberOfDays", SqlType = SqlType.Int }],
        RegisterAgainstComponentGuids = ["107CC752-D5D5-4299-B660-7A767BDE85FB"],
    };

    private static ComponentSpec With(CollectionSpec collection) =>
        SpecBuilder.Valid() with { Collections = [collection] };

    [Test]
    public void Check_NoCollections_ReturnsNoIssues()
    {
        Assert.That(_rule.Check(SpecBuilder.Valid()), Is.Empty);
    }

    [Test]
    public void Check_ValidCollection_ReturnsNoIssues()
    {
        Assert.That(_rule.Check(With(ValidCollection())), Is.Empty);
    }

    [Test]
    public void Check_TwoCollectionsWithTheSameItemName_IsAnError()
    {
        var spec = SpecBuilder.Valid() with { Collections = [ValidCollection(), ValidCollection()] };

        Assert.That(_rule.Check(spec).Single().Message, Does.Contain("more than once"));
    }

    [TestCase("ItemName", "item name")]
    [TestCase("TableName", "table name")]
    [TestCase("Schema", "schema")]
    public void Check_BadName_IsAnErrorNamingThePart(string part, string label)
    {
        var collection = part switch
        {
            "ItemName" => ValidCollection() with { ItemName = "Jail Credit" },
            "TableName" => ValidCollection() with { TableName = "" },
            _ => ValidCollection() with { Schema = "State NC" },
        };

        Assert.That(_rule.Check(With(collection)).Single().Message, Does.Contain(label));
    }

    [TestCase(null)]
    [TestCase(0)]
    public void Check_MissingSaveProvider_IsAnError(int? id)
    {
        var issues = _rule.Check(With(ValidCollection() with { SaveProviderId = id }));

        Assert.That(issues.Single().Message, Does.Contain("save provider"));
    }

    [Test]
    public void Check_MissingLoadProvider_IsAnError()
    {
        var issues = _rule.Check(With(ValidCollection() with { LoadProviderId = null }));

        Assert.That(issues.Single().Message, Does.Contain("load provider"));
    }

    [Test]
    public void Check_NoFields_IsAnError()
    {
        var issues = _rule.Check(With(ValidCollection() with { Fields = [] }));

        Assert.That(issues.Single().Message, Does.Contain("at least one field"));
    }

    [Test]
    public void Check_DuplicateFieldNames_IsAnError()
    {
        var fields = new[]
        {
            new CollectionField { Name = "Days", SqlType = SqlType.Int },
            new CollectionField { Name = "days", SqlType = SqlType.Int },
        };

        var issues = _rule.Check(With(ValidCollection() with { Fields = [.. fields] }));

        Assert.That(issues.Single().Message, Does.Contain("more than once"));
    }

    [Test]
    public void Check_TextFieldWithoutLength_IsAnError()
    {
        var fields = new[] { new CollectionField { Name = "Comment", SqlType = SqlType.VarChar } };

        var issues = _rule.Check(With(ValidCollection() with { Fields = [.. fields] }));

        Assert.That(issues.Single().Message, Does.Contain("needs a length"));
    }

    [Test]
    public void Check_NonTextFieldNeedsNoLength()
    {
        Assert.That(_rule.Check(With(ValidCollection())), Is.Empty);
    }

    [TestCase("")]
    [TestCase("nope")]
    public void Check_BadRegistrationGuid_IsAnError(string guid)
    {
        var issues = _rule.Check(With(ValidCollection() with { RegisterAgainstComponentGuids = [guid] }));

        Assert.That(issues.Single().Message, Does.Contain("valid component GUID"));
    }

    [Test]
    public void Check_NoRegistrationGuids_IsAnError()
    {
        var issues = _rule.Check(With(ValidCollection() with { RegisterAgainstComponentGuids = [] }));

        Assert.That(issues.Single().Message, Does.Contain("valid component GUID"));
    }
}
