using System.Threading.Tasks;
using CodeMade.Graphics;
using NUnit.Framework;
using SkiaSharp;

namespace CodeMade.Graphics.Tests;

[TestFixture]
public class DonutShapeEndToEndTests
{
    [Test]
    public async Task DonutShape_EndToEndTest_ShouldGenerateCorrectImage()
    {
        // Arrange
        var canvas = new Canvas(100, 100);
        var layer = new SolidLayer();
        var donut = new DonutShape(50, 50, 40, 20);
        donut.Color = "#FF5733";
        layer.Shapes.Add(donut);
        canvas.Layers.Add(layer);

        // Act
        var bitmap = canvas.Draw(100);

        // Assert
        await bitmap.VerifySnapshot();
    }

    [Test]
    public async Task DonutShape_WithGradient_ShouldRenderCorrectly()
    {
        // Arrange
        var canvas = new Canvas(100, 100);
        var layer = new SolidLayer();
        var donut = new DonutShape(50, 50, 40, 15);
        donut.Color = "30-#bbb-#777";
        layer.Shapes.Add(donut);
        canvas.Layers.Add(layer);

        // Act
        var bitmap = canvas.Draw(100);

        // Assert
        await bitmap.VerifySnapshot();
    }

    [Test]
    public async Task DonutShape_MultipleDonutsWithDifferentSizes_ShouldRenderCorrectly()
    {
        // Arrange
        var canvas = new Canvas(200, 200);
        var layer = new SolidLayer();
        
        // Add multiple donuts with different sizes
        layer.Shapes.Add(new DonutShape(50, 50, 30, 15) { Color = "#FF0000" });
        layer.Shapes.Add(new DonutShape(150, 50, 25, 10) { Color = "#00FF00" });
        layer.Shapes.Add(new DonutShape(100, 130, 35, 20) { Color = "#0000FF" });
        
        canvas.Layers.Add(layer);

        // Act
        var bitmap = canvas.Draw(100);

        // Assert
        await bitmap.VerifySnapshot();
    }

    [Test]
    public async Task DonutShape_ThinDonut_ShouldRenderCorrectly()
    {
        // Arrange
        var canvas = new Canvas(100, 100);
        var layer = new SolidLayer();
        var donut = new DonutShape(50, 50, 40, 35);
        donut.Color = "#8A2BE2";
        layer.Shapes.Add(donut);
        canvas.Layers.Add(layer);

        // Act
        var bitmap = canvas.Draw(100);

        // Assert
        await bitmap.VerifySnapshot();
    }
}
