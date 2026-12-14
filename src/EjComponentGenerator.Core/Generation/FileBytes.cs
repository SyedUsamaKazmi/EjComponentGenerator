using System.Text;
using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Generation;

/// <summary>Turns a <see cref="GeneratedFile"/> into the exact bytes to write.</summary>
public static class FileBytes
{
    private const string Lf = "\n";
    private const string CrLf = "\r\n";

    static FileBytes()
    {
        // Windows-1252 is not built in on .NET Core; IL's VBS files use it.
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
    }

    public static byte[] Of(GeneratedFile file)
    {
        var text = NormalizeLineEndings(file.Content, file.LineEnding);
        var encoding = EncodingFor(file.Encoding);
        var preamble = file.Encoding == FileEncoding.Utf8Bom ? encoding.GetPreamble() : [];

        return [.. preamble, .. encoding.GetBytes(text)];
    }

    private static string NormalizeLineEndings(string text, LineEnding lineEnding)
    {
        var unified = text.Replace(CrLf, Lf);
        return lineEnding == LineEnding.CrLf ? unified.Replace(Lf, CrLf) : unified;
    }

    private static Encoding EncodingFor(FileEncoding encoding) => encoding switch
    {
        FileEncoding.Utf8Bom => new UTF8Encoding(encoderShouldEmitUTF8Identifier: true),
        FileEncoding.Utf8 => new UTF8Encoding(encoderShouldEmitUTF8Identifier: false),
        FileEncoding.Windows1252 => Encoding.GetEncoding(1252, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback),
        _ => throw new ArgumentOutOfRangeException(nameof(encoding), encoding, "Unknown file encoding."),
    };
}
