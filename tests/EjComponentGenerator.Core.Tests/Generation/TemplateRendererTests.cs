using EjComponentGenerator.Core.Generation;

namespace EjComponentGenerator.Core.Tests.Generation;

[TestFixture]
public class TemplateRendererTests
{
    private readonly TemplateRenderer _renderer = new();

    private sealed record PublishModel(string EjNumber, string ConsoleLabel, string ConsoleGroup);

    [Test]
    public void Render_PublishBat_FillsTheThreeValues()
    {
        var output = _renderer.Render("publish.bat.sbn", new PublishModel("EJ_7060", "EJ IL Criminal", "Case Manager/IL"));

        Assert.Multiple(() =>
        {
            Assert.That(output, Does.Contain("set ProjectNumber=EJ_7060"));
            Assert.That(output, Does.Contain("set ConsoleLabel=\"EJ IL Criminal (%ProjectNumber%)\""));
            Assert.That(output, Does.Contain("set ConsoleGroup=\"Case Manager/IL\""));
        });
    }

    [Test]
    public void Render_PublishBat_KeepsBatchVariablesUntouched()
    {
        var output = _renderer.Render("publish.bat.sbn", new PublishModel("EJ_1", "L", "G"));

        Assert.That(output, Does.Contain("BuildIS /Feature %FeatureName% /Version %Version%"));
    }

    [Test]
    public void Render_UnknownTemplate_Throws()
    {
        Assert.Throws<FileNotFoundException>(() => _renderer.Render("nope.sbn", new object()));
    }

    [Test]
    public void Render_ModelMissingAValue_Throws()
    {
        Assert.That(() => _renderer.Render("publish.bat.sbn", new { EjNumber = "EJ_1" }), Throws.Exception);
    }
}
