using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Generation;

/// <summary>
/// One file produced by a generator, held in memory until a writer puts it on disk.
/// Each file carries its own encoding and line ending because the reference components differ
/// per file (for example .imspkg has a BOM but .imspre does not).
/// </summary>
/// <param name="RelativePath">Path under the destination folder, using the component's folder layout.</param>
/// <param name="Content">Full text exactly as it should be written, including any trailing newline.</param>
public sealed record GeneratedFile(
    string RelativePath,
    string Content,
    FileEncoding Encoding,
    LineEnding LineEnding,
    OutputFile Kind);
