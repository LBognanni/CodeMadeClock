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

    [Test]
    public Task RectangleShape_LinearGradients_ShouldRenderCorrectly()
    {
        // Arrange
        const int canvasWidth = 400;
        const int canvasHeight = 300;
        
        var canvas = new Canvas(canvasWidth, canvasHeight);
        
        // Create white background
        var backgroundLayer = new SolidLayer
        {
            BackgroundColor = "white"
        };
        canvas.Layers.Add(backgroundLayer);
        
        var shapesLayer = new Layer();
        
        // Horizontal gradient (0 degrees)
        var horizontalGradient = new RectangleShape(20, 20, 80, 50)
        {
            Color = "0-red-blue", // Horizontal red to blue
            Smooth = true
        };
        
        // Vertical gradient (90 degrees)
        var verticalGradient = new RectangleShape(120, 20, 80, 50)
        {
            Color = "90-green-yellow", // Vertical green to yellow
            Smooth = true
        };
        
        // Diagonal gradient (45 degrees)
        var diagonalGradient = new RectangleShape(220, 20, 80, 50)
        {
            Color = "45-purple-cyan", // 45-degree purple to cyan
            Smooth = true
        };
        
        // Multi-color gradient (135 degrees)
        var multiColorGradient = new RectangleShape(320, 20, 60, 50)
        {
            Color = "135-red-green-blue", // 135-degree multi-color
            Smooth = true
        };
        
        // Gradient with hex colors (180 degrees)
        var hexGradient = new RectangleShape(20, 100, 80, 50)
        {
            Color = "180-#ff0000-#0000ff", // 180-degree red to blue using hex
            Smooth = true
        };
        
        // Rounded rectangle with gradient (270 degrees)
        var roundedGradient = new RectangleShape(120, 100, 80, 50)
        {
            Color = "270-orange-pink", // 270-degree orange to pink
            CornerRadius = 15,
            Smooth = true
        };
        
        // Complex multi-color gradient (30 degrees)
        var complexGradient = new RectangleShape(220, 100, 80, 50)
        {
            Color = "30-#ff0000-#00ff00-#0000ff-#ffff00", // Multi-color hex gradient
            Smooth = true
        };
        
        // Subtle gradient with transparency (315 degrees)
        var transparentGradient = new RectangleShape(320, 100, 60, 50)
        {
            Color = "315-#ffffff-#00000080", // White to semi-transparent black
            Smooth = true
        };
        
        // Large gradient rectangle covering bottom area (60 degrees)
        var largeGradient = new RectangleShape(20, 180, 360, 80)
        {
            Color = "60-magenta-lime-navy", // Large gradient spanning width
            CornerRadius = 10,
            Smooth = true
        };
        
        shapesLayer.Shapes.Add(horizontalGradient);
        shapesLayer.Shapes.Add(verticalGradient);
        shapesLayer.Shapes.Add(diagonalGradient);
        shapesLayer.Shapes.Add(multiColorGradient);
        shapesLayer.Shapes.Add(hexGradient);
        shapesLayer.Shapes.Add(roundedGradient);
        shapesLayer.Shapes.Add(complexGradient);
        shapesLayer.Shapes.Add(transparentGradient);
        shapesLayer.Shapes.Add(largeGradient);
        
        canvas.Layers.Add(shapesLayer);
        
        // Act
        using var bitmap = canvas.Draw(canvasWidth);
        
        // Assert
        Assert.That(bitmap, Is.Not.Null);
        Assert.That(bitmap.Width, Is.EqualTo(canvasWidth));
        Assert.That(bitmap.Height, Is.EqualTo(canvasHeight));
        
        // Verify that gradients are actually rendered (not solid colors)
        // Check horizontal gradient - left should be different from right
        var leftPixel = bitmap.GetPixel(30, 45);
        var rightPixel = bitmap.GetPixel(90, 45);
        Assert.That(leftPixel, Is.Not.EqualTo(rightPixel), "Horizontal gradient should have different colors on left and right");
        
        // Check vertical gradient - top should be different from bottom
        var topPixel = bitmap.GetPixel(160, 30);
        var bottomPixel = bitmap.GetPixel(160, 60);
        Assert.That(topPixel, Is.Not.EqualTo(bottomPixel), "Vertical gradient should have different colors on top and bottom");
        
        return bitmap.VerifySnapshot();
    }

    [Test]
    public Task RectangleShape_RadialGradients_ShouldRenderCorrectly()
    {
        // Arrange
        const int canvasWidth = 400;
        const int canvasHeight = 300;
        
        var canvas = new Canvas(canvasWidth, canvasHeight);
        
        // Create white background
        var backgroundLayer = new SolidLayer
        {
            BackgroundColor = "white"
        };
        canvas.Layers.Add(backgroundLayer);
        
        var shapesLayer = new Layer();
        
        // Center radial gradient with default size
        var centerRadial = new RectangleShape(20, 20, 80, 50)
        {
            Color = "(0.5,0.5)-red-green-blue", // Center radial red to green to blue
            Smooth = true
        };
        
        // Top edge radial gradient 
        var topEdgeRadial = new RectangleShape(120, 20, 80, 50)
        {
            Color = "(0.5,0)-white-black", // Top edge white to black
            Smooth = true
        };
        
        // Large radial gradient with custom size
        var largeRadial = new RectangleShape(220, 20, 80, 50)
        {
            Color = "(0.5,0,2)-#fff-#000", // Large radius white to black
            Smooth = true
        };
        
        // Corner radial gradient
        var cornerRadial = new RectangleShape(320, 20, 60, 50)
        {
            Color = "(0.75,0.25)-purple-cyan", // Corner positioned purple to cyan
            Smooth = true
        };
        
        // Multi-color radial with hex colors
        var hexRadial = new RectangleShape(20, 100, 80, 50)
        {
            Color = "(0.5,0.5)-#ff0000-#00ff00-#0000ff", // Multi-color hex radial
            Smooth = true
        };
        
        // Rounded rectangle with radial gradient
        var roundedRadial = new RectangleShape(120, 100, 80, 50)
        {
            Color = "(0.5,0.5)-orange-pink", // Center radial orange to pink
            CornerRadius = 15,
            Smooth = true
        };
        
        // Off-center radial with transparency
        var transparentRadial = new RectangleShape(220, 100, 80, 50)
        {
            Color = "(0.2,0.8)-#ffffff-#00000080", // Off-center white to semi-transparent black
            Smooth = true
        };
        
        // Small radial gradient with custom size
        var smallRadial = new RectangleShape(320, 100, 60, 50)
        {
            Color = "(0.5,0.5,0.5)-lime-navy", // Small radius lime to navy
            Smooth = true
        };
        
        // Large rectangle with edge-positioned radial
        var edgeRadial = new RectangleShape(20, 180, 180, 80)
        {
            Color = "(0,0.5)-magenta-yellow-cyan", // Left edge positioned radial
            CornerRadius = 10,
            Smooth = true
        };
        
        // Complex radial with multiple colors and positioning
        var complexRadial = new RectangleShape(220, 180, 160, 80)
        {
            Color = "(0.3,0.7,1.5)-red-orange-yellow-green-blue", // Complex multi-color radial
            CornerRadius = 5,
            Smooth = true
        };
        
        shapesLayer.Shapes.Add(centerRadial);
        shapesLayer.Shapes.Add(topEdgeRadial);
        shapesLayer.Shapes.Add(largeRadial);
        shapesLayer.Shapes.Add(cornerRadial);
        shapesLayer.Shapes.Add(hexRadial);
        shapesLayer.Shapes.Add(roundedRadial);
        shapesLayer.Shapes.Add(transparentRadial);
        shapesLayer.Shapes.Add(smallRadial);
        shapesLayer.Shapes.Add(edgeRadial);
        shapesLayer.Shapes.Add(complexRadial);
        
        canvas.Layers.Add(shapesLayer);
        
        // Act
        using var bitmap = canvas.Draw(canvasWidth);
        
        // Assert
        Assert.That(bitmap, Is.Not.Null);
        Assert.That(bitmap.Width, Is.EqualTo(canvasWidth));
        Assert.That(bitmap.Height, Is.EqualTo(canvasHeight));
        
        // Verify that radial gradients are actually rendered (not solid colors)
        // Check center radial - center should be different from edge
        var centerPixel = bitmap.GetPixel(60, 45); // Center of first rectangle
        var edgePixel = bitmap.GetPixel(30, 45); // Edge of first rectangle
        Assert.That(centerPixel, Is.Not.EqualTo(edgePixel), "Center radial should have different colors at center and edge");
        
        // Check top edge radial - top should be different from bottom
        var topPixel = bitmap.GetPixel(160, 25); // Top of second rectangle
        var bottomPixel = bitmap.GetPixel(160, 65); // Bottom of second rectangle
        Assert.That(topPixel, Is.Not.EqualTo(bottomPixel), "Top edge radial should have different colors at top and bottom");
        
        // Check that large radial extends beyond normal bounds
        var largeRadialCenter = bitmap.GetPixel(260, 45); // Center of large radial
        var largeRadialEdge = bitmap.GetPixel(290, 45); // Edge of large radial
        Assert.That(largeRadialCenter, Is.Not.EqualTo(largeRadialEdge), "Large radial should have gradient effect");
        
        return bitmap.VerifySnapshot();
    }
}
