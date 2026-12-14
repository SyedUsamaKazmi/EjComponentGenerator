using System.Text;
using EjComponentGenerator.Core.Generation;
using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Tests.Generation;

[TestFixture]
public class FileBytesTests
{
    private static GeneratedFile File(string content, FileEncoding encoding, LineEnding lineEnding = LineEnding.CrLf) =>
        new("a.txt", content, encoding, lineEnding, OutputFile.ScreenXml);

    [Test]
    public void Of_Utf8Bom_StartsWithTheThreeByteMark()
    {
        var bytes = FileBytes.Of(File("<a/>", FileEncoding.Utf8Bom));

        Assert.That(bytes.Take(3), Is.EqualTo(new byte[] { 0xEF, 0xBB, 0xBF }));
    }

    [Test]
    public void Of_Utf8WithoutBom_HasNoMark()
    {
        var bytes = FileBytes.Of(File("<a/>", FileEncoding.Utf8));

        Assert.That(bytes, Is.EqualTo(new byte[] { 0x3C, 0x61, 0x2F, 0x3E }));
    }

    [Test]
    public void Of_CrLf_ConvertsBareLineFeeds()
    {
        var bytes = FileBytes.Of(File("a\nb", FileEncoding.Utf8, LineEnding.CrLf));

        Assert.That(bytes, Is.EqualTo(new byte[] { 0x61, 0x0D, 0x0A, 0x62 }));
    }

    [Test]
    public void Of_CrLf_DoesNotDoubleExistingCarriageReturns()
    {
        var bytes = FileBytes.Of(File("a\r\nb", FileEncoding.Utf8, LineEnding.CrLf));

        Assert.That(bytes, Is.EqualTo(new byte[] { 0x61, 0x0D, 0x0A, 0x62 }));
    }

    [Test]
    public void Of_Lf_RemovesCarriageReturns()
    {
        var bytes = FileBytes.Of(File("a\r\nb", FileEncoding.Utf8, LineEnding.Lf));

        Assert.That(bytes, Is.EqualTo(new byte[] { 0x61, 0x0A, 0x62 }));
    }

    [Test]
    public void Of_NoTrailingNewline_AddsNone()
    {
        var bytes = FileBytes.Of(File("</package>", FileEncoding.Utf8));

        Assert.That(bytes[^1], Is.EqualTo((byte)'>'));
    }

    [Test]
    public void Of_Windows1252_WritesOneByteForAccentedLetters()
    {
        var bytes = FileBytes.Of(File("é", FileEncoding.Windows1252));

        Assert.That(bytes, Is.EqualTo(new byte[] { 0xE9 }));
    }

    [Test]
    public void Of_Windows1252_RefusesCharactersItCannotRepresent()
    {
        Assert.Throws<EncoderFallbackException>(() => FileBytes.Of(File("日本", FileEncoding.Windows1252)));
    }
}
