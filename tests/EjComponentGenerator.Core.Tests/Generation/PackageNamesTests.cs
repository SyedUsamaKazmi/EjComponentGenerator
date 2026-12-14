using EjComponentGenerator.Core.Generation;
using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Tests.Generation;

[TestFixture]
public class PackageNamesTests
{
    private static ComponentIdentity Identity(string baseName, string fileStem = "IL_MonetaryAward") => new()
    {
        PackagePrefix = "Tyler.Meridian",
        PackageBaseName = baseName,
        FileStem = fileStem,
    };

    [Test]
    public void Base_WithPackageBaseName_UsesIt()
    {
        Assert.That(PackageNames.Base(Identity("ILAWD")), Is.EqualTo("Tyler.Meridian.ILAWD"));
    }

    [TestCase("")]
    [TestCase("   ")]
    public void Base_WithoutPackageBaseName_FallsBackToFileStem(string baseName)
    {
        Assert.That(PackageNames.Base(Identity(baseName)), Is.EqualTo("Tyler.Meridian.IL_MonetaryAward"));
    }

    [Test]
    public void Base_UsesTheConfiguredPrefix()
    {
        var identity = Identity("X") with { PackagePrefix = "Acme.Co" };

        Assert.That(PackageNames.Base(identity), Is.EqualTo("Acme.Co.X"));
    }

    [Test]
    public void Config_AddsTheDispositionConfigSuffix()
    {
        Assert.That(PackageNames.Config(Identity("ILAWD")), Is.EqualTo("Tyler.Meridian.ILAWD.DispositionConfig"));
    }
}
