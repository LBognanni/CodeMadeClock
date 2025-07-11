using System.Threading.Tasks;
using NUnit.Framework;
using SkiaSharp;
using CodeMade.Graphics;

namespace CodeMade.Graphics.Tests;

/// <summary>
/// End-to-end tests for the GaussianBlurLayer class.
/// </summary>
[TestFixture]
public class GaussianBlurLayerEndToEndTests
{
    [Test]
    public async Task Draw_WithSingleShape_AppliesBlur()
    {
        // Arrange
        var canvas = new Canvas(100, 100);

        // Create a base layer for the canvas
        canvas.Layers.Add(new SolidLayer("white"));

        // Create a rectangle to blur
        var rect = new RectangleShape();
        rect.Color = "blue";
        rect.Left = 30;
        rect.Top = 30;
        rect.Width = 40;
        rect.Height = 40;

        // Create the blur layer
        var blurLayer = new GaussianBlurLayer();
        blurLayer.BlurRadius = 3.0;
        blurLayer.Shapes.Add(rect);

        canvas.Layers.Add(blurLayer);

        // Act
        var bitmap = canvas.Draw(100);

        // Assert
        Assert.That(bitmap, Is.Not.Null);
        await bitmap.VerifySnapshot();
    }

    [Test]
    public async Task Draw_WithMultipleShapes_BlursAllShapes()
    {
        // Arrange
        var canvas = new Canvas(100, 100);

        // Create a base layer for the canvas
        canvas.Layers.Add(new SolidLayer("white"));

        // Create multiple shapes to blur
        var rect = new RectangleShape();
        rect.Color = "red";
        rect.Left = 20;
        rect.Top = 20;
        rect.Width = 25;
        rect.Height = 25;

        var circle = new CircleShape();
        circle.Color = "green";
        circle.Position = new Vertex(70, 70);
        circle.Radius = 15;

        // Create the blur layer
        var blurLayer = new GaussianBlurLayer();
        blurLayer.BlurRadius = 2.5;
        blurLayer.Shapes.Add(rect);
        blurLayer.Shapes.Add(circle);

        canvas.Layers.Add(blurLayer);

        // Act
        var bitmap = canvas.Draw(100);

        // Assert
        Assert.That(bitmap, Is.Not.Null);
        await bitmap.VerifySnapshot();
    }

    [Test]
    public async Task Draw_WithRotation_BlursRotatedContent()
    {
        // Arrange
        var canvas = new Canvas(100, 100);

        // Create a base layer for the canvas
        canvas.Layers.Add(new SolidLayer("white"));

        // Create a rectangle to blur
        var rect = new RectangleShape();
        rect.Color = "purple";
        rect.Left = -20;
        rect.Top = -10;
        rect.Width = 40;
        rect.Height = 20;

        // Create the blur layer with rotation
        var blurLayer = new GaussianBlurLayer();
        blurLayer.BlurRadius = 2.0;
        blurLayer.Rotate = 45;
        blurLayer.Offset = new Vertex(50, 50);
        blurLayer.Shapes.Add(rect);

        canvas.Layers.Add(blurLayer);

        // Act
        var bitmap = canvas.Draw(100);

        // Assert
        Assert.That(bitmap, Is.Not.Null);
        await bitmap.VerifySnapshot();
    }

    [Test]
    public async Task Draw_WithOffset_BlursAtCorrectPosition()
    {
        // Arrange
        var canvas = new Canvas(100, 100);

        // Create a base layer for the canvas
        canvas.Layers.Add(new SolidLayer("white"));

        // Create a circle to blur
        var circle = new CircleShape();
        circle.Color = "orange";
        circle.Position = new Vertex(0, 0);
        circle.Radius = 20;

        // Create the blur layer with offset
        var blurLayer = new GaussianBlurLayer();
        blurLayer.BlurRadius = 1.5;
        blurLayer.Offset = new Vertex(25, 75);
        blurLayer.Shapes.Add(circle);

        canvas.Layers.Add(blurLayer);

        // Act
        var bitmap = canvas.Draw(100);

        // Assert
        Assert.That(bitmap, Is.Not.Null);
        await bitmap.VerifySnapshot();
    }

    [Test]
    public async Task Draw_WithZeroBlurRadius_DoesNotApplyBlur()
    {
        // Arrange
        var canvas = new Canvas(100, 100);

        // Create a base layer for the canvas
        canvas.Layers.Add(new SolidLayer("white"));

        // Create a sharp rectangle
        var rect = new RectangleShape();
        rect.Color = "black";
        rect.Left = 25;
        rect.Top = 25;
        rect.Width = 50;
        rect.Height = 50;

        // Create the blur layer with zero radius
        var blurLayer = new GaussianBlurLayer();
        blurLayer.BlurRadius = 0.0;
        blurLayer.Shapes.Add(rect);

        canvas.Layers.Add(blurLayer);

        // Act
        var bitmap = canvas.Draw(100);

        // Assert
        Assert.That(bitmap, Is.Not.Null);
        await bitmap.VerifySnapshot();
    }

    [Test]
    public async Task Draw_WithHighBlurRadius_CreatesStrongBlur()
    {
        // Arrange
        var canvas = new Canvas(100, 100);

        // Create a base layer for the canvas
        canvas.Layers.Add(new SolidLayer("white"));

        // Create a rectangle to blur heavily
        var rect = new RectangleShape();
        rect.Color = "red";
        rect.Left = 35;
        rect.Top = 35;
        rect.Width = 30;
        rect.Height = 30;

        // Create the blur layer with high radius
        var blurLayer = new GaussianBlurLayer();
        blurLayer.BlurRadius = 8.0;
        blurLayer.Shapes.Add(rect);

        canvas.Layers.Add(blurLayer);

        // Act
        var bitmap = canvas.Draw(100);

        // Assert
        Assert.That(bitmap, Is.Not.Null);
        await bitmap.VerifySnapshot();
    }
}
