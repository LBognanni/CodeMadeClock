using Moq;
using SkiaSharp;

namespace CodeMade.Graphics.Tests;

[TestFixture]
public class LayerTests
{
    [Test]
    public void Layer_DefaultConstructor_ShouldInitializeProperties()
    {
        // Arrange & Act
        var layer = new Layer();

        // Assert
        Assert.That(layer.Shapes, Is.Not.Null);
        Assert.That(layer.Shapes, Is.Empty);
        Assert.That(layer.Rotate, Is.EqualTo(0));
        Assert.That(layer.Offset, Is.Not.Null);
        Assert.That(layer.Offset.X, Is.EqualTo(0));
        Assert.That(layer.Offset.Y, Is.EqualTo(0));
    }

    [Test]
    public void Layer_EmptyShapes_ShouldReturnEmptyBounds()
    {
        // Arrange
        var layer = new Layer();

        // Act
        var bounds = layer.Bounds;

        // Assert
        Assert.That(bounds, Is.EqualTo(SKRect.Empty));
    }

    [Test]
    public void Layer_WithSingleShape_ShouldReturnShapeBounds()
    {
        // Arrange
        var layer = new Layer();
        var mockShape = new Mock<IShape>();
        var expectedBounds = new SKRect(10, 20, 30, 40);
        mockShape.Setup(s => s.Bounds).Returns(expectedBounds);
        
        layer.Shapes.Add(mockShape.Object);

        // Act
        var bounds = layer.Bounds;

        // Assert
        Assert.That(bounds, Is.EqualTo(expectedBounds));
    }

    [Test]
    public void Layer_WithMultipleShapes_ShouldReturnUnionBounds()
    {
        // Arrange
        var layer = new Layer();
        
        var mockShape1 = new Mock<IShape>();
        var bounds1 = new SKRect(0, 0, 10, 10);
        mockShape1.Setup(s => s.Bounds).Returns(bounds1);
        
        var mockShape2 = new Mock<IShape>();
        var bounds2 = new SKRect(5, 5, 15, 15);
        mockShape2.Setup(s => s.Bounds).Returns(bounds2);
        
        layer.Shapes.Add(mockShape1.Object);
        layer.Shapes.Add(mockShape2.Object);

        // Act
        var bounds = layer.Bounds;

        // Assert
        var expectedBounds = SKRect.Union(bounds1, bounds2);
        Assert.That(bounds, Is.EqualTo(expectedBounds));
    }

    [Test]
    public void Layer_WithOffset_ShouldTransformBounds()
    {
        // Arrange
        var layer = new Layer();
        var mockShape = new Mock<IShape>();
        var originalBounds = new SKRect(0, 0, 10, 10);
        mockShape.Setup(s => s.Bounds).Returns(originalBounds);
        
        layer.Shapes.Add(mockShape.Object);
        layer.Offset = new Vertex(5, 3);

        // Act
        var bounds = layer.Bounds;

        // Assert
        // The bounds should be translated by the offset
        Assert.That(bounds.Left, Is.EqualTo(5).Within(0.1));
        Assert.That(bounds.Top, Is.EqualTo(3).Within(0.1));
        Assert.That(bounds.Right, Is.EqualTo(15).Within(0.1));
        Assert.That(bounds.Bottom, Is.EqualTo(13).Within(0.1));
    }

    [Test]
    public void Layer_Draw_ShouldCallDrawOnAllShapes()
    {
        // Arrange
        var layer = new Layer();
        var mockShape1 = new Mock<IShape>();
        var mockShape2 = new Mock<IShape>();
        
        layer.Shapes.Add(mockShape1.Object);
        layer.Shapes.Add(mockShape2.Object);

        using var surface = SKSurface.Create(new SKImageInfo(100, 100));
        var canvas = surface.Canvas;

        // Act
        layer.Draw(canvas);

        // Assert
        mockShape1.Verify(s => s.Draw(It.IsAny<SKCanvas>()), Times.Once);
        mockShape2.Verify(s => s.Draw(It.IsAny<SKCanvas>()), Times.Once);
    }

    [Test]
    public void Layer_NestedLayers_ShouldWork()
    {
        // Arrange
        var parentLayer = new Layer();
        var childLayer = new Layer();
        var mockShape = new Mock<IShape>();
        var shapeBounds = new SKRect(0, 0, 10, 10);
        mockShape.Setup(s => s.Bounds).Returns(shapeBounds);
        
        childLayer.Shapes.Add(mockShape.Object);
        parentLayer.Shapes.Add(childLayer);

        using var surface = SKSurface.Create(new SKImageInfo(100, 100));
        var canvas = surface.Canvas;

        // Act & Assert (should not throw)
        Assert.DoesNotThrow(() => parentLayer.Draw(canvas));
        
        var bounds = parentLayer.Bounds;
        Assert.That(bounds, Is.Not.EqualTo(SKRect.Empty));
    }

    [Test]
    public void Layer_WithRotation_ShouldApplyRotationTransform()
    {
        // Arrange
        var layer = new Layer();
        var mockShape = new Mock<IShape>();
        var originalBounds = new SKRect(0, 0, 10, 10);
        mockShape.Setup(s => s.Bounds).Returns(originalBounds);
        
        layer.Shapes.Add(mockShape.Object);
        layer.Rotate = 90; // 90 degrees

        using var surface = SKSurface.Create(new SKImageInfo(100, 100));
        var canvas = surface.Canvas;

        // Act & Assert (should not throw)
        Assert.DoesNotThrow(() => layer.Draw(canvas));
        
        // Verify the shape's Draw method was called
        mockShape.Verify(s => s.Draw(It.IsAny<SKCanvas>()), Times.Once);
    }

    [Test]
    public void Layer_SetProperties_ShouldUpdateCorrectly()
    {
        // Arrange
        var layer = new Layer();
        var newOffset = new Vertex(10, 20);
        var newRotation = 45.5;

        // Act
        layer.Offset = newOffset;
        layer.Rotate = newRotation;

        // Assert
        Assert.That(layer.Offset, Is.EqualTo(newOffset));
        Assert.That(layer.Rotate, Is.EqualTo(newRotation));
    }
}
