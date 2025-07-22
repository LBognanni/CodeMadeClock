using System.IO.Compression;
using System.Text;

namespace CodeMade.ClockLib.Tests;

[TestFixture]
public class ZipFileReaderTests
{
    private string _tempZipPath;
    private ZipFileReader _zipReader;

    [SetUp]
    public void SetUp()
    {
        _tempZipPath = Path.GetTempFileName();
        File.Delete(_tempZipPath); // Delete the temp file so we can create a zip with the same name
        _tempZipPath = Path.ChangeExtension(_tempZipPath, ".zip");
        
        CreateTestZipFile(_tempZipPath);
        _zipReader = new ZipFileReader(_tempZipPath);
    }

    [TearDown]
    public void TearDown()
    {
        _zipReader?.Dispose();
        if (File.Exists(_tempZipPath))
        {
            File.Delete(_tempZipPath);
        }
    }

    private void CreateTestZipFile(string zipPath)
    {
        using var archive = ZipFile.Open(zipPath, ZipArchiveMode.Create);
        
        // Add a text file
        var textEntry = archive.CreateEntry("test.txt");
        using (var textStream = textEntry.Open())
        using (var writer = new StreamWriter(textStream))
        {
            writer.Write("Hello, World!");
        }
        
        // Add a font file
        var fontEntry = archive.CreateEntry("TestFont.ttf");
        using (var fontStream = fontEntry.Open())
        {
            fontStream.Write(Encoding.UTF8.GetBytes("Fake font data"));
        }
    }

    [Test]
    public void FileExists_WhenFileExistsInZip_ReturnsTrue()
    {
        // Act
        var result = _zipReader.FileExists("test.txt");

        // Assert
        Assert.That(result, Is.True);
    }

    [Test]
    public void FileExists_WhenFileDoesNotExist_ReturnsFalse()
    {
        // Act
        var result = _zipReader.FileExists("nonexistent.txt");

        // Assert
        Assert.That(result, Is.False);
    }

    [Test]
    public void GetString_WhenFileExists_ReturnsContent()
    {
        // Act
        var result = _zipReader.GetString("test.txt");

        // Assert
        Assert.That(result, Is.EqualTo("Hello, World!"));
    }

    [Test]
    public void GetString_WhenFileDoesNotExist_ThrowsFileNotFoundException()
    {
        // Act & Assert
        Assert.Throws<FileNotFoundException>(() => _zipReader.GetString("nonexistent.txt"));
    }

    [Test]
    public void GetFontFile_WhenFileExists_ReturnsTemporaryFilePath()
    {
        // Act
        var result = _zipReader.GetFontFile("TestFont.ttf");

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(File.Exists(result), Is.True);
    }

    [Test]
    public void GetFontFile_WhenFileDoesNotExist_ThrowsFileNotFoundException()
    {
        // Act & Assert
        Assert.Throws<FileNotFoundException>(() => _zipReader.GetFontFile("nonexistent.ttf"));
    }

    [Test]
    public void GetPack_ThrowsNotSupportedException()
    {
        // Act & Assert
        Assert.Throws<NotSupportedException>(() => _zipReader.GetPack("anypack"));
    }

    [Test]
    public void PackExists_AlwaysReturnsFalse()
    {
        // Act
        var result = _zipReader.PackExists("anypack");

        // Assert
        Assert.That(result, Is.False);
    }

    [Test]
    public void Resolve_ThrowsNotSupportedException()
    {
        // Act & Assert
        Assert.Throws<NotSupportedException>(() => _zipReader.Resolve("anyfile"));
    }

    [Test]
    public void GetFileContents_WhenFileExists_ReturnsStream()
    {
        // Act
        using var stream = _zipReader.GetFileContents("test.txt");

        // Assert
        Assert.That(stream, Is.Not.Null);
        using var reader = new StreamReader(stream);
        var content = reader.ReadToEnd();
        Assert.That(content, Is.EqualTo("Hello, World!"));
    }

    [Test]
    public void GetFileContents_WhenFileDoesNotExist_ThrowsFileNotFoundException()
    {
        // Act & Assert
        Assert.Throws<FileNotFoundException>(() => _zipReader.GetFileContents("nonexistent.txt"));
    }

    [Test]
    public void Dispose_CleansUpTemporaryFiles()
    {
        // Arrange
        var fontPath = _zipReader.GetFontFile("TestFont.ttf");
        Assert.That(File.Exists(fontPath), Is.True);

        // Act
        _zipReader.Dispose();

        // Assert
        Assert.That(File.Exists(fontPath), Is.False);
    }
}
