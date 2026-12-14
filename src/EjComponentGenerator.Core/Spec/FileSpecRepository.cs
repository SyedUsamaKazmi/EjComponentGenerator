using EjComponentGenerator.Core.IO;

namespace EjComponentGenerator.Core.Spec;

public interface ISpecRepository
{
    void Save(ComponentSpec spec, string path);
    ComponentSpec Load(string path);
}

/// <summary>Stores specs as JSON files through <see cref="IFileSystem"/>.</summary>
public sealed class FileSpecRepository(IFileSystem fileSystem) : ISpecRepository
{
    public void Save(ComponentSpec spec, string path)
    {
        var directory = Path.GetDirectoryName(Path.GetFullPath(path))!;
        fileSystem.CreateDirectory(directory);
        fileSystem.WriteAllBytes(path, System.Text.Encoding.UTF8.GetBytes(SpecSerializer.ToJson(spec)));
    }

    public ComponentSpec Load(string path) => SpecSerializer.FromJson(fileSystem.ReadAllText(path));
}
