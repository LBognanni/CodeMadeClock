using System.IO;
using Moq;
using NUnit.Framework;
using SkiaSharp;

namespace CodeMade.Graphics.Tests;

[TestFixture]
public class FontCacheIntegrationTests
{
    private FontCache _fontCache = null!;
    private string _testFontPath = null!;

    [SetUp]
    public void SetUp()
    {
        _fontCache = new FontCache(new FileReader(TestContext.CurrentContext.TestDirectory));
        _testFontPath = CreateTestFont();
    }

    [TearDown]
    public void TearDown()
    {
        _fontCache?.Dispose();
        
        if (File.Exists(_testFontPath))
        {
            File.Delete(_testFontPath);
        }
    }

    [Test]
    public void GetTypefaceFromFile_WithValidFontFile_ReturnsTypeface()
    {
        // Act
        var typeface = _fontCache.GetTypefaceFromFile(_testFontPath);

        // Assert
        Assert.That(typeface, Is.Not.Null);
        Assert.That(_fontCache.CachedFontCount, Is.EqualTo(1));
    }

    [Test]
    public void GetTypefaceFromFile_SameFileTwice_ReturnsSameInstance()
    {
        // Act
        var typeface1 = _fontCache.GetTypefaceFromFile(_testFontPath);
        var typeface2 = _fontCache.GetTypefaceFromFile(_testFontPath);

        // Assert
        Assert.That(typeface1, Is.SameAs(typeface2));
        Assert.That(_fontCache.CachedFontCount, Is.EqualTo(1));
    }

    [Test]
    public void FontCache_MixedFontTypes_CachesIndependently()
    {
        // Act
        var systemFont = _fontCache.GetTypeface("Arial");
        var fileFont = _fontCache.GetTypefaceFromFile(_testFontPath);

        // Assert
        Assert.That(systemFont, Is.Not.Null);
        Assert.That(fileFont, Is.Not.Null);
        Assert.That(systemFont, Is.Not.SameAs(fileFont));
        Assert.That(_fontCache.CachedFontCount, Is.EqualTo(2));
    }

    private string CreateTestFont()
    {
        // Create a minimal valid TTF font data
        // This is a very basic TTF header that should be recognized by SkiaSharp
        var testFontPath = Path.Combine(Path.GetTempPath(), $"test_font_{Guid.NewGuid()}.ttf");
        
        // Use the default system font to create a test font file
        using var defaultTypeface = SKTypeface.Default;
        using var fontData = defaultTypeface.OpenStream();
        
        if (fontData != null)
        {
            using var fileStream = File.Create(testFontPath);
            var buffer = new byte[4096];
            int bytesRead;
            while ((bytesRead = fontData.Read(buffer, buffer.Length)) > 0)
            {
                fileStream.Write(buffer, 0, bytesRead);
            }
        }
        else
        {
            // Fallback: create a minimal TTF file structure
            var minimalTtf = new byte[]
            {
                0x00, 0x01, 0x00, 0x00, // TTF signature
                0x00, 0x01, 0x00, 0x00, // Number of tables
                0x00, 0x10, 0x00, 0x00, // Search range
                0x00, 0x00, 0x00, 0x00, // Entry selector and range shift
            };
            
            File.WriteAllBytes(testFontPath, minimalTtf);
        }
        
        return testFontPath;
    }
}
