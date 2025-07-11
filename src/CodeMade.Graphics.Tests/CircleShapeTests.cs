using CodeMade.Graphics;
using NUnit.Framework;
using SkiaSharp;

namespace CodeMade.Graphics.Tests;

[TestFixture]
public class CircleShapeTests
{
    [Test]
    public void CircleShape_DefaultConstructor_ShouldInitializeWithDefaults()
    {
        // Arrange & Act
        var circle = new CircleShape();

        // Assert
        Assert.That(circle.Position.X, Is.EqualTo(0));
        Assert.That(circle.Position.Y, Is.EqualTo(0));
        Assert.That(circle.Radius, Is.EqualTo(0));
        Assert.That(circle.Color, Is.EqualTo("black"));
    }

    [Test]
    public void CircleShape_ConstructorWithVertexAndRadius_ShouldSetProperties()
    {
        // Arrange
        var position = new Vertex(10, 20);
        var radius = 15.5;

        // Act
        var circle = new CircleShape(position, radius);

        // Assert
        Assert.That(circle.Position, Is.EqualTo(position));
        Assert.That(circle.Radius, Is.EqualTo(radius));
        Assert.That(circle.Color, Is.EqualTo("black"));
    }

    [Test]
    public void CircleShape_ConstructorWithCoordinatesAndRadius_ShouldSetProperties()
    {
        // Arrange
        var x = 10.5;
        var y = 20.3;
        var radius = 15.5;

        // Act
        var circle = new CircleShape(x, y, radius);

        // Assert
        Assert.That(circle.Position.X, Is.EqualTo(x));
        Assert.That(circle.Position.Y, Is.EqualTo(y));
        Assert.That(circle.Radius, Is.EqualTo(radius));
        Assert.That(circle.Color, Is.EqualTo("black"));
    }

    [Test]
    public void Bounds_ShouldReturnCorrectBoundingRectangle()
    {
        // Arrange
        var circle = new CircleShape(50, 60, 25);

        // Act
        var bounds = circle.Bounds;

        // Assert
        Assert.That(bounds.Left, Is.EqualTo(25));
        Assert.That(bounds.Top, Is.EqualTo(35));
        Assert.That(bounds.Right, Is.EqualTo(75));
        Assert.That(bounds.Bottom, Is.EqualTo(85));
    }

    [Test]
    public void Draw_WithZeroRadius_ShouldNotDraw()
    {
        // Arrange
        var circle = new CircleShape(10, 10, 0);
        using var surface = SKSurface.Create(new SKImageInfo(100, 100));
        var canvas = surface.Canvas;

        // Act & Assert (should not throw)
        Assert.DoesNotThrow(() => circle.Draw(canvas));
    }

    [Test]
    public void Draw_WithNegativeRadius_ShouldNotDraw()
    {
        // Arrange
        var circle = new CircleShape(10, 10, -5);
        using var surface = SKSurface.Create(new SKImageInfo(100, 100));
        var canvas = surface.Canvas;

        // Act & Assert (should not throw)
        Assert.DoesNotThrow(() => circle.Draw(canvas));
    }

    [Test]
    public void Draw_WithValidRadius_ShouldDrawSuccessfully()
    {
        // Arrange
        var circle = new CircleShape(50, 50, 25);
        circle.Color = "#FF0000";
        using var surface = SKSurface.Create(new SKImageInfo(100, 100));
        var canvas = surface.Canvas;

        // Act & Assert (should not throw)
        Assert.DoesNotThrow(() => circle.Draw(canvas));
    }
}
