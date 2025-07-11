using NUnit.Framework;
using SkiaSharp;
using CodeMade.Graphics;

namespace CodeMade.Graphics.Tests;

/// <summary>
/// Tests for the RotateRepeatLayer class.
/// </summary>
[TestFixture]
public class RotateRepeatLayerTests
{
    [Test]
    public void Constructor_SetsDefaultValues()
    {
        // Arrange & Act
        var layer = new RotateRepeatLayer();

        // Assert
        Assert.That(layer.RepeatCount, Is.EqualTo(1));
        Assert.That(layer.RepeatRotate, Is.EqualTo(0));
        Assert.That(layer.Start, Is.EqualTo(0));
        Assert.That(layer.Shapes, Is.Not.Null);
        Assert.That(layer.Shapes.Count, Is.EqualTo(0));
    }

    [Test]
    public void RepeatCount_CanBeSetAndRetrieved()
    {
        // Arrange
        var layer = new RotateRepeatLayer();
        const int expectedCount = 12;

        // Act
        layer.RepeatCount = expectedCount;

        // Assert
        Assert.That(layer.RepeatCount, Is.EqualTo(expectedCount));
    }

    [Test]
    public void RepeatRotate_CanBeSetAndRetrieved()
    {
        // Arrange
        var layer = new RotateRepeatLayer();
        const double expectedRotate = 30.0;

        // Act
        layer.RepeatRotate = expectedRotate;

        // Assert
        Assert.That(layer.RepeatRotate, Is.EqualTo(expectedRotate));
    }

    [Test]
    public void Start_CanBeSetAndRetrieved()
    {
        // Arrange
        var layer = new RotateRepeatLayer();
        const double expectedStart = 45.0;

        // Act
        layer.Start = expectedStart;

        // Assert
        Assert.That(layer.Start, Is.EqualTo(expectedStart));
    }

    [Test]
    public void Bounds_ReturnsEmptyWhenNoShapes()
    {
        // Arrange
        var layer = new RotateRepeatLayer();

        // Act
        var bounds = layer.Bounds;

        // Assert
        Assert.That(bounds, Is.EqualTo(SKRect.Empty));
    }

    [Test]
    public void Bounds_ReturnsEmptyWhenRepeatCountIsZero()
    {
        // Arrange
        var layer = new RotateRepeatLayer();
        layer.Shapes.Add(new RectangleShape());
        layer.RepeatCount = 0;

        // Act
        var bounds = layer.Bounds;

        // Assert
        Assert.That(bounds, Is.EqualTo(SKRect.Empty));
    }

    [Test]
    public void Draw_CallsDrawOnAllShapesForEachRepeat()
    {
        // Arrange
        var mockShape1 = new MockShape();
        var mockShape2 = new MockShape();
        var layer = new RotateRepeatLayer
        {
            RepeatCount = 3,
            RepeatRotate = 30
        };
        layer.Shapes.Add(mockShape1);
        layer.Shapes.Add(mockShape2);

        using var surface = SKSurface.Create(new SKImageInfo(100, 100));
        var canvas = surface.Canvas;

        // Act
        layer.Draw(canvas);

        // Assert
        Assert.That(mockShape1.DrawCallCount, Is.EqualTo(3));
        Assert.That(mockShape2.DrawCallCount, Is.EqualTo(3));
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
