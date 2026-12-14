using EjComponentGenerator.Core.Generation;
using EjComponentGenerator.Core.Spec;
using EjComponentGenerator.Core.Validation;
using NSubstitute;

namespace EjComponentGenerator.Core.Tests.Generation;

[TestFixture]
public class ComponentGenerationServiceTests
{
    private static GeneratedFile File(string path, OutputFile kind) =>
        new(path, "x", FileEncoding.Utf8, LineEnding.CrLf, kind);

    private static IFileGenerator Generator(OutputFile kind, bool applies, params string[] paths)
    {
        var generator = Substitute.For<IFileGenerator>();
        generator.Kind.Returns(kind);
        generator.Applies(Arg.Any<ComponentSpec>()).Returns(applies);
        generator.Generate(Arg.Any<ComponentSpec>()).Returns(paths.Select(p => File(p, kind)));
        return generator;
    }

    private static SpecValidator Validator(params ValidationIssue[] issues)
    {
        var rule = Substitute.For<ISpecRule>();
        rule.Check(Arg.Any<ComponentSpec>()).Returns(issues);
        return new SpecValidator([rule]);
    }

    private static ComponentSpec Wanting(params OutputFile[] kinds) =>
        new() { Output = new OutputSpec { Files = [.. kinds] } };

    [Test]
    public void Generate_InvalidSpec_ReturnsTheIssuesAndNoFiles()
    {
        var generator = Generator(OutputFile.PublishBat, true, "a.bat");
        var service = new ComponentGenerationService(Validator(ValidationIssue.Error("X", "bad")), [generator]);

        var result = service.Generate(Wanting(OutputFile.PublishBat));

        Assert.Multiple(() =>
        {
            Assert.That(result.Succeeded, Is.False);
            Assert.That(result.Files, Is.Empty);
            Assert.That(result.Validation.Errors.Single().Message, Is.EqualTo("bad"));
        });
        generator.DidNotReceive().Generate(Arg.Any<ComponentSpec>());
    }

    [Test]
    public void Generate_OnlyRunsGeneratorsTheUserAskedFor()
    {
        var wanted = Generator(OutputFile.PublishBat, true, "a.bat");
        var notWanted = Generator(OutputFile.PreCheck, true, "b.imspre");
        var service = new ComponentGenerationService(Validator(), [wanted, notWanted]);

        var result = service.Generate(Wanting(OutputFile.PublishBat));

        Assert.That(result.Files.Select(f => f.RelativePath), Is.EqualTo(new[] { "a.bat" }));
        notWanted.DidNotReceive().Generate(Arg.Any<ComponentSpec>());
    }

    [Test]
    public void Generate_SkipsAGeneratorThatHasNothingForThisSpec()
    {
        var nothingToSay = Generator(OutputFile.CodeTableXml, applies: false, "x.xml");
        var service = new ComponentGenerationService(Validator(), [nothingToSay]);

        var result = service.Generate(Wanting(OutputFile.CodeTableXml));

        Assert.Multiple(() =>
        {
            Assert.That(result.Succeeded, Is.True);
            Assert.That(result.Files, Is.Empty);
        });
    }

    [Test]
    public void Generate_CollectsEveryFileOfAGeneratorThatMakesSeveral()
    {
        var service = new ComponentGenerationService(Validator(), [Generator(OutputFile.CodeTableXml, true, "a.xml", "b.xml")]);

        var result = service.Generate(Wanting(OutputFile.CodeTableXml));

        Assert.That(result.Files.Select(f => f.RelativePath), Is.EqualTo(new[] { "a.xml", "b.xml" }));
    }

    [Test]
    public void Generate_WarningsDoNotStopGeneration()
    {
        var service = new ComponentGenerationService(
            Validator(ValidationIssue.Warning("X", "careful")), [Generator(OutputFile.PublishBat, true, "a.bat")]);

        var result = service.Generate(Wanting(OutputFile.PublishBat));

        Assert.Multiple(() =>
        {
            Assert.That(result.Succeeded, Is.True);
            Assert.That(result.Files, Has.Count.EqualTo(1));
            Assert.That(result.Validation.Warnings.Single().Message, Is.EqualTo("careful"));
        });
    }

    [Test]
    public void Generate_NoFilesRequested_ReturnsNothing()
    {
        var service = new ComponentGenerationService(Validator(), [Generator(OutputFile.PublishBat, true, "a.bat")]);

        Assert.That(service.Generate(new ComponentSpec()).Files, Is.Empty);
    }
}
