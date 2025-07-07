using Moq;
using SkiaSharp;

namespace CodeMade.Graphics.Tests;

[TestFixture]
public class CanvasTests
{
    [Test]
    public void Canvas_DefaultConstructor_ShouldInitializeProperties()
    {
        // Arrange & Act
        var canvas = new Canvas();

        // Assert
        Assert.That(canvas.Width, Is.EqualTo(0));
        Assert.That(canvas.Height, Is.EqualTo(0));
        Assert.That(canvas.Layers, Is.Not.Null);
        Assert.That(canvas.Layers, Is.Empty);
    }

    [Test]
    public void Canvas_ParameterizedConstructor_ShouldSetDimensions()
    {
        // Arrange & Act
        var canvas = new Canvas(100, 200);

        // Assert
        Assert.That(canvas.Width, Is.EqualTo(100));
        Assert.That(canvas.Height, Is.EqualTo(200));
        Assert.That(canvas.Layers, Is.Not.Null);
        Assert.That(canvas.Layers, Is.Empty);
    }

    [Test]
    public void Canvas_Bounds_ShouldReturnCorrectRectangle()
    {
        // Arrange
        var canvas = new Canvas(150, 100);

        // Act
        var bounds = canvas.Bounds;

        // Assert
        Assert.That(bounds, Is.EqualTo(new SKRect(0, 0, 150, 100)));
    }

    [Test]
    public void Canvas_GetScaleFactor_ShouldCalculateCorrectly()
    {
        // Arrange
        var canvas = new Canvas(100, 100);

        // Act
        var scaleFactor = canvas.GetScaleFactor(200);

        // Assert
        Assert.That(scaleFactor, Is.EqualTo(2.0f).Within(0.001f));
    }

    [Test]
    public void Canvas_GetScaleFactor_WithZeroWidth_ShouldThrow()
    {
        // Arrange
        var canvas = new Canvas(0, 100);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => canvas.GetScaleFactor(200));
    }

    [Test]
    public void Canvas_Draw_WithZeroWidth_ShouldThrow()
    {
        // Arrange
        var canvas = new Canvas(0, 100);
        using var surface = SKSurface.Create(new SKImageInfo(200, 200));
        var skCanvas = surface.Canvas;

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => canvas.Draw(skCanvas, 200));
    }

    [Test]
    public void Canvas_Draw_WithZeroHeight_ShouldThrow()
    {
        // Arrange
        var canvas = new Canvas(100, 0);
        using var surface = SKSurface.Create(new SKImageInfo(200, 200));
        var skCanvas = surface.Canvas;

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => canvas.Draw(skCanvas, 200));
    }

    [Test]
    public void Canvas_Draw_ShouldCallDrawOnAllLayers()
    {
        // Arrange
        var canvas = new Canvas(100, 100);
        var mockLayer1 = new Mock<Layer>();
        var mockLayer2 = new Mock<Layer>();
        
        canvas.Layers.Add(mockLayer1.Object);
        canvas.Layers.Add(mockLayer2.Object);

        using var surface = SKSurface.Create(new SKImageInfo(200, 200));
        var skCanvas = surface.Canvas;

        // Act
        canvas.Draw(skCanvas, 200);

        // Assert
        mockLayer1.Verify(l => l.Draw(It.IsAny<SKCanvas>()), Times.Once);
        mockLayer2.Verify(l => l.Draw(It.IsAny<SKCanvas>()), Times.Once);
    }

    [Test]
    public void Canvas_Draw_WithMaintainAspectRatio_ShouldCalculateCorrectHeight()
    {
        // Arrange
        var canvas = new Canvas(100, 50); // 2:1 aspect ratio
        using var surface = SKSurface.Create(new SKImageInfo(400, 400));
        var skCanvas = surface.Canvas;

        // Act & Assert (should not throw)
        Assert.DoesNotThrow(() => canvas.Draw(skCanvas, 200));
        
        // The method should internally calculate height as 100 (200 * 50/100)
        // We can't directly test this without additional instrumentation, but we ensure it doesn't throw
    }

    [Test]
    public void Canvas_Draw_WithExplicitHeight_ShouldUseProvidedHeight()
    {
        // Arrange
        var canvas = new Canvas(100, 100);
        using var surface = SKSurface.Create(new SKImageInfo(400, 600));
        var skCanvas = surface.Canvas;

        // Act & Assert (should not throw)
        Assert.DoesNotThrow(() => canvas.Draw(skCanvas, 200, 300));
    }

    [Test]
    public void Canvas_CreateBitmap_ShouldReturnValidBitmap()
    {
        // Arrange
        var canvas = new Canvas(100, 100);

        // Act
        using var bitmap = canvas.CreateBitmap(200);

        // Assert
        Assert.That(bitmap, Is.Not.Null);
        Assert.That(bitmap.Width, Is.EqualTo(200));
        Assert.That(bitmap.Height, Is.EqualTo(200)); // Should maintain aspect ratio
    }

    [Test]
    public void Canvas_CreateBitmap_WithExplicitHeight_ShouldUseProvidedDimensions()
    {
        // Arrange
        var canvas = new Canvas(100, 100);

        // Act
        using var bitmap = canvas.CreateBitmap(200, 150);

        // Assert
        Assert.That(bitmap, Is.Not.Null);
        Assert.That(bitmap.Width, Is.EqualTo(200));
        Assert.That(bitmap.Height, Is.EqualTo(150));
    }

    [Test]
    public void Canvas_CreateBitmap_WithMaintainAspectRatio_ShouldCalculateCorrectHeight()
    {
        // Arrange
        var canvas = new Canvas(200, 100); // 2:1 aspect ratio

        // Act
        using var bitmap = canvas.CreateBitmap(400);

        // Assert
        Assert.That(bitmap, Is.Not.Null);
        Assert.That(bitmap.Width, Is.EqualTo(400));
        Assert.That(bitmap.Height, Is.EqualTo(200)); // 400 * (100/200) = 200
    }

    [Test]
    public void Canvas_WithRealLayers_ShouldRenderCorrectly()
    {
        // Arrange
        var canvas = new Canvas(100, 100);
        var layer = new Layer();
        canvas.Layers.Add(layer);

        // Act & Assert (should not throw)
        using var bitmap = canvas.CreateBitmap(200);
        Assert.That(bitmap, Is.Not.Null);
        Assert.That(bitmap.Width, Is.EqualTo(200));
        Assert.That(bitmap.Height, Is.EqualTo(200));
    }
}
