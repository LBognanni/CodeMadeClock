using Avalonia.Platform.Storage;

namespace CodeMade.Clock.App.Tests;

[TestFixture]
public class AvaloniaServiceTests
{
  [TestCase(null)]
  [TestCase("")]
  [TestCase("   ")]
  public void ParseFileFilter_WithNullOrEmptyFilter_ReturnsAllFileTypes(string? filter)
  {
    // Arrange & Act
    var result = AvaloniaService.ParseFileFilter(filter);

    // Assert
    Assert.That(result, Is.Not.Null);
    Assert.That(result.Length, Is.EqualTo(1));
    Assert.That(result[0], Is.EqualTo(FilePickerFileTypes.All));
  }

    [Test]
    public void ParseFileFilter_WithInvalidFilter_ReturnsAllFileTypes()
    {
        // Arrange & Act
        var result = AvaloniaService.ParseFileFilter("InvalidFilter");

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Length, Is.EqualTo(1));
        Assert.That(result[0], Is.EqualTo(FilePickerFileTypes.All));
    }

    [Test]
    public void ParseFileFilter_WithValidSingleExtensionFilter_ReturnsCorrectFileType()
    {
        // Arrange
        var filter = "Image files|*.png";

        // Act
        var result = AvaloniaService.ParseFileFilter(filter);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Length, Is.EqualTo(1));
        Assert.That(result[0].Name, Is.EqualTo("Image files"));
        Assert.That(result[0].Patterns, Is.Not.Null);
        Assert.That(result[0].Patterns.Count, Is.EqualTo(1));
        Assert.That(result[0].Patterns[0], Is.EqualTo("*.png"));
    }

    [Test]
    public void ParseFileFilter_WithValidMultipleExtensionFilter_ReturnsCorrectFileType()
    {
        // Arrange
        var filter = "Image files|*.png;*.jpg;*.jpeg";

        // Act
        var result = AvaloniaService.ParseFileFilter(filter);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Length, Is.EqualTo(1));
        Assert.That(result[0].Name, Is.EqualTo("Image files"));
        Assert.That(result[0].Patterns, Is.Not.Null);
        Assert.That(result[0].Patterns.Count, Is.EqualTo(3));
        Assert.That(result[0].Patterns, Does.Contain("*.png"));
        Assert.That(result[0].Patterns, Does.Contain("*.jpg"));
        Assert.That(result[0].Patterns, Does.Contain("*.jpeg"));
    }

    [Test]
    public void ParseFileFilter_WithComplexFilter_ReturnsCorrectFileType()
    {
        // Arrange
        var filter = "Text and Document files|*.txt;*.doc;*.docx;*.pdf|Image files|*.png;*.jpg";

        // Act
        var result = AvaloniaService.ParseFileFilter(filter);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Length, Is.EqualTo(2));
        
        Assert.That(result[0].Name, Is.EqualTo("Text and Document files"));
        Assert.That(result[0].Patterns, Is.EquivalentTo(new[] { "*.txt", "*.doc", "*.docx", "*.pdf" }));
        
        Assert.That(result[1].Name, Is.EqualTo("Image files"));
        Assert.That(result[1].Patterns, Is.EquivalentTo(new[] { "*.png", "*.jpg" }));
    }
}
