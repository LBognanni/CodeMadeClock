using SkiaSharp;

namespace CodeMade.Graphics.Tests;

[TestFixture]
public class ShapeTests
{
    [Test]
    public void Shape_PathConstructor_ShouldSetPath()
    {
        // Arrange
        var path = "0,0 1,0 1,1 0,1";

        // Act
        var shape = new Shape(path);

        // Assert
        Assert.That(shape.Path, Is.EqualTo(path));
        Assert.That(shape.Color, Is.EqualTo("black"));
    }

    [Test]
    public void Shape_PathAndColorConstructor_ShouldSetBothProperties()
    {
        // Arrange
        var path = "0,0 1,0 1,1 0,1";
        var color = "red";

        // Act
        var shape = new Shape(path, color);

        // Assert
        Assert.That(shape.Path, Is.EqualTo(path));
        Assert.That(shape.Color, Is.EqualTo(color));
    }

    [Test]
    public void Shape_Bounds_WithEmptyPath_ShouldReturnEmptyRect()
    {
        // Arrange
        var shape = new Shape();

        // Act
        var bounds = shape.Bounds;

        // Assert
        Assert.That(bounds, Is.EqualTo(SKRect.Empty));
    }

    [Test]
    public void Shape_Bounds_WithValidPath_ShouldReturnCorrectBounds()
    {
        // Arrange
        var shape = new Shape("0,0 2,0 2,3 0,3");

        // Act
        var bounds = shape.Bounds;

        // Assert
        Assert.That(bounds.Left, Is.EqualTo(0));
        Assert.That(bounds.Top, Is.EqualTo(0));
        Assert.That(bounds.Right, Is.EqualTo(2));
        Assert.That(bounds.Bottom, Is.EqualTo(3));
    }

    [Test]
    public void Shape_Bounds_WithNegativeCoordinates_ShouldReturnCorrectBounds()
    {
        // Arrange
        var shape = new Shape("-1.75,6.5 -1.75,-20.5 1.75,-20.5 1.75,6.5");

        // Act
        var bounds = shape.Bounds;

        // Assert
        Assert.That(bounds.Left, Is.EqualTo(-1.75f).Within(0.001f));
        Assert.That(bounds.Top, Is.EqualTo(-20.5f).Within(0.001f));
        Assert.That(bounds.Right, Is.EqualTo(1.75f).Within(0.001f));
        Assert.That(bounds.Bottom, Is.EqualTo(6.5f).Within(0.001f));
    }

    [Test]
    public void Shape_Draw_WithEmptyPath_ShouldNotThrow()
    {
        // Arrange
        var shape = new Shape();
        using var surface = SKSurface.Create(new SKImageInfo(100, 100));
        var canvas = surface.Canvas;

        // Act & Assert
        Assert.DoesNotThrow(() => shape.Draw(canvas));
    }

    [Test]
    public void Shape_Draw_WithNullPath_ShouldNotThrow()
    {
        // Arrange
        var shape = new Shape { Path = null };
        using var surface = SKSurface.Create(new SKImageInfo(100, 100));
        var canvas = surface.Canvas;

        // Act & Assert
        Assert.DoesNotThrow(() => shape.Draw(canvas));
    }

    [Test]
    public void Shape_Draw_WithWhitespacePath_ShouldNotThrow()
    {
        // Arrange
        var shape = new Shape("   ");
        using var surface = SKSurface.Create(new SKImageInfo(100, 100));
        var canvas = surface.Canvas;

        // Act & Assert
        Assert.DoesNotThrow(() => shape.Draw(canvas));
    }

    [Test]
    public void Shape_Draw_WithLessThanThreePoints_ShouldNotThrow()
    {
        // Arrange
        var shape = new Shape("0,0 1,1");
        using var surface = SKSurface.Create(new SKImageInfo(100, 100));
        var canvas = surface.Canvas;

        // Act & Assert
        Assert.DoesNotThrow(() => shape.Draw(canvas));
    }

    [Test]
    public void Shape_Draw_WithValidPath_ShouldDrawSuccessfully()
    {
        // Arrange
        var shape = new Shape("10,10 50,10 50,50 10,50")
        {
            Color = "red"
        };
        using var surface = SKSurface.Create(new SKImageInfo(100, 100));
        var canvas = surface.Canvas;

        // Act & Assert
        Assert.DoesNotThrow(() => shape.Draw(canvas));
    }

    [Test]
    public void Shape_Draw_WithTriangle_ShouldDrawSuccessfully()
    {
        // Arrange
        var shape = new Shape("50,10 80,60 20,60")
        {
            Color = "blue"
        };
        using var surface = SKSurface.Create(new SKImageInfo(100, 100));
        var canvas = surface.Canvas;

        // Act & Assert
        Assert.DoesNotThrow(() => shape.Draw(canvas));
    }


    [Test]
    public void Shape_ParsePath_WithMalformedPath_ShouldReturnEmptyBounds()
    {
        // Arrange
        var shape = new Shape("invalid,path malformed");

        // Act
        var bounds = shape.Bounds;

        // Assert
        Assert.That(bounds, Is.EqualTo(SKRect.Empty));
    }

