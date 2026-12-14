using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Generation;

/// <summary>
/// Produces one kind of output file from a spec, in memory. A generator never touches the disk and
/// never decides whether it should run: <see cref="Applies"/> says so, and the caller honours the
/// user's file choices. New output files (and later new package types) are added by adding a class
/// that implements this interface; existing generators are not edited.
/// </summary>
public interface IFileGenerator
{
    OutputFile Kind { get; }

    /// <summary>False when this spec has nothing for this file (for example no collections).</summary>
    bool Applies(ComponentSpec spec);

    IEnumerable<GeneratedFile> Generate(ComponentSpec spec);
}
