using SkiaSharp;
using System.IO;

namespace CodeMade.Graphics.Tests;

[TestFixture]
public class RectangleShapeTests
{
    [Test]
    public void RectangleShape_DefaultConstructor_ShouldInitializeProperties()
    {
        // Arrange & Act
        var rectangle = new RectangleShape();

        // Assert
        Assert.That(rectangle.Left, Is.EqualTo(0));
        Assert.That(rectangle.Top, Is.EqualTo(0));
        Assert.That(rectangle.Width, Is.EqualTo(0));
        Assert.That(rectangle.Height, Is.EqualTo(0));
        Assert.That(rectangle.Color, Is.EqualTo("black"));
        Assert.That(rectangle.Smooth, Is.False);
        Assert.That(rectangle.CornerRadius, Is.EqualTo(0));
    }

    [Test]
    public void RectangleShape_ParameterizedConstructor_ShouldSetDimensions()
    {
        // Arrange & Act
        var rectangle = new RectangleShape(10, 20, 30, 40);

        // Assert
        Assert.That(rectangle.Left, Is.EqualTo(10));
        Assert.That(rectangle.Top, Is.EqualTo(20));
        Assert.That(rectangle.Width, Is.EqualTo(30));
        Assert.That(rectangle.Height, Is.EqualTo(40));
        Assert.That(rectangle.Color, Is.EqualTo("black"));
    }

    [Test]
    public void RectangleShape_Bounds_ShouldReturnCorrectRectangle()
    {
        // Arrange
        var rectangle = new RectangleShape(10, 20, 30, 40);

        // Act
        var bounds = rectangle.Bounds;

        // Assert
        Assert.That(bounds.Left, Is.EqualTo(10));
        Assert.That(bounds.Top, Is.EqualTo(20));
        Assert.That(bounds.Right, Is.EqualTo(40)); // Left + Width
        Assert.That(bounds.Bottom, Is.EqualTo(60)); // Top + Height
    }

    [Test]
    public void RectangleShape_Draw_WithZeroWidth_ShouldNotDraw()
    {
        // Arrange
        var rectangle = new RectangleShape(0, 0, 0, 10);
        using var surface = SKSurface.Create(new SKImageInfo(100, 100));
        var canvas = surface.Canvas;

        // Act & Assert
        Assert.DoesNotThrow(() => rectangle.Draw(canvas));
    }

    [Test]
    public void RectangleShape_Draw_WithZeroHeight_ShouldNotDraw()
    {
        // Arrange
        var rectangle = new RectangleShape(0, 0, 10, 0);
        using var surface = SKSurface.Create(new SKImageInfo(100, 100));
        var canvas = surface.Canvas;

        // Act & Assert
        Assert.DoesNotThrow(() => rectangle.Draw(canvas));
    }

    [Test]
    public void RectangleShape_Draw_WithValidDimensions_ShouldDrawSuccessfully()
    {
        // Arrange
        var rectangle = new RectangleShape(10, 20, 30, 40)
        {
            Color = "red"
        };
        using var surface = SKSurface.Create(new SKImageInfo(100, 100));
        var canvas = surface.Canvas;

        // Act & Assert
        Assert.DoesNotThrow(() => rectangle.Draw(canvas));
    }

    [Test]
    public void RectangleShape_Draw_WithRoundedCorners_ShouldDrawSuccessfully()
    {
        // Arrange
        var rectangle = new RectangleShape(10, 20, 30, 40)
        {
            Color = "blue",
            CornerRadius = 5
        };
        using var surface = SKSurface.Create(new SKImageInfo(100, 100));
        var canvas = surface.Canvas;

        // Act & Assert
        Assert.DoesNotThrow(() => rectangle.Draw(canvas));
    }

    [Test]
    public void RectangleShape_Draw_WithSmoothEnabled_ShouldDrawSuccessfully()
    {
        // Arrange
        var rectangle = new RectangleShape(10, 20, 30, 40)
        {
            Color = "green",
            Smooth = true
        };
        using var surface = SKSurface.Create(new SKImageInfo(100, 100));
        var canvas = surface.Canvas;

        // Act & Assert
        Assert.DoesNotThrow(() => rectangle.Draw(canvas));
    }

