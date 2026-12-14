using EjComponentGenerator.Core.Generation;

namespace EjComponentGenerator.Core.Tests.Generation;

[TestFixture]
public class VbsTextTests
{
    [TestCase("plain", "plain")]
    [TestCase("say \"hi\"", "say \"\"hi\"\"")]
    [TestCase("one\r\ntwo", "one two")]
    [TestCase("one\ntwo", "one two")]
    public void Literal_Text_IsSafeBetweenQuotes(string input, string expected)
    {
        Assert.That(VbsText.Literal(input), Is.EqualTo(expected));
    }

    [Test]
    public void Comment_TextWithLineBreak_StaysOnOneLine()
    {
        Assert.That(VbsText.Comment("a\r\nb\nc"), Is.EqualTo("a b c"));
    }

    [Test]
    public void Comment_TextWithQuote_IsLeftAlone()
    {
        Assert.That(VbsText.Comment("say \"hi\""), Is.EqualTo("say \"hi\""));
    }
}
