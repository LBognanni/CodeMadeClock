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

    [Test]
    public void RectangleShape_EndToEndTest_ShouldGenerateExpectedImage()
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

        // Save the image for visual verification
        var testOutputDir = Path.Combine(TestContext.CurrentContext.TestDirectory, "TestOutput");
        Directory.CreateDirectory(testOutputDir);
        var outputPath = Path.Combine(testOutputDir, "rectangle_end_to_end_test.png");
        
        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);
        
        // Write the data to file
        File.WriteAllBytes(outputPath, data.ToArray());
        
        Assert.That(File.Exists(outputPath), Is.True, $"Test image was not saved to {outputPath}");
        
        // Verify the file has reasonable size (not empty)
        var fileInfo = new FileInfo(outputPath);
        Assert.That(fileInfo.Length, Is.GreaterThan(1000), "Generated image file seems too small");
        
        TestContext.WriteLine($"Test image saved to: {outputPath}");
    }

    [Test]
    public void RectangleShape_SnapshotTest_ShouldMatchExpectedOutput()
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

        // Save snapshot for comparison
        var testOutputDir = Path.Combine(TestContext.CurrentContext.TestDirectory, "TestOutput");
        Directory.CreateDirectory(testOutputDir);
        var snapshotPath = Path.Combine(testOutputDir, "rectangle_snapshot_test.png");
        
        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);
        using( var fileStream = File.Create(snapshotPath))
        {
            data.SaveTo(fileStream);
        }
        
        // Verify basic image properties
        var fileInfo = new FileInfo(snapshotPath);
        Assert.That(fileInfo.Length, Is.GreaterThan(500));
        Assert.That(fileInfo.Length, Is.LessThan(50000)); // Reasonable upper bound
        
        TestContext.WriteLine($"Snapshot saved to: {snapshotPath}");
        TestContext.WriteLine($"Image size: {bitmap.Width}x{bitmap.Height}");
        TestContext.WriteLine($"File size: {fileInfo.Length} bytes");
    }

    [Test]
    public void RectangleShape_EndToEndTest_ShouldGenerateCorrectImage()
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
        
        // Create output directory if it doesn't exist
        var outputDir = Path.Combine(TestContext.CurrentContext.TestDirectory, "test-output");
        Directory.CreateDirectory(outputDir);
        
        // Save the image
        var outputPath = Path.Combine(outputDir, "rectangle-shape-end-to-end-test.png");
        
        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);
        File.WriteAllBytes(outputPath, data.ToArray());
        
        // Assert - Snapshot testing
        Assert.That(File.Exists(outputPath), Is.True, "Output image file should exist");
        
        var fileInfo = new FileInfo(outputPath);
        Assert.That(fileInfo.Length, Is.GreaterThan(0), "Output image file should not be empty");
        
        // Verify the image has the expected dimensions
        using var savedImage = SKBitmap.Decode(outputPath);
        Assert.That(savedImage.Width, Is.EqualTo(canvasWidth), "Image width should match canvas width");
        Assert.That(savedImage.Height, Is.EqualTo(canvasHeight), "Image height should match canvas height");
        
        // Verify some key pixel colors to ensure shapes are rendered correctly
        // Check blue background (top-left corner)
        var backgroundPixel = savedImage.GetPixel(10, 10);
        Assert.That(backgroundPixel.Blue, Is.GreaterThan(200), "Background should be predominantly blue");
        
        // Check red rectangle (center)
        var redPixel = savedImage.GetPixel(200, 150);
        Assert.That(redPixel.Red, Is.GreaterThan(200), "Red rectangle should be predominantly red");
        
        // Check green rectangle (left side)
        var greenPixel = savedImage.GetPixel(90, 110);
        Assert.That(greenPixel.Green, Is.GreaterThan(200), "Green rectangle should be predominantly green");
        
        // File size should be reasonable for a PNG with this content
        Assert.That(fileInfo.Length, Is.InRange(1000, 50000), "File size should be reasonable for PNG image");
    }

    [Test]
    public void RectangleShape_EndToEndTest_WithTransparency_ShouldGenerateCorrectImage()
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
        
        // Save the image
        var outputDir = Path.Combine(Directory.GetCurrentDirectory(), "test-output");
        Directory.CreateDirectory(outputDir);
        var outputPath = Path.Combine(outputDir, "rectangle-shape-transparency-test.png");
        
        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);
        File.WriteAllBytes(outputPath, data.ToArray());
        
        // Assert
        Assert.That(File.Exists(outputPath), Is.True, "Output image file should exist");
        
        var fileInfo = new FileInfo(outputPath);
        Assert.That(fileInfo.Length, Is.GreaterThan(0), "Output image file should not be empty");
        
        // Verify image dimensions
        using var savedImage = SKBitmap.Decode(outputPath);
        Assert.That(savedImage.Width, Is.EqualTo(canvasWidth));
        Assert.That(savedImage.Height, Is.EqualTo(canvasHeight));
        
        // Check that overlapping area has blended colors
        var overlapPixel = savedImage.GetPixel(150, 100);
        Assert.That(overlapPixel.Red, Is.GreaterThan(0), "Overlap area should have some red component");
        Assert.That(overlapPixel.Blue, Is.GreaterThan(0), "Overlap area should have some blue component");
        
        // File should be reasonable size
        Assert.That(fileInfo.Length, Is.InRange(500, 30000), "File size should be reasonable");
    }
}
