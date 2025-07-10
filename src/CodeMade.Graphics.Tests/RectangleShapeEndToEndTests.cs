using SkiaSharp;
// ReSharper disable ReturnOfTaskProducedByUsingVariable

namespace CodeMade.Graphics.Tests;

/// <summary>
/// End-to-end integration tests for RectangleShape that generate and verify actual images.
/// These tests validate the complete rendering pipeline from Canvas to output image.
/// </summary>
[TestFixture]
public class RectangleShapeEndToEndTests
{
    
    [Test]
    public Task RectangleShape_EndToEndTest_ShouldGenerateExpectedImage()
    {
        // Arrange - Create a canvas with blue background and two rectangles
        var canvas = new Canvas(200, 150);
        
        // Blue background layer
        var backgroundLayer = new SolidLayer("blue");
        canvas.Layers.Add(backgroundLayer);
        
        // Red rectangle in the middle
        var redRectangle = new RectangleShape(75, 50, 50, 50)
        {
            Color = "red",
            Smooth = true
        };
        
        // Green rectangle to the side with rounded corners
        var greenRectangle = new RectangleShape(25, 25, 40, 30)
        {
            Color = "green",
            CornerRadius = 8
        };
        
        // Create a layer for the rectangles
        var rectangleLayer = new Layer();
        rectangleLayer.Shapes.Add(redRectangle);
        rectangleLayer.Shapes.Add(greenRectangle);
        canvas.Layers.Add(rectangleLayer);

        // Act - Generate the image
        using var bitmap = canvas.Draw(400); // 400px wide output

        // Assert - Verify the image was created successfully
        Assert.That(bitmap, Is.Not.Null);
        Assert.That(bitmap.Width, Is.EqualTo(400));
        Assert.That(bitmap.Height, Is.EqualTo(300)); // Aspect ratio maintained

        return bitmap.VerifySnapshot();
    }

    [Test]
    public Task RectangleShape_SnapshotTest_ShouldMatchExpectedOutput()
    {
        // Arrange - Create a deterministic test image
        var canvas = new Canvas(100, 100);
        
        // Light blue background
        var backgroundLayer = new SolidLayer("#87CEEB");
        canvas.Layers.Add(backgroundLayer);
        
        // Red rectangle in center
        var redRectangle = new RectangleShape(35, 35, 30, 30)
        {
            Color = "#FF0000"
        };
        
        // Green rounded rectangle in top-left
        var greenRectangle = new RectangleShape(10, 10, 25, 20)
        {
            Color = "#00FF00",
            CornerRadius = 5
        };
        
        // Yellow rectangle in bottom-right
        var yellowRectangle = new RectangleShape(70, 70, 20, 20)
        {
            Color = "#FFFF00",
            Smooth = true
        };
        
        var shapeLayer = new Layer();
        shapeLayer.Shapes.Add(redRectangle);
        shapeLayer.Shapes.Add(greenRectangle);
        shapeLayer.Shapes.Add(yellowRectangle);
        canvas.Layers.Add(shapeLayer);

        // Act - Generate consistent sized image
        using var bitmap = canvas.Draw(200); // 200x200 output

        // Assert
        Assert.That(bitmap, Is.Not.Null);
        Assert.That(bitmap.Width, Is.EqualTo(200));
        Assert.That(bitmap.Height, Is.EqualTo(200));

        return bitmap.VerifySnapshot();
    }

    [Test]
    public Task RectangleShape_EndToEndTest_ShouldGenerateCorrectImage()
    {
        // Arrange
        const int canvasWidth = 400;
        const int canvasHeight = 300;
        
        var canvas = new Canvas(canvasWidth, canvasHeight);
        
        // Create blue background layer
        var backgroundLayer = new SolidLayer
        {
            BackgroundColor = "blue"
        };
        
        // Create red rectangle in the middle
        var redRectangle = new RectangleShape(150, 100, 100, 100)
        {
            Color = "red",
            Smooth = true
        };
        
        // Create green rectangle to the side with rounded corners
        var greenRectangle = new RectangleShape(50, 50, 80, 120)
        {
            Color = "#00ff00", // Green color
            Smooth = true,
            CornerRadius = 15
        };
        
        // Create a layer with the rectangles
        var shapesLayer = new Layer();
        shapesLayer.Shapes.Add(redRectangle);
        shapesLayer.Shapes.Add(greenRectangle);
        
        // Add layers to canvas
        canvas.Layers.Add(backgroundLayer);
        canvas.Layers.Add(shapesLayer);
        
        // Act
        using var bitmap = canvas.Draw(canvasWidth);
        
        // Verify the image has the expected dimensions
        Assert.That(bitmap.Width, Is.EqualTo(canvasWidth), "Image width should match canvas width");
        Assert.That(bitmap.Height, Is.EqualTo(canvasHeight), "Image height should match canvas height");
        
        // Verify some key pixel colors to ensure shapes are rendered correctly
        // Check blue background (top-left corner)
        var backgroundPixel = bitmap.GetPixel(10, 10);
        Assert.That(backgroundPixel.Blue, Is.GreaterThan(200), "Background should be predominantly blue");
        
        // Check red rectangle (center)
        var redPixel = bitmap.GetPixel(200, 150);
        Assert.That(redPixel.Red, Is.GreaterThan(200), "Red rectangle should be predominantly red");
        
        // Check green rectangle (left side)
        var greenPixel = bitmap.GetPixel(90, 110);
        Assert.That(greenPixel.Green, Is.GreaterThan(200), "Green rectangle should be predominantly green");
        
        return bitmap.VerifySnapshot();
    }

    [Test]
    public Task RectangleShape_EndToEndTest_WithTransparency_ShouldGenerateCorrectImage()
    {
        // Arrange
        const int canvasWidth = 300;
        const int canvasHeight = 200;
        
        var canvas = new Canvas(canvasWidth, canvasHeight);
        
        // Create white background
        var backgroundLayer = new SolidLayer
        {
            BackgroundColor = "white"
        };
        
        // Create semi-transparent overlapping rectangles
        var blueRectangle = new RectangleShape(50, 50, 120, 80)
        {
            Color = "#0000ff80", // Semi-transparent blue
            Smooth = true,
            CornerRadius = 10
        };
        
        var redRectangle = new RectangleShape(100, 80, 120, 80)
        {
            Color = "#ff000080", // Semi-transparent red
            Smooth = true,
            CornerRadius = 10
        };
        
        var shapesLayer = new Layer();
        shapesLayer.Shapes.Add(blueRectangle);
        shapesLayer.Shapes.Add(redRectangle);
        
        canvas.Layers.Add(backgroundLayer);
        canvas.Layers.Add(shapesLayer);
        
        // Act
        using var bitmap = canvas.Draw(canvasWidth);
        
        // Check that overlapping area has blended colors
        var overlapPixel = bitmap.GetPixel(150, 100);
        Assert.That(overlapPixel.Red, Is.GreaterThan(0), "Overlap area should have some red component");
        Assert.That(overlapPixel.Blue, Is.GreaterThan(0), "Overlap area should have some blue component");
        
        return bitmap.VerifySnapshot();
    }
}
