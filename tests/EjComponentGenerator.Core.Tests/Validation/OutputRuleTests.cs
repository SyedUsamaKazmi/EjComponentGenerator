using EjComponentGenerator.Core.Spec;
using EjComponentGenerator.Core.Validation;
using EjComponentGenerator.Core.Validation.Rules;

namespace EjComponentGenerator.Core.Tests.Validation;

[TestFixture]
public class OutputRuleTests
{
    private readonly OutputRule _rule = new();

    private static ComponentSpec WithOutput(string destination, params OutputFile[] files) =>
        SpecBuilder.Valid() with
        {
            Packaging = new PackagingSpec { EjNumber = "7058" },
            Output = new OutputSpec { DestinationPath = destination, Files = [.. files] },
        };

    [Test]
    public void Check_DestinationAndOneFile_ReturnsNoIssues()
    {
        Assert.That(_rule.Check(WithOutput(@"C:\out", OutputFile.ScreenXml)), Is.Empty);
    }

    [TestCase("")]
    [TestCase("  ")]
    public void Check_MissingDestination_IsAnError(string destination)
    {
        var issues = _rule.Check(WithOutput(destination, OutputFile.ScreenXml));

        Assert.That(issues.Single().Location, Is.EqualTo("Output.DestinationPath"));
    }

    [Test]
    public void Check_DestinationWithInvalidCharacter_IsAnError()
    {
        var issues = _rule.Check(WithOutput("C:\\out\0folder", OutputFile.ScreenXml));

        Assert.That(issues.Single().Message, Does.Contain("not allowed"));
    }

    [Test]
    public void Check_NoFilesChosen_IsAnError()
    {
        Assert.That(_rule.Check(WithOutput(@"C:\out")).Single().Location, Is.EqualTo("Output.Files"));
    }

    [Test]
    public void Check_PublishBatWithoutEjNumber_IsAnError()
    {
        var spec = WithOutput(@"C:\out", OutputFile.PublishBat) with { Packaging = new PackagingSpec() };

        Assert.That(_rule.Check(spec).Single().Location, Is.EqualTo("Packaging.EjNumber"));
    }

    [Test]
    public void Check_TokenScriptWithNoEnabledTokens_IsAWarningNotAnError()
    {
        var issues = _rule.Check(WithOutput(@"C:\out", OutputFile.TokenScriptVbs)).ToList();

        Assert.That(issues.Single().Severity, Is.EqualTo(Severity.Warning));
    }

    [Test]
    public void Check_CollectionFileWithoutCollection_IsAWarning()
    {
        var issues = _rule.Check(WithOutput(@"C:\out", OutputFile.CollectionSql)).ToList();

        Assert.That(issues.Single().Location, Is.EqualTo("Collections"));
    }

    [Test]
    public void Check_CodeTableFileWithoutNewTable_IsAWarning()
    {
        var issues = _rule.Check(WithOutput(@"C:\out", OutputFile.CodeTableXml)).ToList();

        Assert.That(issues.Single().Location, Is.EqualTo("CodeTables"));
    }
}
