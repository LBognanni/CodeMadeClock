using System.Threading.Tasks;
using CodeMade.Graphics;
using NUnit.Framework;
using SkiaSharp;

namespace CodeMade.Graphics.Tests;

[TestFixture]
public class CircleShapeEndToEndTests
{
    [Test]
    public async Task CircleShape_EndToEndTest_ShouldGenerateCorrectImage()
    {
        // Arrange
        var canvas = new Canvas(100, 100);
        var layer = new SolidLayer();
        var circle = new CircleShape(50, 50, 40);
        circle.Color = "#FF5733";
        layer.Shapes.Add(circle);
        canvas.Layers.Add(layer);

        // Act
        var bitmap = canvas.Draw(100);

        // Assert
        await bitmap.VerifySnapshot();
    }

    [Test]
    public async Task CircleShape_WithGradient_ShouldRenderCorrectly()
    {
        // Arrange
        var canvas = new Canvas(100, 100);
        var layer = new SolidLayer();
        var circle = new CircleShape(50, 50, 40);
        circle.Color = "45-#FF5733-#33FF57";
        layer.Shapes.Add(circle);
        canvas.Layers.Add(layer);

        // Act
        var bitmap = canvas.Draw(100);

        // Assert
        await bitmap.VerifySnapshot();
    }

    [Test]
    public async Task CircleShape_MultipleCircles_ShouldRenderCorrectly()
    {
        // Arrange
        var canvas = new Canvas(200, 200);
        var layer = new SolidLayer();
        
        // Add multiple circles
        layer.Shapes.Add(new CircleShape(50, 50, 30) { Color = "#FF0000" });
        layer.Shapes.Add(new CircleShape(150, 50, 25) { Color = "#00FF00" });
        layer.Shapes.Add(new CircleShape(100, 130, 35) { Color = "#0000FF" });
        
        canvas.Layers.Add(layer);

        // Act
        var bitmap = canvas.Draw(100);

        // Assert
        await bitmap.VerifySnapshot();
    }
}
