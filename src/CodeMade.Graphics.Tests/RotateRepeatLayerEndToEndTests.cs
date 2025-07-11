using System.Threading.Tasks;
using NUnit.Framework;
using SkiaSharp;
using CodeMade.Graphics;

namespace CodeMade.Graphics.Tests;

/// <summary>
/// End-to-end tests for the RotateRepeatLayer class.
/// </summary>
[TestFixture]
public class RotateRepeatLayerEndToEndTests
{
    [Test]
    public async Task Draw_CreatesClockTickMarks_MatchesExpectedOutput()
    {
        // Arrange
        var canvas = new Canvas(100, 100);

        // Create a base layer for the canvas
        canvas.Layers.Add(new SolidLayer("white"));

        // Create a small rectangle that will be repeated as hour marks
        var tickMark = new RectangleShape();
        tickMark.Color = "black";
        tickMark.Left = -10;
        tickMark.Top = -45;
        tickMark.Width = 20;
        tickMark.Height = 10;

        // Create the rotate repeat layer for 12 hour marks
        var hourMarks = new RotateRepeatLayer();
        hourMarks.Shapes.Add(tickMark);
        hourMarks.RepeatCount = 12;
        hourMarks.RepeatRotate = 30; // 360/12 = 30 degrees
        hourMarks.Offset = new Vertex(50, 50); // Center of canvas

        canvas.Layers.Add(hourMarks);

        // Act
        var bitmap = canvas.Draw(100);

        // Assert
        Assert.That(bitmap, Is.Not.Null);
        await bitmap.VerifySnapshot();
    }

    [Test]
    public async Task Draw_WithStartAngle_OffsetsRotation()
    {
        // Arrange
        var canvas = new Canvas(100, 100);

        // Create a base layer for the canvas
        canvas.Layers.Add(new SolidLayer("white"));

        // Create a rectangle
        var shape = new RectangleShape();
        shape.Color = "red";
        shape.Left = -5;
        shape.Top = -30;
        shape.Width = 10;
        shape.Height = 20;
        shape.Smooth = true;

        // Create the rotate repeat layer with start angle
        var layer = new RotateRepeatLayer();
        layer.Shapes.Add(shape);
        layer.RepeatCount = 10;
        layer.RepeatRotate = 36;
        layer.Start = 0;
        layer.Offset = new Vertex(50, 50);

        canvas.Layers.Add(layer);

        // Act
        var bitmap = canvas.Draw(100);

        // Assert
        Assert.That(bitmap, Is.Not.Null);
        await bitmap.VerifySnapshot();
    }

    [Test]
    public async Task Draw_WithBaseRotation_CombinesWithRepeatRotation()
    {
        // Arrange
        var canvas = new Canvas(100, 100);

        // Create a base layer for the canvas
        canvas.Layers.Add(new SolidLayer("white"));

        // Create a triangle-like shape
        var shape = new RectangleShape();
        shape.Color = "blue";
        shape.Left = -3;
        shape.Top = -30;
        shape.Width = 6;
        shape.Height = 15;

        // Create the rotate repeat layer with base rotation
        var layer = new RotateRepeatLayer();
        layer.Shapes.Add(shape);
        layer.RepeatCount = 6;
        layer.RepeatRotate = 60;
        layer.Rotate = 30; // Base rotation of 30 degrees
        layer.Offset = new Vertex(0, 50);

        canvas.Layers.Add(layer);

        // Act
        var bitmap = canvas.Draw(100);

        // Assert
        Assert.That(bitmap, Is.Not.Null);
        await bitmap.VerifySnapshot();
    }

    [Test]
    public async Task Draw_WithMultipleShapes_RepeatsAllShapes()
    {
        // Arrange
        var canvas = new Canvas(100, 100);

        // Create a base layer for the canvas
        canvas.Layers.Add(new SolidLayer("white"));

        // Create multiple shapes
        var rect = new RectangleShape();
        rect.Color = "red";
        rect.Left = -10;
        rect.Top = 10;
        rect.Width = 10;
        rect.Height = 5;

        var circle = new CircleShape();
        circle.Color = "blue";
        circle.Position = new Vertex(50, 20);
        circle.Radius = 20;

        // Create the rotate repeat layer
        var layer = new RotateRepeatLayer();
        layer.Shapes.Add(rect);
        layer.Shapes.Add(circle);

        layer.RepeatCount = 8;
        layer.RepeatRotate = 45;
        layer.Offset = new Vertex(50, 50);

        canvas.Layers.Add(layer);

        // Act
        var bitmap = canvas.Draw(100);

        // Assert
        Assert.That(bitmap, Is.Not.Null);
        await bitmap.VerifySnapshot();
    }
}
