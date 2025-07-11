using SkiaSharp;
// ReSharper disable ReturnOfTaskProducedByUsingStatement

namespace CodeMade.Graphics.Tests;

/// <summary>
/// End-to-end integration tests for Shape that generate and verify actual images.
/// These tests validate the complete rendering pipeline from Canvas to output image.
/// </summary>
[TestFixture]
public class ShapeEndToEndTests
{

    [Test]
    public Task Shape_GeometricShapes_ShouldRenderCorrectly()
    {
        // Arrange
        const int canvasWidth = 500;
        const int canvasHeight = 400;
        
        var canvas = new Canvas(canvasWidth, canvasHeight);
        
        // Create light background
        var backgroundLayer = new SolidLayer
        {
            BackgroundColor = "#f8f8f8"
        };
        canvas.Layers.Add(backgroundLayer);
        
        var shapesLayer = new Layer();
        
        // Regular triangle
        var triangle = new Shape("50,50 100,50 75,100")
        {
            Color = "red"
        };
        
        // Square using Shape
        var square = new Shape("150,50 200,50 200,100 150,100")
        {
            Color = "blue"
        };
        
        // Regular pentagon
        var pentagon = new Shape("275,50 305,70 295,110 255,110 245,70")
        {
            Color = "green"
        };
        
        // Regular hexagon
        var hexagon = new Shape("375,50 400,65 400,85 375,100 350,85 350,65")
        {
            Color = "purple"
        };
        
        // Octagon
        var octagon = new Shape("75,150 100,140 125,150 135,175 125,200 100,210 75,200 65,175")
        {
            Color = "orange"
        };
        
        // Star
        var star = new Shape("200,140 210,170 240,170 220,190 230,220 200,205 170,220 180,190 160,170 190,170")
        {
            Color = "gold"
        };
        
        // Arrow pointing right
        var arrow = new Shape("300,170 350,150 350,165 400,165 400,185 350,185 350,200")
        {
            Color = "darkblue"
        };
        
        // Diamond
        var diamond = new Shape("75,300 125,250 175,300 125,350")
        {
            Color = "magenta"
        };
        
        // Plus/Cross
        var cross = new Shape("220,270 240,270 240,290 260,290 260,310 240,310 240,330 220,330 220,310 200,310 200,290 220,290")
        {
            Color = "darkgreen"
        };
        
        // L-shape
        var lShape = new Shape("320,270 370,270 370,290 340,290 340,330 320,330")
        {
            Color = "brown"
        };
        
        // Irregular polygon
        var irregularShape = new Shape("420,250 470,260 480,290 460,320 430,330 410,310 405,280 415,250")
        {
            Color = "navy"
        };
        
        shapesLayer.Shapes.Add(triangle);
        shapesLayer.Shapes.Add(square);
        shapesLayer.Shapes.Add(pentagon);
        shapesLayer.Shapes.Add(hexagon);
        shapesLayer.Shapes.Add(octagon);
        shapesLayer.Shapes.Add(star);
        shapesLayer.Shapes.Add(arrow);
        shapesLayer.Shapes.Add(diamond);
        shapesLayer.Shapes.Add(cross);
        shapesLayer.Shapes.Add(lShape);
        shapesLayer.Shapes.Add(irregularShape);
        
        canvas.Layers.Add(shapesLayer);
        
        // Act
        using var bitmap = canvas.Draw(canvasWidth);
        
        // Assert
        Assert.That(bitmap, Is.Not.Null);
        Assert.That(bitmap.Width, Is.EqualTo(canvasWidth));
        Assert.That(bitmap.Height, Is.EqualTo(canvasHeight));
        
        return bitmap.VerifySnapshot();
    }
}
