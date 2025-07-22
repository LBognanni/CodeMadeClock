using CodeMade.ClockLib.LocationMoving;
using NSubstitute;

namespace CodeMade.ClockLib.Tests.LocationMoving;

[TestFixture]
public class LocationFixerTests
{
    private IScreens _mockScreens;
    private LocationFixer _locationFixer;

    [SetUp]
    public void SetUp()
    {
        _mockScreens = Substitute.For<IScreens>();
        _locationFixer = new LocationFixer(_mockScreens);
    }

    [Test]
    public void FixLocation_WhenClockIsCompletelyOnScreen_ReturnsOriginalLocation()
    {
        // Arrange
        var location = new Point(100, 100);
        var size = new Size(200, 200);
        var screen = new Rectangle(0, 0, 1920, 1080);
        
        _mockScreens.Screens.Returns(new[] { screen });

        // Act
        var result = _locationFixer.FixLocation(location, size);

        // Assert
        Assert.That(result, Is.EqualTo(location));
    }

    [Test]
    public void FixLocation_WhenClockIsPartiallyOffScreen_MovesToFitOnScreen()
    {
        // Arrange
        var location = new Point(1850, 100); // Clock would extend past right edge
        var size = new Size(200, 200);
        var screen = new Rectangle(0, 0, 1920, 1080);
        
        _mockScreens.Screens.Returns(new[] { screen });

        // Act
        var result = _locationFixer.FixLocation(location, size);

        // Assert
        Assert.That(result.X, Is.EqualTo(1720)); // 1920 - 200 = 1720
        Assert.That(result.Y, Is.EqualTo(100)); // Y unchanged
    }

    [Test]
    public void FixLocation_WhenClockIsOffScreenLeft_MovesToLeftEdge()
    {
        // Arrange
        var location = new Point(-50, 100);
        var size = new Size(200, 200);
        var screen = new Rectangle(0, 0, 1920, 1080);
        
        _mockScreens.Screens.Returns(new[] { screen });

        // Act
        var result = _locationFixer.FixLocation(location, size);

        // Assert
        Assert.That(result.X, Is.EqualTo(0));
        Assert.That(result.Y, Is.EqualTo(100));
    }

    [Test]
    public void FixLocation_WhenClockIsOffScreenTop_MovesToTopEdge()
    {
        // Arrange
        var location = new Point(100, -50);
        var size = new Size(200, 200);
        var screen = new Rectangle(0, 0, 1920, 1080);
        
        _mockScreens.Screens.Returns(new[] { screen });

        // Act
        var result = _locationFixer.FixLocation(location, size);

        // Assert
        Assert.That(result.X, Is.EqualTo(100));
        Assert.That(result.Y, Is.EqualTo(0));
    }

    [Test]
    public void FixLocation_WhenClockIsOffScreenBottom_MovesToBottomEdge()
    {
        // Arrange
        var location = new Point(100, 1000);
        var size = new Size(200, 200);
        var screen = new Rectangle(0, 0, 1920, 1080);
        
        _mockScreens.Screens.Returns(new[] { screen });

        // Act
        var result = _locationFixer.FixLocation(location, size);

        // Assert
        Assert.That(result.X, Is.EqualTo(100));
        Assert.That(result.Y, Is.EqualTo(880)); // 1080 - 200 = 880
    }

    [Test]
    public void FixLocation_WithMultipleScreens_MovesToClosestScreen()
    {
        // Arrange
        var location = new Point(-50, 100); // Between screens
        var size = new Size(200, 200);
        var screen1 = new Rectangle(0, 0, 1920, 1080);
        var screen2 = new Rectangle(1920, 0, 1920, 1080);
        
        _mockScreens.Screens.Returns(new[] { screen1, screen2 });

        // Act
        var result = _locationFixer.FixLocation(location, size);

        // Assert
        Assert.That(result.X, Is.EqualTo(0)); // Moved to left edge of first screen
        Assert.That(result.Y, Is.EqualTo(100));
    }

    [Test]
    public void FixLocation_WhenClockIntersectsMultipleScreens_ReturnsOriginalLocation()
    {
        // Arrange
        var location = new Point(1800, 100); // Overlaps both screens
        var size = new Size(200, 200);
        var screen1 = new Rectangle(0, 0, 1920, 1080);
        var screen2 = new Rectangle(1920, 0, 1920, 1080);
        
        _mockScreens.Screens.Returns(new[] { screen1, screen2 });

        // Act
        var result = _locationFixer.FixLocation(location, size);

        // Assert
        Assert.That(result, Is.EqualTo(location));
    }

    [Test]
    public void FixLocation_WhenNoScreens_ReturnsOriginalLocation()
    {
        // Arrange
        var location = new Point(100, 100);
        var size = new Size(200, 200);
        
        _mockScreens.Screens.Returns(Array.Empty<Rectangle>());

        // Act
        var result = _locationFixer.FixLocation(location, size);

        // Assert
        Assert.That(result, Is.EqualTo(location));
    }
}
