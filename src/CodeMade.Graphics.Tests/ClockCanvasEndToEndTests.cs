using SkiaSharp;
using Moq;
using NodaTime;
using CodeMade.Graphics.Timed;
using CodeMade.Graphics.Timed.TimedLayers;
using CodeMade.Graphics.Timed.TimedText;
using ITimer = CodeMade.Graphics.Timed.ITimer;

namespace CodeMade.Graphics.Tests;

/// <summary>
/// End-to-end integration tests for ClockCanvas that generate and verify actual images.
/// These tests validate the complete rendering pipeline and optimization behavior.
/// </summary>
[TestFixture]
//[Ignore("WIP")]
public class ClockCanvasEndToEndTests
{
  private Mock<ITimer> _mockTimer = null!;
  private IFontCache _fontCache = null!;

  [SetUp]
  public void SetUp()
  {
    _mockTimer = new Mock<ITimer>();
    _fontCache = new FontCache(Mock.Of<IFileReader>());

    // Set up a fixed time for consistent testing: 3:15:45 PM
    var fixedTime = Instant.FromUtc(2025, 7, 18, 15, 15, 45);
    _mockTimer.Setup(x => x.GetTime()).Returns(fixedTime);
  }

  [TearDown]
  public void TearDown()
  {
    _fontCache?.Dispose();
  }

  [Test]
  public async Task OptimizeFor_WithComplexClockCanvas_ShouldGenerateIdenticalImages()
  {
    // Arrange
    const int canvasWidth = 400;
    const int canvasHeight = 400;
    const int optimizedWidth = 200;

    var canvas = new Canvas(canvasWidth, canvasHeight);

    // Create background
    var backgroundLayer = new SolidLayer
    {
      BackgroundColor = "#f0f0f0"
    };
    canvas.Layers.Add(backgroundLayer);

    // Create static decorative layer (should be merged)
    var decorativeLayer = new Layer();
    decorativeLayer.Shapes.Add(new CircleShape
    {
      Position = new Vertex(200, 200),
      Radius = 180,
      Color = "#333333"
    });

    // Add hour markers
    for (int hour = 1; hour <= 12; hour++)
    {
      var angle = (hour - 3) * 30 * Math.PI / 180; // Start from 3 o'clock position
      var x = 200 + 160 * Math.Cos(angle);
      var y = 200 + 160 * Math.Sin(angle);

      decorativeLayer.Shapes.Add(new CircleShape
      {
        Position = new Vertex(x, y),
        Radius = 5,
        Color = "#666666"
      });
    }
    canvas.Layers.Add(decorativeLayer);

    // Create hours layer (should be skipped from merging)
    var hoursLayer = new HoursLayer
    {
      Offset = new Vertex(200, 200)
    };
    hoursLayer.Shapes.Add(new RectangleShape
    {
      Left = 195,
      Top = 120,
      Width = 10,
      Height = 80,
      Color = "#ff0000"
    });
    canvas.Layers.Add(hoursLayer);

    // Create minutes layer (should be skipped from merging)
    var minutesLayer = new MinutesLayer
    {
      Offset = new Vertex(200, 200),
      Smooth = true
    };
    minutesLayer.Shapes.Add(new RectangleShape
    {
      Left = 198,
      Top = 100,
      Width = 4,
      Height = 100,
      Color = "#00ff00"
    });
    canvas.Layers.Add(minutesLayer);

    // Create seconds layer (should be skipped from merging)
    var secondsLayer = new SecondsLayer
    {
      Offset = new Vertex(200, 200),
      Smooth = true
    };
    secondsLayer.Shapes.Add(new RectangleShape
    {
      Left = 199,
      Top = 80,
      Width = 2,
      Height = 120,
      Color = "#0000ff"
    });
    canvas.Layers.Add(secondsLayer);

    // Add another static layer (should be merged)
    var numbersLayer = new Layer();
    numbersLayer.Shapes.Add(new TextShape(_fontCache)
    {
      Text = "12",
      FontName = "Arial",
      FontSize = 20,
      Color = "#000000",
      Position = new Vertex(190, 30),
      Centered = true
    });
    numbersLayer.Shapes.Add(new TextShape(_fontCache)
    {
      Text = "6",
      FontName = "Arial",
      FontSize = 20,
      Color = "#000000",
      Position = new Vertex(190, 360),
      Centered = true
    });
    canvas.Layers.Add(numbersLayer);

    // Add hour text (should be skipped from merging)
    var hourText = new HourText(_fontCache)
    {
      FontName = "Arial",
      FontSize = 16,
      Color = "#333333",
      Position = new Vertex(150, 250),
      Centered = true
    };
    canvas.Layers.Add(hourText);

    // Add minute text (should be skipped from merging)
    var minuteText = new MinuteText(_fontCache)
    {
      FontName = "Arial",
      FontSize = 14,
      Color = "#666666",
      Position = new Vertex(250, 250),
      Centered = true
    };
    canvas.Layers.Add(minuteText);

    // Add center dot
    var centerLayer = new Layer();
    centerLayer.Shapes.Add(new CircleShape
    {
      Position = new Vertex(200, 200),
      Radius = 8,
      Color = "#000000"
    });
    canvas.Layers.Add(centerLayer);

    var clockCanvas = new ClockCanvas(_mockTimer.Object, canvas);

    // Update the clock to set the time-based rotations
    clockCanvas.Update();

    // Act
    var optimizedClockCanvas = clockCanvas.OptimizeFor(optimizedWidth);
    optimizedClockCanvas.Update(); // Ensure optimized canvas is also updated

    // Assert
    using var originalBitmap = clockCanvas.Draw(optimizedWidth);
    using var optimizedBitmap = optimizedClockCanvas.Draw(optimizedWidth);

    Assert.That(originalBitmap, Is.Not.Null);
    Assert.That(optimizedBitmap, Is.Not.Null);
    Assert.That(originalBitmap.Width, Is.EqualTo(optimizedBitmap.Width));
    Assert.That(originalBitmap.Height, Is.EqualTo(optimizedBitmap.Height));

    // Compare pixels to ensure they generate identical images
    var originalPixels = originalBitmap.Pixels;
    var optimizedPixels = optimizedBitmap.Pixels;

    Assert.That(originalPixels.Length, Is.EqualTo(optimizedPixels.Length));

    await originalBitmap.VerifySnapshot();
    await optimizedBitmap.VerifySnapshot();

  }

}
