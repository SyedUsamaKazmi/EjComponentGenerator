namespace EjComponentGenerator.Core.IO;

public sealed class DiskFileSystem : IFileSystem
{
    public bool FileExists(string path) => File.Exists(path);

    public void CreateDirectory(string path) => Directory.CreateDirectory(path);

    public void WriteAllBytes(string path, byte[] content) => File.WriteAllBytes(path, content);

    public string ReadAllText(string path) => File.ReadAllText(path);
}
