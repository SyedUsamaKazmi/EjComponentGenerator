using EjComponentGenerator.Core.Generation;
using EjComponentGenerator.Core.IO;
using EjComponentGenerator.Core.Spec;
using NSubstitute;

namespace EjComponentGenerator.Core.Tests.Generation;

[TestFixture]
public class FileWriterTests
{
    private IFileSystem _fileSystem = null!;
    private FileWriter _writer = null!;

    [SetUp]
    public void SetUp()
    {
        _fileSystem = Substitute.For<IFileSystem>();
        _writer = new FileWriter(_fileSystem);
    }

    private static GeneratedFile File(string path, string content = "a\nb", FileEncoding encoding = FileEncoding.Utf8) =>
        new(path, content, encoding, LineEnding.CrLf, OutputFile.PublishBat);

    private static string Target(string relative) => Path.Combine("dest", relative);

    [Test]
    public void Write_NewFiles_CreatesTheFolderAndWritesTheExactBytes()
    {
        var file = File(Path.Combine("A", "b.txt"), "x\ny");

        var result = _writer.Write("dest", [file], overwriteExisting: false);

        Assert.That(result.Succeeded, Is.True);
        _fileSystem.Received().CreateDirectory(Path.Combine("dest", "A"));
        var expected = FileBytes.Of(file);
        _fileSystem.Received().WriteAllBytes(
            Target(Path.Combine("A", "b.txt")), Arg.Is<byte[]>(actual => actual.SequenceEqual(expected)));
    }

    [Test]
    public void Write_ReportsEveryPathItWrote()
    {
        var result = _writer.Write("dest", [File("one.txt"), File("two.txt")], overwriteExisting: false);

        Assert.That(result.Written, Is.EqualTo(new[] { Target("one.txt"), Target("two.txt") }));
    }

    [Test]
    public void Write_ExistingFileAndOverwriteOff_WritesNothingAtAll()
    {
        _fileSystem.FileExists(Target("two.txt")).Returns(true);

        var result = _writer.Write("dest", [File("one.txt"), File("two.txt")], overwriteExisting: false);

        Assert.Multiple(() =>
        {
            Assert.That(result.Succeeded, Is.False);
            Assert.That(result.Blocked, Is.EqualTo(new[] { Target("two.txt") }));
            Assert.That(result.Written, Is.Empty);
        });
        _fileSystem.DidNotReceive().WriteAllBytes(Arg.Any<string>(), Arg.Any<byte[]>());
    }

    [Test]
    public void Write_ExistingFileAndOverwriteOn_ReplacesIt()
    {
        _fileSystem.FileExists(Arg.Any<string>()).Returns(true);

        var result = _writer.Write("dest", [File("one.txt")], overwriteExisting: true);

        Assert.That(result.Succeeded, Is.True);
        _fileSystem.Received().WriteAllBytes(Target("one.txt"), Arg.Any<byte[]>());
    }

    [TestCase("")]
    [TestCase("   ")]
    public void Write_NoDestination_Throws(string destination)
    {
        Assert.Throws<ArgumentException>(() => _writer.Write(destination, [File("a.txt")], overwriteExisting: false));
    }

    [Test]
    public void Write_AppliesEachFilesOwnEncoding()
    {
        _writer.Write("dest", [File("bom.txt", "x", FileEncoding.Utf8Bom)], overwriteExisting: false);

        _fileSystem.Received().WriteAllBytes(
            Target("bom.txt"), Arg.Is<byte[]>(bytes => bytes.Take(3).SequenceEqual(new byte[] { 0xEF, 0xBB, 0xBF })));
    }
}
