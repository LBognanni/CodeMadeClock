using System.Threading.Tasks;
using CodeMade.Graphics;
using Moq;
using NUnit.Framework;
using SkiaSharp;

namespace CodeMade.Graphics.Tests;

[TestFixture]
public class TextShapeEndToEndTests
{
    private FontCache _fontCache = null!;

    [SetUp]
    public void SetUp()
    {
        _fontCache = new FontCache(Mock.Of<IFileReader>());
    }

    [TearDown]
    public void TearDown()
    {
        _fontCache?.Dispose();
    }

    [Test]
    public async Task TextShape_DifferentFontSizes_ShouldRenderCorrectly()
    {
        // Arrange
        var canvas = new Canvas(300, 200);
        var backgroundLayer = new SolidLayer();
        backgroundLayer.Shapes.Add(new RectangleShape(0, 0, 300, 200) { Color = "#FFFFFF" });
        canvas.Layers.Add(backgroundLayer);
        
        var layer = new SolidLayer();
        
        // Add text with different sizes
        layer.Shapes.Add(new TextShape(_fontCache, "Small Text", 10, 30) { FontSize = 10, Color = "#FF0000" });
        layer.Shapes.Add(new TextShape(_fontCache, "Medium Text", 10, 70) { FontSize = 16, Color = "#00FF00" });
        layer.Shapes.Add(new TextShape(_fontCache, "Large Text", 10, 120) { FontSize = 24, Color = "#0000FF" });
        layer.Shapes.Add(new TextShape(_fontCache, "Extra Large", 10, 180) { FontSize = 32, Color = "#FF00FF" });
        
        canvas.Layers.Add(layer);

        // Act
        var bitmap = canvas.Draw(300);

        // Assert
        await bitmap.VerifySnapshot();
    }

    [Test]
    public async Task TextShape_DifferentFonts_ShouldRenderCorrectly()
    {
        // Arrange
        var canvas = new Canvas(300, 150);
        var backgroundLayer = new SolidLayer();
        backgroundLayer.Shapes.Add(new RectangleShape(0, 0, 300, 150) { Color = "#FFFFFF" });
        canvas.Layers.Add(backgroundLayer);
        
        var layer = new SolidLayer();
        
        // Add text with different fonts
        layer.Shapes.Add(new TextShape(_fontCache, "Arial Font", 10, 30) { FontName = "Arial", FontSize = 16, Color = "#000000" });
        layer.Shapes.Add(new TextShape(_fontCache, "Times New Roman", 10, 60) { FontName = "Times New Roman", FontSize = 16, Color = "#333333" });
        layer.Shapes.Add(new TextShape(_fontCache, "Courier New", 10, 90) { FontName = "Courier New", FontSize = 16, Color = "#666666" });
        layer.Shapes.Add(new TextShape(_fontCache, "Default Font", 10, 120) { FontSize = 16, Color = "#999999" });
        
        canvas.Layers.Add(layer);

        // Act
        var bitmap = canvas.Draw(300);

        // Assert
        await bitmap.VerifySnapshot();
    }

    [Test]
    public async Task TextShape_CenteredVsLeftAligned_ShouldShowDifference()
    {
        // Arrange
        var canvas = new Canvas(300, 150);
        var backgroundLayer = new SolidLayer();
        backgroundLayer.Shapes.Add(new RectangleShape(0, 0, 300, 150) { Color = "#FFFFFF" });
        canvas.Layers.Add(backgroundLayer);
        
        var layer = new SolidLayer();
        
        // Add vertical line to show center position
        layer.Shapes.Add(new RectangleShape(149, 0, 2, 150) { Color = "#DDDDDD" });
        
        // Add centered text
        layer.Shapes.Add(new TextShape(_fontCache, "Centered", 150, 50) { FontSize = 16, Color = "#0066CC", Centered = true });
        
        // Add left-aligned text at same position
        layer.Shapes.Add(new TextShape(_fontCache, "Left Aligned", 150, 100) { FontSize = 16, Color = "#CC6600", Centered = false });
        
        canvas.Layers.Add(layer);

        // Act
        var bitmap = canvas.Draw(300);

        // Assert
        await bitmap.VerifySnapshot();
    }
}
