using CodeMade.Graphics;
using NUnit.Framework;
using SkiaSharp;

namespace CodeMade.Graphics.Tests;

[TestFixture]
public class DonutShapeTests
{
    [Test]
    public void DonutShape_DefaultConstructor_ShouldInitializeWithDefaults()
    {
        // Arrange & Act
        var donut = new DonutShape();

        // Assert
        Assert.That(donut.Position.X, Is.EqualTo(0));
        Assert.That(donut.Position.Y, Is.EqualTo(0));
        Assert.That(donut.Radius, Is.EqualTo(0));
        Assert.That(donut.InnerRadius, Is.EqualTo(0));
        Assert.That(donut.Color, Is.EqualTo("black"));
    }

    [Test]
    public void DonutShape_ConstructorWithVertexAndRadii_ShouldSetProperties()
    {
        // Arrange
        var position = new Vertex(10, 20);
        var radius = 15.5;
        var innerRadius = 8.2;

        // Act
        var donut = new DonutShape(position, radius, innerRadius);

        // Assert
        Assert.That(donut.Position, Is.EqualTo(position));
        Assert.That(donut.Radius, Is.EqualTo(radius));
        Assert.That(donut.InnerRadius, Is.EqualTo(innerRadius));
        Assert.That(donut.Color, Is.EqualTo("black"));
    }

    [Test]
    public void DonutShape_ConstructorWithCoordinatesAndRadii_ShouldSetProperties()
    {
        // Arrange
        var x = 10.5;
        var y = 20.3;
        var radius = 15.5;
        var innerRadius = 8.2;

        // Act
        var donut = new DonutShape(x, y, radius, innerRadius);

        // Assert
        Assert.That(donut.Position.X, Is.EqualTo(x));
        Assert.That(donut.Position.Y, Is.EqualTo(y));
        Assert.That(donut.Radius, Is.EqualTo(radius));
        Assert.That(donut.InnerRadius, Is.EqualTo(innerRadius));
        Assert.That(donut.Color, Is.EqualTo("black"));
    }

    [Test]
    public void Bounds_ShouldReturnCorrectBoundingRectangle()
    {
        // Arrange
        var donut = new DonutShape(50, 60, 25, 10);

        // Act
        var bounds = donut.Bounds;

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
        var donut = new DonutShape(10, 10, 0, 0);
        using var surface = SKSurface.Create(new SKImageInfo(100, 100));
        var canvas = surface.Canvas;

        // Act & Assert (should not throw)
        Assert.DoesNotThrow(() => donut.Draw(canvas));
    }

    [Test]
    public void Draw_WithInnerRadiusEqualToRadius_ShouldNotDraw()
    {
        // Arrange
        var donut = new DonutShape(10, 10, 15, 15);
        using var surface = SKSurface.Create(new SKImageInfo(100, 100));
        var canvas = surface.Canvas;

        // Act & Assert (should not throw)
        Assert.DoesNotThrow(() => donut.Draw(canvas));
    }

    [Test]
    public void Draw_WithInnerRadiusLargerThanRadius_ShouldNotDraw()
    {
        // Arrange
        var donut = new DonutShape(10, 10, 10, 15);
        using var surface = SKSurface.Create(new SKImageInfo(100, 100));
        var canvas = surface.Canvas;

        // Act & Assert (should not throw)
        Assert.DoesNotThrow(() => donut.Draw(canvas));
    }

    [Test]
    public void Draw_WithNegativeInnerRadius_ShouldNotDraw()
    {
        // Arrange
        var donut = new DonutShape(10, 10, 15, -5);
        using var surface = SKSurface.Create(new SKImageInfo(100, 100));
        var canvas = surface.Canvas;

        // Act & Assert (should not throw)
        Assert.DoesNotThrow(() => donut.Draw(canvas));
    }

    [Test]
    public void Draw_WithValidRadii_ShouldDrawSuccessfully()
    {
        // Arrange
        var donut = new DonutShape(50, 50, 25, 10);
        donut.Color = "#FF0000";
        using var surface = SKSurface.Create(new SKImageInfo(100, 100));
        var canvas = surface.Canvas;

        // Act & Assert (should not throw)
        Assert.DoesNotThrow(() => donut.Draw(canvas));
    }
}
