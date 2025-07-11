using System.IO;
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
        _fontCache = new FontCache();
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
}
