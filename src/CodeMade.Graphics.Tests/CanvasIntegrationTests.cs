using SkiaSharp;

namespace CodeMade.Graphics.Tests;

[TestFixture]
public class CanvasIntegrationTests
{
    [Test]
    public void Canvas_CompleteExample_ShouldRenderSuccessfully()
    {
        // Arrange - Create a canvas with some content
        var canvas = new Canvas(100, 100);
        
        // Create a layer with some offset and rotation
        var layer1 = new Layer
        {
            Offset = new Vertex(10, 10),
            Rotate = 45
        };
        
        // Create another layer
        var layer2 = new Layer
        {
            Offset = new Vertex(50, 50),
            Rotate = 0
        };
        
        canvas.Layers.Add(layer1);
        canvas.Layers.Add(layer2);

        // Act - Render to a bitmap
        using var bitmap = canvas.CreateBitmap(400, 400);

        // Assert
        Assert.That(bitmap, Is.Not.Null);
        Assert.That(bitmap.Width, Is.EqualTo(400));
        Assert.That(bitmap.Height, Is.EqualTo(400));
        
        // Verify scale factor calculation
        var scaleFactor = canvas.GetScaleFactor(400);
        Assert.That(scaleFactor, Is.EqualTo(4.0f).Within(0.001f));
    }

    [Test]
    public void Canvas_AspectRatioMaintenance_ShouldWorkCorrectly()
    {
        // Arrange - Create a rectangular canvas (2:1 aspect ratio)
        var canvas = new Canvas(200, 100);

        // Act - Create bitmap with width only (should maintain aspect ratio)
        using var bitmap = canvas.CreateBitmap(600);

        // Assert - Height should be calculated to maintain 2:1 ratio
        Assert.That(bitmap.Width, Is.EqualTo(600));
        Assert.That(bitmap.Height, Is.EqualTo(300)); // 600 * (100/200) = 300
    }

    [Test]
    public void Canvas_ScalingWithDifferentSizes_ShouldWorkCorrectly()
    {
        // Arrange
        var canvas = new Canvas(50, 50);
        var layer = new Layer();
        canvas.Layers.Add(layer);

        // Act & Assert - Test different scaling factors
        using var bitmap1 = canvas.CreateBitmap(100);
        Assert.That(bitmap1.Width, Is.EqualTo(100));
        Assert.That(bitmap1.Height, Is.EqualTo(100));

        using var bitmap2 = canvas.CreateBitmap(25);
        Assert.That(bitmap2.Width, Is.EqualTo(25));
        Assert.That(bitmap2.Height, Is.EqualTo(25));

        using var bitmap3 = canvas.CreateBitmap(200);
        Assert.That(bitmap3.Width, Is.EqualTo(200));
        Assert.That(bitmap3.Height, Is.EqualTo(200));
    }
}
