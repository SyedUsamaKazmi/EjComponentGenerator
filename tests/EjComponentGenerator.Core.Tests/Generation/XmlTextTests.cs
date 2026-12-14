using EjComponentGenerator.Core.Generation;

namespace EjComponentGenerator.Core.Tests.Generation;

[TestFixture]
public class XmlTextTests
{
    [TestCase("plain", "plain")]
    [TestCase("<Name1>, <Name2>", "&lt;Name1&gt;, &lt;Name2&gt;")]
    [TestCase("Tom & Jerry", "Tom &amp; Jerry")]
    [TestCase("", "")]
    public void Text_EscapesMarkupCharacters(string input, string expected)
    {
        Assert.That(XmlText.Text(input), Is.EqualTo(expected));
    }

    [Test]
    public void Text_LeavesQuotesAlone()
    {
        Assert.That(XmlText.Text("say \"hi\""), Is.EqualTo("say \"hi\""));
    }

    [Test]
    public void Text_EscapesAmpersandFirst_SoEntitiesAreNotDoubleEscaped()
    {
        Assert.That(XmlText.Text("<"), Is.EqualTo("&lt;"));
    }

    [Test]
    public void Attribute_AlsoEscapesDoubleQuotes()
    {
        Assert.That(XmlText.Attribute("say \"hi\" & <go>"), Is.EqualTo("say &quot;hi&quot; &amp; &lt;go&gt;"));
    }
}
