using System.Threading.Tasks;
using CodeMade.Graphics;
using CodeMade.Graphics.Timed;
using Moq;
using NUnit.Framework;
using SkiaSharp;

namespace CodeMade.Graphics.Tests;

/// <summary>
/// End-to-end tests for the NumbersLayer class.
/// </summary>
[TestFixture]
public class NumbersLayerEndToEndTests
{
    private IFontCache _fontCache = null!;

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
    public async Task NumbersLayer_MinuteMarkers_ShouldRenderCorrectly()
    {
        // Arrange
        var canvas = new Canvas(102, 102);
        
        // Create a white background
        canvas.Layers.Add(new SolidLayer("white"));

        var numbersLayer = new NumbersLayer(_fontCache)
        {
            Numbers = new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12 },
            NumbersText = new[] { "05", "10", "15", "20", "25", "30", "35", "40", "45", "50", "55", "00" },
            Color = "#f008",
            FontName = "Tahoma Bold",
            FontSize = 4,
            Radius = 41.5f,
            Offset = new Vertex(51, 51)
        };

        canvas.Layers.Add(numbersLayer);

        // Act
        var bitmap = canvas.Draw(100);

        // Assert
        Assert.That(bitmap, Is.Not.Null);
        await bitmap.VerifySnapshot();
    }

    [Test]
    public async Task NumbersLayer_SelectedHoursWithRotateIn_ShouldRenderCorrectly()
    {
        // Arrange
        var canvas = new Canvas(102, 102);
        
        // Create a white background
        canvas.Layers.Add(new SolidLayer("white"));

        var numbersLayer = new NumbersLayer(_fontCache)
        {
            Numbers = new[] { 2, 10, 12 },
            Color = "#000c",
            FontName = "Palatino Linotype Bold",
            FontSize = 16,
            Radius = 32f,
            RotateMode = RotateTextMode.RotateIn,
            Offset = new Vertex(51, 51)
        };

        canvas.Layers.Add(numbersLayer);

        // Act
        var bitmap = canvas.Draw(100);

        // Assert
        Assert.That(bitmap, Is.Not.Null);
        await bitmap.VerifySnapshot();
    }

    [Test]
    public async Task NumbersLayer_SelectedHoursWithRotateOut_ShouldRenderCorrectly()
    {
        // Arrange
        var canvas = new Canvas(102, 102);
        
        // Create a white background
        canvas.Layers.Add(new SolidLayer("white"));

        var numbersLayer = new NumbersLayer(_fontCache)
        {
            Numbers = new[] { 4, 6, 8 },
            Color = "#000c",
            FontName = "Palatino Linotype Bold",
            FontSize = 16,
            Radius = 32f,
            RotateMode = RotateTextMode.RotateOut,
            Offset = new Vertex(51, 51)
        };

        canvas.Layers.Add(numbersLayer);

        // Act
        var bitmap = canvas.Draw(100);

        // Assert
        Assert.That(bitmap, Is.Not.Null);
        await bitmap.VerifySnapshot();
    }

    [Test]
    public async Task NumbersLayer_CombinedLayers_ShouldRenderCorrectly()
    {
        // Arrange
        var canvas = new Canvas(102, 102);
        
        // Create a white background
        canvas.Layers.Add(new SolidLayer("white"));

        // Add minute markers
        var minuteLayer = new NumbersLayer(_fontCache)
        {
            Numbers = new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12 },
            NumbersText = new[] { "05", "10", "15", "20", "25", "30", "35", "40", "45", "50", "55", "00" },
            Color = "#f008",
            FontName = "Tahoma Bold",
            FontSize = 4,
            Radius = 41.5f,
            Offset = new Vertex(51, 51)
        };

        // Add rotated-in hour numbers
        var rotateInLayer = new NumbersLayer(_fontCache)
        {
            Numbers = new[] { 2, 10, 12 },
            Color = "#000c",
            FontName = "Palatino Linotype Bold",
            FontSize = 16,
            Radius = 32f,
            RotateMode = RotateTextMode.RotateIn,
            Offset = new Vertex(51, 51)
        };

        // Add rotated-out hour numbers
        var rotateOutLayer = new NumbersLayer(_fontCache)
        {
            Numbers = new[] { 4, 6, 8 },
            Color = "#000c",
            FontName = "Palatino Linotype Bold",
            FontSize = 16,
            Radius = 32f,
            RotateMode = RotateTextMode.RotateOut,
            Offset = new Vertex(51, 51)
        };

        canvas.Layers.Add(minuteLayer);
        canvas.Layers.Add(rotateInLayer);
        canvas.Layers.Add(rotateOutLayer);

        // Act
        var bitmap = canvas.Draw(100);

        // Assert
        Assert.That(bitmap, Is.Not.Null);
        await bitmap.VerifySnapshot();
    }

    [Test]
    public async Task NumbersLayer_DefaultNumbers_ShouldRenderCorrectly()
    {
        // Arrange
        var canvas = new Canvas(102, 102);
        
        // Create a white background
        canvas.Layers.Add(new SolidLayer("white"));

        var numbersLayer = new NumbersLayer(_fontCache)
        {
            Color = "#000000",
            FontName = "Arial",
            FontSize = 12,
            Radius = 35f,
            Offset = new Vertex(51, 51)
        };

        canvas.Layers.Add(numbersLayer);

        // Act
        var bitmap = canvas.Draw(100);

        // Assert
        Assert.That(bitmap, Is.Not.Null);
        await bitmap.VerifySnapshot();
    }

    [Test]
    public async Task NumbersLayer_24HourMode_ShouldRenderCorrectly()
    {
        // Arrange
        var canvas = new Canvas(102, 102);
        
        // Create a white background
        canvas.Layers.Add(new SolidLayer("white"));

        var numbersLayer = new NumbersLayer(_fontCache)
        {
            Color = "#000000",
            FontName = "Arial",
            FontSize = 8,
            Radius = 40f,
            Is24Hours = true,
            Offset = new Vertex(51, 51)
        };

        canvas.Layers.Add(numbersLayer);

        // Act
        var bitmap = canvas.Draw(100);

        // Assert
        Assert.That(bitmap, Is.Not.Null);
        await bitmap.VerifySnapshot();
    }
}
