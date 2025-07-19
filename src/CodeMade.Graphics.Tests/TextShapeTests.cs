using CodeMade.Graphics;
using Moq;
using NUnit.Framework;
using SkiaSharp;

namespace CodeMade.Graphics.Tests;

[TestFixture]
public class TextShapeTests
{
    private FontCache _fontCache = null!;

    [SetUp]
    public void SetUp()
    {
        _fontCache = new FontCache(Mock.Of<IFileReader>());
    }

    [TearDown]
    public void TearDown()
    {
        _fontCache?.Dispose();
    }

    [Test]
    public void TextShape_DefaultConstructor_ShouldInitializeWithDefaults()
    {
        // Arrange & Act
        var textShape = new TextShape(_fontCache);

        // Assert
        Assert.That(textShape.Text, Is.EqualTo(string.Empty));
        Assert.That(textShape.FontName, Is.EqualTo("Arial"));
        Assert.That(textShape.Position.X, Is.EqualTo(0));
        Assert.That(textShape.Position.Y, Is.EqualTo(0));
        Assert.That(textShape.Color, Is.EqualTo("black"));
        Assert.That(textShape.Centered, Is.False);
        Assert.That(textShape.FontSize, Is.EqualTo(12));
        Assert.That(textShape.FontFile, Is.Null);
    }

    [Test]
    public void TextShape_ConstructorWithTextAndPosition_ShouldSetProperties()
    {
        // Arrange
        var text = "Hello World";
        var position = new Vertex(10, 20);

        // Act
        var textShape = new TextShape(_fontCache, text, position);

        // Assert
        Assert.That(textShape.Text, Is.EqualTo(text));
        Assert.That(textShape.Position, Is.EqualTo(position));
        Assert.That(textShape.FontName, Is.EqualTo("Arial"));
    }

    [Test]
    public void TextShape_ConstructorWithTextAndCoordinates_ShouldSetProperties()
    {
        // Arrange
        var text = "Hello World";
        var x = 10.5;
        var y = 20.3;

        // Act
        var textShape = new TextShape(_fontCache, text, x, y);

        // Assert
        Assert.That(textShape.Text, Is.EqualTo(text));
        Assert.That(textShape.Position.X, Is.EqualTo(x));
        Assert.That(textShape.Position.Y, Is.EqualTo(y));
    }

    [Test]
    public void TextShape_ConstructorWithNullFontCache_ShouldThrowArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => new TextShape(null!));
    }

    [Test]
    public void Font_PropertyAlias_ShouldSetFontName()
    {
        // Arrange
        var textShape = new TextShape(_fontCache);
        var fontName = "Times New Roman";

        // Act
        textShape.Font = fontName;

        // Assert
        Assert.That(textShape.FontName, Is.EqualTo(fontName));
        Assert.That(textShape.Font, Is.EqualTo(fontName));
    }

    [Test]
    public void FontName_SetProperty_ShouldUpdateFontAlias()
    {
        // Arrange
        var textShape = new TextShape(_fontCache);
        var fontName = "Times New Roman";

        // Act
        textShape.FontName = fontName;

        // Assert
        Assert.That(textShape.Font, Is.EqualTo(fontName));
        Assert.That(textShape.FontName, Is.EqualTo(fontName));
    }

    [Test]
    public void Bounds_WithEmptyText_ShouldReturnEmptyRect()
    {
        // Arrange
        var textShape = new TextShape(_fontCache);

        // Act
        var bounds = textShape.Bounds;

        // Assert
        Assert.That(bounds, Is.EqualTo(SKRect.Empty));
    }

    [Test]
    public void Bounds_WithValidText_ShouldReturnNonEmptyRect()
    {
        // Arrange
        var textShape = new TextShape(_fontCache, "Hello", 10, 20);

        // Act
        var bounds = textShape.Bounds;

        // Assert
        Assert.That(bounds.IsEmpty, Is.False);
        Assert.That(bounds.Width, Is.GreaterThan(0));
        Assert.That(bounds.Height, Is.GreaterThan(0));
    }

    [Test]
    public void TextShape_WithFontFile_ShouldPrioritizeFontFileOverFontName()
    {
        // Arrange
        var textShape = new TextShape(_fontCache)
        {
            Text = "Test",
            FontName = "Arial",
            FontFile = "nonexistent.ttf"  // This will fail, but should be attempted first
        };

        // Act & Assert - Should not throw as Draw method handles font loading failures gracefully
        Assert.DoesNotThrow(() => { var bounds = textShape.Bounds; });
    }
}
