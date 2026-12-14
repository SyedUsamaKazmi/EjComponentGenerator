using EjComponentGenerator.Core.Generation;
using EjComponentGenerator.Core.Generation.Generators;
using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Tests.Golden;

[TestFixture]
public class AppPackageGoldenTests
{
    private readonly AppPackageGenerator _generator = new(new TemplateRenderer());

    private static ComponentSpec IlAwardSpec() => new()
    {
        Identity = new ComponentIdentity
        {
            Kind = ComponentKind.Judgment,
            StateCode = "IL",
            FolderName = "ILAward",
            FileStem = "IL_MonetaryAward",
            PackageBaseName = "ILAWD",
        },
        Packaging = new PackagingSpec
        {
            IxmlSourceFileName = "IL_MonetaryAwardComponent.xsl",
            IxmlAssetName = "ILAWD.xsl",
        },
        CodeTables = [new CodeTableSpec { Name = "uInactvRsn" }],
    };

    [Test]
    public void Generate_IlAwardValues_MatchesTheRealFileByteForByte()
    {
        var generated = _generator.Generate(IlAwardSpec()).Single();

        GoldenFiles.AssertSameBytes(
            GoldenFiles.Read("IlAward", "Tyler.Meridian.ILAWD.DispositionConfig.imspkg"), generated);
    }

    [Test]
    public void Generate_NamesTheFileAfterTheConfigPackage()
    {
        var generated = _generator.Generate(IlAwardSpec()).Single();

        Assert.That(Path.GetFileName(generated.RelativePath), Is.EqualTo("Tyler.Meridian.ILAWD.DispositionConfig.imspkg"));
    }

    [Test]
    public void Generate_ListsEveryCreatedCodeTable_AndSkipsReferencedOnes()
    {
        var spec = IlAwardSpec() with
        {
            CodeTables =
            [
                new CodeTableSpec { Name = "uInactvRsn" },
                new CodeTableSpec { Name = "uOther", CacheTableId = 5, IncludeIdInFileName = true },
                new CodeTableSpec { Name = "uCoreTable", Create = false },
            ],
        };

        var content = _generator.Generate(spec).Single().Content;

        Assert.Multiple(() =>
        {
            Assert.That(content, Does.Contain(@"source=""UserCodes\uInactvRsn.xml"""));
            Assert.That(content, Does.Contain(@"source=""UserCodes\uOther-5.xml"""));
            Assert.That(content, Does.Not.Contain("uCoreTable"));
        });
    }

    [Test]
    public void Generate_WithoutPackageBaseName_UsesTheFileStemForNames()
    {
        var spec = IlAwardSpec() with
        {
            Identity = IlAwardSpec().Identity with { PackageBaseName = "" },
            Packaging = new PackagingSpec(),
        };

        var content = _generator.Generate(spec).Single().Content;

        Assert.Multiple(() =>
        {
            Assert.That(content, Does.Contain(@"<package name=""Tyler.Meridian.IL_MonetaryAward.DispositionConfig-APP"""));
            Assert.That(content, Does.Contain(@"OutgoingTransforms\IL_MonetaryAwardComponent.xsl"" name=""IL_MonetaryAward.xsl"""));
        });
    }
}
