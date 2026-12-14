using EjComponentGenerator.Core.Generation;
using EjComponentGenerator.Core.Generation.Generators;
using EjComponentGenerator.Core.Generation.Generators.Db;
using EjComponentGenerator.Core.Spec;
using NSubstitute;

namespace EjComponentGenerator.Core.Tests.Golden;

[TestFixture]
public class DbPackageGoldenTests
{
    private static ComponentSpec IlAwardSpec() =>
        SpecSerializer.FromJson(System.Text.Encoding.UTF8.GetString(GoldenFiles.Read("IlAward", "spec.json")));

    [Test]
    public void Generate_FromTheIlAwardSpec_MatchesTheRealFileByteForByte()
    {
        var generated = DbPackageGenerator.Create(new TemplateRenderer()).Generate(IlAwardSpec()).Single();

        GoldenFiles.AssertSameBytes(GoldenFiles.Read("IlAward", "Tyler.Meridian.ILAWD.DispositionConfig.imssql"), generated);
    }

    [Test]
    public void Generate_NamesTheFileAfterTheConfigPackage()
    {
        var generated = DbPackageGenerator.Create(new TemplateRenderer()).Generate(IlAwardSpec()).Single();

        Assert.That(Path.GetFileName(generated.RelativePath), Is.EqualTo("Tyler.Meridian.ILAWD.DispositionConfig.imssql"));
    }

    [Test]
    public void Generate_JoinsSectionsInOrder_WithABlankLineBetweenAndSkipsNullOnes()
    {
        var first = Substitute.For<IDbPackageSection>();
        var skipped = Substitute.For<IDbPackageSection>();
        var last = Substitute.For<IDbPackageSection>();
        first.Render(Arg.Any<ComponentSpec>()).Returns("A\n");
        skipped.Render(Arg.Any<ComponentSpec>()).Returns((string?)null);
        last.Render(Arg.Any<ComponentSpec>()).Returns("B\n");

        var generated = new DbPackageGenerator([first, skipped, last]).Generate(new ComponentSpec()).Single();

        Assert.That(generated.Content, Is.EqualTo("A\n\nB\n\n</package>"));
    }
}
