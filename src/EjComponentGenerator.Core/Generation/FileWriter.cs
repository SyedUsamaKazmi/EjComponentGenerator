using EjComponentGenerator.Core.IO;

namespace EjComponentGenerator.Core.Generation;

/// <summary>What a write run did. Nothing is written when any target already exists and overwriting is off.</summary>
public sealed record WriteResult(IReadOnlyList<string> Written, IReadOnlyList<string> Blocked)
{
    public bool Succeeded => Blocked.Count == 0;
}

/// <summary>
/// Puts generated files on disk under the destination folder. All-or-nothing: if overwriting is off and
/// any target exists, it writes none, so a run never leaves a half-updated component behind.
/// </summary>
public sealed class FileWriter(IFileSystem fileSystem)
{
    public WriteResult Write(string destination, IReadOnlyList<GeneratedFile> files, bool overwriteExisting)
    {
        if (string.IsNullOrWhiteSpace(destination))
        {
            throw new ArgumentException("A destination folder is required.", nameof(destination));
        }

        var targets = files.Select(file => (File: file, Path: System.IO.Path.Combine(destination, file.RelativePath))).ToList();

        var blocked = overwriteExisting
            ? []
            : targets.Where(target => fileSystem.FileExists(target.Path)).Select(target => target.Path).ToList();
        if (blocked.Count > 0)
        {
            return new WriteResult([], blocked);
        }

        foreach (var (file, path) in targets)
        {
            fileSystem.CreateDirectory(System.IO.Path.GetDirectoryName(path)!);
            fileSystem.WriteAllBytes(path, FileBytes.Of(file));
        }

        return new WriteResult(targets.Select(target => target.Path).ToList(), []);
    }
}
