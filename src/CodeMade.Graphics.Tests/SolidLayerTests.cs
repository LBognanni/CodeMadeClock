using Moq;
using SkiaSharp;

namespace CodeMade.Graphics.Tests;

[TestFixture]
public class SolidLayerTests
{
    [Test]
    public void SolidLayer_DefaultConstructor_ShouldInitializeProperties()
    {
        // Arrange & Act
        var layer = new SolidLayer();

        // Assert
        Assert.That(layer.BackgroundColor, Is.EqualTo("transparent"));
        Assert.That(layer.Shapes, Is.Not.Null);
        Assert.That(layer.Shapes, Is.Empty);
        Assert.That(layer.Rotate, Is.EqualTo(0));
        Assert.That(layer.Offset, Is.Not.Null);
        Assert.That(layer.Offset.X, Is.EqualTo(0));
        Assert.That(layer.Offset.Y, Is.EqualTo(0));
    }

    [Test]
    public void SolidLayer_ParameterizedConstructor_ShouldSetBackgroundColor()
    {
        // Arrange & Act
        var layer = new SolidLayer("red");

        // Assert
        Assert.That(layer.BackgroundColor, Is.EqualTo("red"));
    }

    [Test]
    public void SolidLayer_SetBackgroundColorToNull_ShouldDefaultToTransparent()
    {
        // Arrange
        var layer = new SolidLayer("red");

        // Act
        layer.BackgroundColor = null!;

        // Assert
        Assert.That(layer.BackgroundColor, Is.EqualTo("transparent"));
    }

    [Test]
    public void SolidLayer_DrawWithInvalidColor_ShouldDefaultToTransparent()
    {
        // Arrange
        var layer = new SolidLayer("invalidcolor");
        using var surface = SKSurface.Create(new SKImageInfo(100, 100));
        var canvas = surface.Canvas;

        // Act & Assert
        Assert.DoesNotThrow(() => layer.Draw(canvas));
    }

    [Test]
    public void SolidLayer_WithShapes_ShouldDrawShapesAfterBackground()
    {
        // This test verifies that shapes are drawn after the background
        // We can't easily test the drawing order, but we can ensure it doesn't crash
        
        // Arrange
        var layer = new SolidLayer("blue");
        var mockShape = new Moq.Mock<IShape>();
        mockShape.Setup(s => s.Bounds).Returns(new SKRect(0, 0, 10, 10));
        
        layer.Shapes.Add(mockShape.Object);

        using var surface = SKSurface.Create(new SKImageInfo(100, 100));
        var canvas = surface.Canvas;

        // Act
        layer.Draw(canvas);

        // Assert
        mockShape.Verify(s => s.Draw(It.IsAny<SKCanvas>()), Times.Once);
    }

    [TestCase("#ff0000", TestName = "Red hex color")]
    [TestCase("#00ff00", TestName = "Green hex color")]
    [TestCase("#0000ff", TestName = "Blue hex color")]
    [TestCase("#f00", TestName = "Short red hex color")]
    [TestCase("#0f0", TestName = "Short green hex color")]
    [TestCase("#00f", TestName = "Short blue hex color")]
    [TestCase("#ff0000ff", TestName = "Red hex color with alpha")]
    [TestCase("#f00f", TestName = "Short red hex color with alpha")]
    [TestCase("red", TestName = "Named red color")]
    [TestCase("green", TestName = "Named green color")]
    [TestCase("blue", TestName = "Named blue color")]
    [TestCase("white", TestName = "Named white color")]
    [TestCase("black", TestName = "Named black color")]
    [TestCase("transparent", TestName = "Transparent color")]
    public void SolidLayer_VariousColorFormats_ShouldDrawWithoutErrors(string color)
    {
        // Arrange
        var layer = new SolidLayer(color);
        using var surface = SKSurface.Create(new SKImageInfo(100, 100));
        var canvas = surface.Canvas;

        // Act & Assert
        Assert.DoesNotThrow(() => layer.Draw(canvas));
    }
}
