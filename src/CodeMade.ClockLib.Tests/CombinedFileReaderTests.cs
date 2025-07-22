namespace CodeMade.ClockLib.Tests;

[TestFixture]
public class CombinedFileReaderTests
{
    private const string TestPath = "/test/path";
    private CombinedFileReader _combinedFileReader;

    [SetUp]
    public void SetUp()
    {
        _combinedFileReader = new CombinedFileReader(TestPath);
    }

    [Test]
    public void GetPack_WithSkinpackExtension_ReturnsZipFileReader()
    {
        // Arrange
        var tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(tempDir);
        var zipPath = Path.Combine(tempDir, "test.skinpack");
        
        try
        {
            // Create a test zip file
            using (var archive = System.IO.Compression.ZipFile.Open(zipPath, System.IO.Compression.ZipArchiveMode.Create))
            {
                var entry = archive.CreateEntry("test.txt");
                using var stream = entry.Open();
                using var writer = new StreamWriter(stream);
                writer.Write("test content");
            }

            var reader = new CombinedFileReader(tempDir);

            // Act
            var result = reader.GetPack("test.skinpack");

            // Assert
            Assert.That(result, Is.InstanceOf<ZipFileReader>());
            if (result is IDisposable disposable)
            {
                disposable.Dispose();
            }
        }
        finally
        {
            Directory.Delete(tempDir, true);
        }
    }

    [Test]
    public void PackExists_WithSkinpackExtension_ChecksFileExists()
    {
        // Arrange
        var tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(tempDir);
        var zipPath = Path.Combine(tempDir, "test.skinpack");
        
        try
        {
            File.WriteAllText(zipPath, "dummy content");
            var reader = new CombinedFileReader(tempDir);

            // Act
            var result = reader.PackExists("test.skinpack");

            // Assert
            Assert.That(result, Is.True);
        }
        finally
        {
            Directory.Delete(tempDir, true);
        }
    }

    [Test]
    public void PackExists_WithNonExistentSkinpack_ReturnsFalse()
    {
        // Arrange
        var tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(tempDir);
        
        try
        {
            var reader = new CombinedFileReader(tempDir);

            // Act
            var result = reader.PackExists("nonexistent.skinpack");

            // Assert
            Assert.That(result, Is.False);
        }
        finally
        {
            Directory.Delete(tempDir, true);
        }
    }
}
