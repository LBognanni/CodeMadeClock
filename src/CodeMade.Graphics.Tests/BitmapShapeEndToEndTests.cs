using SkiaSharp;
// ReSharper disable ReturnOfTaskProducedByUsingVariable

namespace CodeMade.Graphics.Tests;

/// <summary>
/// End-to-end integration tests for BitmapShape that generate and verify actual images.
/// These tests validate the complete rendering pipeline from Canvas to output image.
/// </summary>
[TestFixture]
public class BitmapShapeEndToEndTests
{
    [Test]
    public Task BitmapShape_EndToEndTest_ShouldRenderGeneratedImage()
    {
        // Arrange - Create a canvas with background and bitmap shape
        var canvas = new Canvas(300, 200);
        
        // Light gray background
        var backgroundLayer = new SolidLayer("#F5F5F5");
        canvas.Layers.Add(backgroundLayer);
        
        // Generate a simple test image using SkiaSharp
        var testBitmap = CreateTestBitmap(100, 80);
        var testImage = SKImage.FromBitmap(testBitmap);
        
        // Create bitmap shape with the generated image
        var bitmapShape = new BitmapShape(null)
        {
            Left = 50,
            Top = 30,
            Width = 100,
            Height = 80,
            FixedImage = testImage,
            Smooth = true
        };
        
        // Create second bitmap shape with different positioning and scaling
        var scaledBitmapShape = new BitmapShape(null)
        {
            Left = 200,
            Top = 60,
            Width = 80,
            Height = 100, // Different aspect ratio to test scaling
            FixedImage = testImage,
            Smooth = true
        };
        
        var bitmapLayer = new Layer();
        bitmapLayer.Shapes.Add(bitmapShape);
        bitmapLayer.Shapes.Add(scaledBitmapShape);
        canvas.Layers.Add(bitmapLayer);

        // Act - Generate the image
        using var bitmap = canvas.Draw(300);

        // Assert - Verify the image was created successfully
        Assert.That(bitmap, Is.Not.Null);
        Assert.That(bitmap.Width, Is.EqualTo(300));
        Assert.That(bitmap.Height, Is.EqualTo(200));

        // Clean up test resources
        testImage.Dispose();
        testBitmap.Dispose();

        return bitmap.VerifySnapshot();
    }

    /// <summary>
    /// Creates a simple test bitmap with colored regions for testing
    /// </summary>
    private static SKBitmap CreateTestBitmap(int width, int height)
    {
        var bitmap = new SKBitmap(width, height);
        using var canvas = new SKCanvas(bitmap);
        
        // Clear with white background
        canvas.Clear(SKColors.White);
        
        // Draw a red rectangle in top-left quadrant
        using var redPaint = new SKPaint { Color = SKColors.Red };
        canvas.DrawRect(0, 0, width / 2, height / 2, redPaint);
        
        // Draw a blue rectangle in bottom-right quadrant
        using var bluePaint = new SKPaint { Color = SKColors.Blue };
        canvas.DrawRect(width / 2, height / 2, width / 2, height / 2, bluePaint);
        
        // Draw a green circle in the center
        using var greenPaint = new SKPaint { Color = SKColors.Green, IsAntialias = true };
        var centerX = width / 2f;
        var centerY = height / 2f;
        var radius = Math.Min(width, height) / 6f;
        canvas.DrawCircle(centerX, centerY, radius, greenPaint);
        
        // Draw a yellow border
        using var yellowPaint = new SKPaint 
        { 
            Color = SKColors.Yellow, 
            Style = SKPaintStyle.Stroke, 
            StrokeWidth = 3,
            IsAntialias = true
        };
        canvas.DrawRect(1, 1, width - 2, height - 2, yellowPaint);
        
        return bitmap;
    }
}