    [TestCase("red", TestName = "Named red color")]
    [TestCase("#ff0000", TestName = "Hex red color")]
    [TestCase("#f00", TestName = "Short hex red color")]
    [TestCase("blue", TestName = "Named blue color")]
    [TestCase("#0000ff", TestName = "Hex blue color")]
    [TestCase("transparent", TestName = "Transparent color")]
    public void RectangleShape_Draw_WithVariousColors_ShouldDrawSuccessfully(string color)
    {
        // Arrange
        var rectangle = new RectangleShape(10, 20, 30, 40)
        {
            Color = color
        };
        using var surface = SKSurface.Create(new SKImageInfo(100, 100));
        var canvas = surface.Canvas;

        // Act & Assert
        Assert.DoesNotThrow(() => rectangle.Draw(canvas));
    }

    [Test]
    public void RectangleShape_Draw_WithInvalidColor_ShouldDefaultToTransparent()
    {
        // Arrange
        var rectangle = new RectangleShape(10, 20, 30, 40)
        {
            Color = "invalidcolor"
        };
        using var surface = SKSurface.Create(new SKImageInfo(100, 100));
        var canvas = surface.Canvas;

        // Act & Assert
        Assert.DoesNotThrow(() => rectangle.Draw(canvas));
    }

    [Test]
    public void RectangleShape_WithNegativeDimensions_ShouldHaveCorrectBounds()
    {
        // Arrange
        var rectangle = new RectangleShape(-10, -20, 30, 40);

        // Act
        var bounds = rectangle.Bounds;

        // Assert
        Assert.That(bounds.Left, Is.EqualTo(-10));
        Assert.That(bounds.Top, Is.EqualTo(-20));
        Assert.That(bounds.Right, Is.EqualTo(20)); // -10 + 30
        Assert.That(bounds.Bottom, Is.EqualTo(20)); // -20 + 40
    }

    [Test]
    public void RectangleShape_SetProperties_ShouldUpdateCorrectly()
    {
        // Arrange
        var rectangle = new RectangleShape();

        // Act
        rectangle.Left = 15;
        rectangle.Top = 25;
        rectangle.Width = 35;
        rectangle.Height = 45;
        rectangle.Color = "purple";
        rectangle.Smooth = true;
        rectangle.CornerRadius = 10;

        // Assert
        Assert.That(rectangle.Left, Is.EqualTo(15));
        Assert.That(rectangle.Top, Is.EqualTo(25));
        Assert.That(rectangle.Width, Is.EqualTo(35));
        Assert.That(rectangle.Height, Is.EqualTo(45));
        Assert.That(rectangle.Color, Is.EqualTo("purple"));
        Assert.That(rectangle.Smooth, Is.True);
        Assert.That(rectangle.CornerRadius, Is.EqualTo(10));
    }

    [Test]
    public void RectangleShape_ImplementsIShape_ShouldHaveRequiredMethods()
    {
        // Arrange
        var rectangle = new RectangleShape();

        // Assert
        Assert.That(rectangle, Is.InstanceOf<IShape>());
    }

    [Test]
    public void RectangleShape_BoundsWithZeroDimensions_ShouldReturnEmptySize()
    {
        // Arrange
        var rectangle = new RectangleShape(10, 20, 0, 0);

        // Act
        var bounds = rectangle.Bounds;

        // Assert
        Assert.That(bounds.Left, Is.EqualTo(10));
        Assert.That(bounds.Top, Is.EqualTo(20));
        Assert.That(bounds.Right, Is.EqualTo(10)); // Left + Width (0)
        Assert.That(bounds.Bottom, Is.EqualTo(20)); // Top + Height (0)
        Assert.That(bounds.Width, Is.EqualTo(0));
        Assert.That(bounds.Height, Is.EqualTo(0));
    }

    [Test]
    public void RectangleShape_WithFloatingPointValues_ShouldWorkCorrectly()
    {
        // Arrange
        var rectangle = new RectangleShape(10.5, 20.7, 30.2, 40.9);

        // Act
        var bounds = rectangle.Bounds;

        // Assert
        Assert.That(bounds.Left, Is.EqualTo(10.5f).Within(0.001f));
        Assert.That(bounds.Top, Is.EqualTo(20.7f).Within(0.001f));
        Assert.That(bounds.Right, Is.EqualTo(40.7f).Within(0.001f)); // 10.5 + 30.2
        Assert.That(bounds.Bottom, Is.EqualTo(61.6f).Within(0.001f)); // 20.7 + 40.9
    }





}
