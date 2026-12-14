namespace EjComponentGenerator.Core.IO;

/// <summary>The few file operations the tool needs. Exists so writers can be tested without touching disk.</summary>
public interface IFileSystem
{
    bool FileExists(string path);
    void CreateDirectory(string path);
    void WriteAllBytes(string path, byte[] content);
    string ReadAllText(string path);
}
