using NUnit.Framework;
using SkiaSharp;
using CodeMade.Graphics;

namespace CodeMade.Graphics.Tests;

/// <summary>
/// Tests for the GaussianBlurLayer class.
/// </summary>
[TestFixture]
public class GaussianBlurLayerTests
{
    [Test]
    public void Constructor_SetsDefaultValues()
    {
        // Arrange & Act
        var layer = new GaussianBlurLayer();

        // Assert
        Assert.That(layer.BlurRadius, Is.EqualTo(0.0));
        Assert.That(layer.Shapes, Is.Not.Null);
        Assert.That(layer.Shapes.Count, Is.EqualTo(0));
    }

    [Test]
    public void BlurRadius_CanBeSetAndRetrieved()
    {
        // Arrange
        var layer = new GaussianBlurLayer();
        const double expectedRadius = 5.5;

        // Act
        layer.BlurRadius = expectedRadius;

        // Assert
        Assert.That(layer.BlurRadius, Is.EqualTo(expectedRadius));
    }

    [Test]
    public void Bounds_ReturnsEmptyWhenNoShapes()
    {
        // Arrange
        var layer = new GaussianBlurLayer();

        // Act
        var bounds = layer.Bounds;

        // Assert
        Assert.That(bounds, Is.EqualTo(SKRect.Empty));
    }

    [Test]
    public void Bounds_ExpandsForBlurRadius()
    {
        // Arrange
        var layer = new GaussianBlurLayer();
        layer.BlurRadius = 2.0;
        
        var shape = new MockShape();
        layer.Shapes.Add(shape);

        // Act
        var bounds = layer.Bounds;

        // Assert
        // Bounds should be expanded by 3x blur radius (6.0 in each direction)
        var expectedBounds = new SKRect(-6, -6, 16, 16);
        Assert.That(bounds, Is.EqualTo(expectedBounds));
    }

    [Test]
    public void Bounds_DoesNotExpandWhenBlurRadiusIsZero()
    {
        // Arrange
        var layer = new GaussianBlurLayer();
        layer.BlurRadius = 0.0;
        
        var shape = new MockShape();
        layer.Shapes.Add(shape);

        // Act
        var bounds = layer.Bounds;

        // Assert
        var expectedBounds = new SKRect(0, 0, 10, 10);
        Assert.That(bounds, Is.EqualTo(expectedBounds));
    }

    [Test]
    public void Draw_CallsDrawOnAllShapes()
    {
        // Arrange
        var mockShape1 = new MockShape();
        var mockShape2 = new MockShape();
        var layer = new GaussianBlurLayer
        {
            BlurRadius = 1.0
        };
        layer.Shapes.Add(mockShape1);
        layer.Shapes.Add(mockShape2);

        using var surface = SKSurface.Create(new SKImageInfo(100, 100));
        var canvas = surface.Canvas;

        // Act
        layer.Draw(canvas);

        // Assert
        Assert.That(mockShape1.DrawCallCount, Is.EqualTo(1));
        Assert.That(mockShape2.DrawCallCount, Is.EqualTo(1));
    }

    [Test]
    public void Draw_WithZeroBlurRadius_UsesBaseDraw()
    {
        // Arrange
        var mockShape = new MockShape();
        var layer = new GaussianBlurLayer
        {
            BlurRadius = 0.0
        };
        layer.Shapes.Add(mockShape);

        using var surface = SKSurface.Create(new SKImageInfo(100, 100));
        var canvas = surface.Canvas;

        // Act
        layer.Draw(canvas);

        // Assert
        Assert.That(mockShape.DrawCallCount, Is.EqualTo(1));
    }

    private class MockShape : IShape
    {
        public int DrawCallCount { get; private set; }

        public void Draw(SKCanvas canvas)
        {
            DrawCallCount++;
        }

        public SKRect Bounds => new SKRect(0, 0, 10, 10);
    }
}
