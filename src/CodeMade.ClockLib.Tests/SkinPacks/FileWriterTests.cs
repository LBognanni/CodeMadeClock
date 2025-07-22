using CodeMade.ClockLib.SkinPacks;

namespace CodeMade.ClockLib.Tests.SkinPacks;

[TestFixture]
public class FileWriterTests
{
    private string _tempDirectory;
    private FileWriter _fileWriter;

    [SetUp]
    public void SetUp()
    {
        _tempDirectory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(_tempDirectory);
        _fileWriter = new FileWriter(_tempDirectory);
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(_tempDirectory))
        {
            Directory.Delete(_tempDirectory, true);
        }
    }

    [Test]
    public void Import_WithExistingFile_CopiesFileToDestination()
    {
        // Arrange
        var sourceFile = Path.GetTempFileName();
        File.WriteAllText(sourceFile, "Test content");
        var expectedDestination = Path.Combine(_tempDirectory, Path.GetFileName(sourceFile));

        try
        {
            // Act
            _fileWriter.Import(sourceFile);

            // Assert
            Assert.That(File.Exists(expectedDestination), Is.True);
            Assert.That(File.ReadAllText(expectedDestination), Is.EqualTo("Test content"));
        }
        finally
        {
            File.Delete(sourceFile);
        }
    }

    [Test]
    public void Import_WithExistingDirectory_CopiesFolderToDestination()
    {
        // Arrange
        var sourceDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(sourceDir);
        File.WriteAllText(Path.Combine(sourceDir, "test.txt"), "Test content");
        
        var expectedDestination = Path.Combine(_tempDirectory, Path.GetFileName(sourceDir));

        try
        {
            // Act
            _fileWriter.Import(sourceDir);

            // Assert
            Assert.That(Directory.Exists(expectedDestination), Is.True);
            Assert.That(File.Exists(Path.Combine(expectedDestination, "test.txt")), Is.True);
        }
        finally
        {
            Directory.Delete(sourceDir, true);
        }
    }

    [Test]
    public void Import_WithNonExistentPath_ThrowsFileNotFoundException()
    {
        // Arrange
        const string nonExistentPath = "/non/existent/path";

        // Act & Assert
        var ex = Assert.Throws<FileNotFoundException>(() => _fileWriter.Import(nonExistentPath));
        Assert.That(ex.Message, Contains.Substring("does not exist"));
    }

    [Test]
    public void Write_CreatesFileWithContent()
    {
        // Arrange
        const string fileName = "test.txt";
        const string content = "Hello, World!";
        var expectedPath = Path.Combine(_tempDirectory, fileName);

        // Act
        _fileWriter.Write(fileName, content);

        // Assert
        Assert.That(File.Exists(expectedPath), Is.True);
        Assert.That(File.ReadAllText(expectedPath), Is.EqualTo(content));
    }

    [Test]
    public void CopyFolder_CopiesAllFilesAndSubdirectories()
    {
        // Arrange
        var sourceDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        var destDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        
        Directory.CreateDirectory(sourceDir);
        Directory.CreateDirectory(Path.Combine(sourceDir, "subdir"));
        File.WriteAllText(Path.Combine(sourceDir, "file1.txt"), "Content 1");
        File.WriteAllText(Path.Combine(sourceDir, "subdir", "file2.txt"), "Content 2");

        try
        {
            // Act
            FileWriter.CopyFolder(sourceDir, destDir);

            // Assert
            Assert.That(Directory.Exists(destDir), Is.True);
            Assert.That(File.Exists(Path.Combine(destDir, "file1.txt")), Is.True);
            Assert.That(File.Exists(Path.Combine(destDir, "subdir", "file2.txt")), Is.True);
            Assert.That(File.ReadAllText(Path.Combine(destDir, "file1.txt")), Is.EqualTo("Content 1"));
            Assert.That(File.ReadAllText(Path.Combine(destDir, "subdir", "file2.txt")), Is.EqualTo("Content 2"));
        }
        finally
        {
            if (Directory.Exists(sourceDir)) Directory.Delete(sourceDir, true);
            if (Directory.Exists(destDir)) Directory.Delete(destDir, true);
        }
    }

    [Test]
    public void ReplacePack_RemovesOldAndImportsNew()
    {
        // Arrange
        var oldPackDir = Path.Combine(_tempDirectory, "oldpack");
        Directory.CreateDirectory(oldPackDir);
        File.WriteAllText(Path.Combine(oldPackDir, "old.txt"), "Old content");

        var newPackDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(newPackDir);
        File.WriteAllText(Path.Combine(newPackDir, "new.txt"), "New content");

        try
        {        // Act
        _fileWriter.ReplacePack("oldpack", newPackDir);

        // Assert
        Assert.That(Directory.Exists(oldPackDir), Is.False);
        Assert.That(Directory.Exists(Path.Combine(_tempDirectory, Path.GetFileName(newPackDir))), Is.True);
        }
        finally
        {
            if (Directory.Exists(newPackDir)) Directory.Delete(newPackDir, true);
        }
    }
}
