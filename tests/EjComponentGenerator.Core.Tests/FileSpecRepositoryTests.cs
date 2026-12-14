using System.Text;
using EjComponentGenerator.Core.IO;
using EjComponentGenerator.Core.Spec;
using NSubstitute;

namespace EjComponentGenerator.Core.Tests;

[TestFixture]
public class FileSpecRepositoryTests
{
    private IFileSystem _fileSystem = null!;
    private FileSpecRepository _repository = null!;

    [SetUp]
    public void SetUp()
    {
        _fileSystem = Substitute.For<IFileSystem>();
        _repository = new FileSpecRepository(_fileSystem);
    }

    [Test]
    public void Save_CreatesTheFolderThenWritesJson()
    {
        var spec = new ComponentSpec { Identity = new ComponentIdentity { Code = "NCCONF" } };
        var path = Path.Combine(Path.GetTempPath(), "specs", "nc.json");

        _repository.Save(spec, path);

        Received.InOrder(() =>
        {
            _fileSystem.CreateDirectory(Path.GetDirectoryName(path)!);
            _fileSystem.WriteAllBytes(path, Arg.Is<byte[]>(bytes => Encoding.UTF8.GetString(bytes).Contains("NCCONF")));
        });
    }

    [Test]
    public void Load_ReadsTheFileAndDeserializes()
    {
        var spec = new ComponentSpec { Identity = new ComponentIdentity { Code = "ILAWD" } };
        _fileSystem.ReadAllText("il.json").Returns(SpecSerializer.ToJson(spec));

        var loaded = _repository.Load("il.json");

        Assert.That(loaded.Identity.Code, Is.EqualTo("ILAWD"));
    }

    [Test]
    public void Load_InvalidJson_Throws()
    {
        _fileSystem.ReadAllText("bad.json").Returns("not json");

        Assert.That(() => _repository.Load("bad.json"), Throws.Exception);
    }
}
