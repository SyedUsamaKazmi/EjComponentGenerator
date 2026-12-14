using EjComponentGenerator.Core.Spec;
using EjComponentGenerator.Core.Validation.Rules;

namespace EjComponentGenerator.Core.Tests.Validation;

[TestFixture]
public class TokensRuleTests
{
    private const string Guid1 = "8A729934-6C30-4B4F-9F2A-0E3D6C9B1A11";
    private const string Guid2 = "5A457D67-45A6-4E1B-8A2A-9E6BCBE4D63C";

    private readonly TokensRule _rule = new();

    private static TokenSpec Token(string word = "NCCONFComment", string guid = Guid1, params string[] fields) => new()
    {
        Word = word,
        TokenGuid = guid,
        FieldNames = fields.Length == 0 ? ["Comment"] : [.. fields],
    };

    private static ComponentSpec WithTokens(params TokenSpec[] tokens) =>
        SpecBuilder.Valid() with { Tokens = [.. tokens] };

    [Test]
    public void Check_NoTokens_ReturnsNoIssues()
    {
        Assert.That(_rule.Check(SpecBuilder.Valid()), Is.Empty);
    }

    [Test]
    public void Check_ValidToken_ReturnsNoIssues()
    {
        Assert.That(_rule.Check(WithTokens(Token())), Is.Empty);
    }

    [Test]
    public void Check_DisabledTokenIsNotChecked()
    {
        var broken = Token(word: "bad word", guid: "") with { Enabled = false };

        Assert.That(_rule.Check(WithTokens(broken)), Is.Empty);
    }

    [Test]
    public void Check_DuplicateWords_IsAnError()
    {
        var issues = _rule.Check(WithTokens(Token(guid: Guid1), Token(guid: Guid2)));

        Assert.That(issues.Single().Message, Does.Contain("more than once"));
    }

    [TestCase("")]
    [TestCase("bad")]
    public void Check_BadGuid_IsAnError(string guid)
    {
        Assert.That(_rule.Check(WithTokens(Token(guid: guid))).Single().Message, Does.Contain("GUID"));
    }

    [Test]
    public void Check_WordWithSpace_IsAnError()
    {
        Assert.That(_rule.Check(WithTokens(Token(word: "NC CONF"))).Single().Message, Does.Contain("no spaces"));
    }

    [Test]
    public void Check_TokenReadingMissingField_NamesTheField()
    {
        var issues = _rule.Check(WithTokens(Token(fields: "Nope")));

        Assert.That(issues.Single().Message, Does.Contain("'Nope'"));
    }

    [Test]
    public void Check_TokenWithNoFields_IsAnError()
    {
        var token = Token() with { FieldNames = [] };

        Assert.That(_rule.Check(WithTokens(token)).Single().Message, Does.Contain("at least one field"));
    }

    [Test]
    public void Check_FieldMatchIsCaseInsensitive()
    {
        Assert.That(_rule.Check(WithTokens(Token(fields: "comment"))), Is.Empty);
    }
}
