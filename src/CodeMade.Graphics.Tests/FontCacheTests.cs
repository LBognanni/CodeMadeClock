using System.IO;
using System.Runtime.InteropServices;
using Moq;
using NUnit.Framework;
using SkiaSharp;

namespace CodeMade.Graphics.Tests;

[TestFixture]
public class FontCacheTests
{
    private FontCache _fontCache = null!;

    [SetUp]
    public void SetUp()
    {
        _fontCache = new FontCache(new FileReader(TestContext.CurrentContext.TestDirectory));
    }

    [TearDown]
    public void TearDown()
    {
        _fontCache?.Dispose();
    }

    [Test]
    public void GetTypeface_WithValidFamilyName_ReturnsTypeface()
    {
        // Act
        var typeface = _fontCache.GetTypeface("Arial");

        // Assert
        Assert.That(typeface, Is.Not.Null);
        Assert.That(_fontCache.CachedFontCount, Is.EqualTo(1));
    }

    [Test]
    public void GetTypeface_SameFamilyNameTwice_ReturnsSameInstance()
    {
        // Act
        var typeface1 = _fontCache.GetTypeface("Arial");
        var typeface2 = _fontCache.GetTypeface("Arial");

        // Assert
        Assert.That(typeface1, Is.SameAs(typeface2));
        Assert.That(_fontCache.CachedFontCount, Is.EqualTo(1));
    }

    [Test]
    public void GetTypeface_WithNullFamilyName_ThrowsArgumentException()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => _fontCache.GetTypeface(null!));
    }

    [Test]
    public void GetTypeface_WithEmptyFamilyName_ThrowsArgumentException()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => _fontCache.GetTypeface(""));
    }

    [Test]
    public void GetTypeface_AfterDispose_ThrowsObjectDisposedException()
    {
        // Arrange
        _fontCache.Dispose();

        // Act & Assert
        Assert.Throws<ObjectDisposedException>(() => _fontCache.GetTypeface("Arial"));
    }

    [Test]
    public void GetTypefaceFromFile_WithNullPath_ThrowsArgumentException()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => _fontCache.GetTypefaceFromFile(null!));
    }

    [Test]
    public void GetTypefaceFromFile_WithEmptyPath_ThrowsArgumentException()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => _fontCache.GetTypefaceFromFile(""));
    }

    [Test]
    public void GetTypefaceFromFile_WithNonExistentFile_ThrowsFileNotFoundException()
    {
        // Act & Assert
        Assert.Throws<FileNotFoundException>(() => _fontCache.GetTypefaceFromFile("nonexistent.ttf"));
    }

    [Test]
    public void GetTypefaceFromFile_AfterDispose_ThrowsObjectDisposedException()
    {
        // Arrange
        _fontCache.Dispose();

        // Act & Assert
        Assert.Throws<ObjectDisposedException>(() => _fontCache.GetTypefaceFromFile("test.ttf"));
    }

    [Test]
    public void ClearCache_RemovesAllCachedFonts()
    {
        // Arrange
        _fontCache.GetTypeface("Arial");
        _fontCache.GetTypeface("Times New Roman");

        // Act
        _fontCache.ClearCache();

        // Assert
        Assert.That(_fontCache.CachedFontCount, Is.EqualTo(0));
    }

    [Test]
    public void ClearCache_AfterDispose_DoesNotThrow()
    {
        // Arrange
        _fontCache.GetTypeface("Arial");
        _fontCache.Dispose();

        // Act & Assert
        Assert.DoesNotThrow(() => _fontCache.ClearCache());
    }

    [Test]
    public void CachedFontCount_ReflectsNumberOfCachedFonts()
    {
        // Assert initial state
        Assert.That(_fontCache.CachedFontCount, Is.EqualTo(0));

        // Act
        _fontCache.GetTypeface("Arial");
        Assert.That(_fontCache.CachedFontCount, Is.EqualTo(1));

        _fontCache.GetTypeface("Times New Roman");
        Assert.That(_fontCache.CachedFontCount, Is.EqualTo(2));

        // Same font should not increase count
        _fontCache.GetTypeface("Arial");
        Assert.That(_fontCache.CachedFontCount, Is.EqualTo(2));
    }

    [Test]
    public void Dispose_CanBeCalledMultipleTimes()
    {
        // Arrange
        _fontCache.GetTypeface("Arial");

        // Act & Assert
        Assert.DoesNotThrow(() => _fontCache.Dispose());
        Assert.DoesNotThrow(() => _fontCache.Dispose());
    }

    [Test]
    public void GetTypeface_WithWindowsFonts_OnLinux_ReturnsMappedFonts()
    {
        // This test verifies that Windows font names are properly mapped to Linux equivalents
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            Assert.Ignore("This test only runs on Linux to verify font mapping");
            return;
        }

        // Test common Windows fonts that should be mapped to Linux equivalents
        var windowsToExpectedLinux = new[]
        {
            ("Arial", new[] { "Liberation Sans", "DejaVu Sans" }),
            ("Times New Roman", new[] { "Liberation Serif", "DejaVu Serif" }),
            ("Courier New", new[] { "Liberation Mono", "DejaVu Sans Mono" })
        };

        foreach (var (windowsFont, expectedLinuxFonts) in windowsToExpectedLinux)
        {
            // Act
            var typeface = _fontCache.GetTypeface(windowsFont);

            // Assert
            Assert.That(typeface, Is.Not.Null, $"Should return a valid typeface for {windowsFont}");
            
            // The font family name should be one of the expected Linux fonts, not the original Windows font
            var actualFontName = typeface.FamilyName;
            var isExpectedLinuxFont = expectedLinuxFonts.Any(expected => 
                actualFontName.Equals(expected, StringComparison.OrdinalIgnoreCase));
            
            Assert.That(isExpectedLinuxFont, Is.True, 
                $"Expected {windowsFont} to map to one of [{string.Join(", ", expectedLinuxFonts)}], but got '{actualFontName}'");
        }
    }

    [Test]
    public void GetTypeface_WithGenericFontFamilies_OnNonLinux_ReturnsAppropriateFont()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            Assert.Ignore("This test only runs on non-Linux platforms to verify generic family mapping");
            return;
        }

        // Test generic font families
        var expectedMappings = new Dictionary<string, string[]>
        {
            ["serif"] = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) 
                ? new[] { "Times New Roman" } 
                : new[] { "Times" },
            ["sans-serif"] = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) 
                ? new[] { "Arial" } 
                : new[] { "Helvetica" },
            ["monospace"] = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) 
                ? new[] { "Courier New" } 
                : new[] { "Courier" }
        };

        foreach (var (genericFont, expectedFonts) in expectedMappings)
        {
            // Act
            var typeface = _fontCache.GetTypeface(genericFont);

            // Assert
            Assert.That(typeface, Is.Not.Null, $"Should return a valid typeface for {genericFont}");
            
            var actualFontName = typeface.FamilyName;
            var isExpectedFont = expectedFonts.Any(expected => 
                actualFontName.Equals(expected, StringComparison.OrdinalIgnoreCase));
            
            Assert.That(isExpectedFont, Is.True, 
                $"Expected {genericFont} to map to one of [{string.Join(", ", expectedFonts)}], but got '{actualFontName}'");
        }
    }
}