    [Test]
    public void Shape_ParsePath_WithMixedSeparators_ShouldParseCorrectly()
    {
        // Arrange
        var shape = new Shape("0,0 1,1\t2,2\n3,3\r\n4,4");

        // Act
        var bounds = shape.Bounds;

        // Assert
        Assert.That(bounds.Left, Is.EqualTo(0));
        Assert.That(bounds.Top, Is.EqualTo(0));
        Assert.That(bounds.Right, Is.EqualTo(4));
        Assert.That(bounds.Bottom, Is.EqualTo(4));
    }

    [Test]
    public void Shape_ParsePath_WithFloatingPointValues_ShouldParseCorrectly()
    {
        // Arrange
        var shape = new Shape("0.5,1.2 2.7,3.8 4.1,0.9");

        // Act
        var bounds = shape.Bounds;

        // Assert
        Assert.That(bounds.Left, Is.EqualTo(0.5f).Within(0.001f));
        Assert.That(bounds.Top, Is.EqualTo(0.9f).Within(0.001f));
        Assert.That(bounds.Right, Is.EqualTo(4.1f).Within(0.001f));
        Assert.That(bounds.Bottom, Is.EqualTo(3.8f).Within(0.001f));
    }

    [Test]
    public void Shape_ParsePath_WithExtraWhitespace_ShouldParseCorrectly()
    {
        // Arrange
        var shape = new Shape("  0,0   1,1   2,2  ");

        // Act
        var bounds = shape.Bounds;

        // Assert
        Assert.That(bounds.Left, Is.EqualTo(0));
        Assert.That(bounds.Top, Is.EqualTo(0));
        Assert.That(bounds.Right, Is.EqualTo(2));
        Assert.That(bounds.Bottom, Is.EqualTo(2));
    }

    [Test]
    public void Shape_ParsePath_WithIncompleteCoordinatePairs_ShouldIgnoreIncompleteData()
    {
        // Arrange
        var shape = new Shape("0,0 1,1 2 3,3");

        // Act
        var bounds = shape.Bounds;

        // Assert - Should only include valid coordinate pairs (0,0), (1,1), and (3,3)
        Assert.That(bounds.Left, Is.EqualTo(0));
        Assert.That(bounds.Top, Is.EqualTo(0));
        Assert.That(bounds.Right, Is.EqualTo(3));
        Assert.That(bounds.Bottom, Is.EqualTo(3));
    }

    [Test]
    public void Shape_SetProperties_ShouldUpdateCorrectly()
    {
        // Arrange
        var shape = new Shape();

        // Act
        shape.Path = "5,5 10,5 10,10 5,10";
        shape.Color = "green";

        // Assert
        Assert.That(shape.Path, Is.EqualTo("5,5 10,5 10,10 5,10"));
        Assert.That(shape.Color, Is.EqualTo("green"));
    }

    [Test]
    public void Shape_ImplementsIShape_ShouldHaveRequiredMethods()
    {
        // Arrange
        var shape = new Shape();

        // Assert
        Assert.That(shape, Is.InstanceOf<IShape>());
    }

    [Test]
    public void Shape_WithComplexPolygon_ShouldCalculateCorrectBounds()
    {
        // Arrange - Pentagon
        var shape = new Shape("0,10 9.5,3.1 5.9,-8.1 -5.9,-8.1 -9.5,3.1");

        // Act
        var bounds = shape.Bounds;

        // Assert
        Assert.That(bounds.Left, Is.EqualTo(-9.5f).Within(0.001f));
        Assert.That(bounds.Top, Is.EqualTo(-8.1f).Within(0.001f));
        Assert.That(bounds.Right, Is.EqualTo(9.5f).Within(0.001f));
        Assert.That(bounds.Bottom, Is.EqualTo(10f).Within(0.001f));
    }

    [Test]
    public void Shape_WithSinglePoint_ShouldReturnPointBounds()
    {
        // Arrange
        var shape = new Shape("5,7");

        // Act
        var bounds = shape.Bounds;

        // Assert
        Assert.That(bounds.Left, Is.EqualTo(5));
        Assert.That(bounds.Top, Is.EqualTo(7));
        Assert.That(bounds.Right, Is.EqualTo(5));
        Assert.That(bounds.Bottom, Is.EqualTo(7));
    }

    [Test]
    public void Shape_WithNegativeNumbers_ShouldParseCorrectly()
    {
        // Arrange
        var shape = new Shape("-1,-2 -3,-4 -5,-6");

        // Act
        var bounds = shape.Bounds;

        // Assert
        Assert.That(bounds.Left, Is.EqualTo(-5));
        Assert.That(bounds.Top, Is.EqualTo(-6));
        Assert.That(bounds.Right, Is.EqualTo(-1));
        Assert.That(bounds.Bottom, Is.EqualTo(-2));
    }
}
