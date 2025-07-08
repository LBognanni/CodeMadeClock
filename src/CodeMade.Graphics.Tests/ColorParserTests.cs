using SkiaSharp;

namespace CodeMade.Graphics.Tests;

[TestFixture]
public class ColorParserTests
{
    [Test]
    public void ParseColor_WithNullString_ShouldReturnTransparent()
    {
        // Act
        var result = ColorParser.ParseColor(null);

        // Assert
        Assert.That(result, Is.EqualTo(SKColors.Transparent));
    }

    [Test]
    public void ParseColor_WithEmptyString_ShouldReturnTransparent()
    {
        // Act
        var result = ColorParser.ParseColor("");

        // Assert
        Assert.That(result, Is.EqualTo(SKColors.Transparent));
    }

    [Test]
    public void ParseColor_WithHexColor_ShouldCallParseHexColor()
    {
        // Act
        var result = ColorParser.ParseColor("#ff0000");

        // Assert
        Assert.That(result, Is.EqualTo(new SKColor(255, 0, 0, 255)));
    }

    [Test]
    public void ParseColor_WithNamedColor_ShouldCallParseNamedColor()
    {
        // Act
        var result = ColorParser.ParseColor("red");

        // Assert
        Assert.That(result, Is.EqualTo(SKColors.Red));
    }

    [TestCase("#ff0000", 255, 0, 0, 255, TestName = "Full red hex")]
    [TestCase("#00ff00", 0, 255, 0, 255, TestName = "Full green hex")]
    [TestCase("#0000ff", 0, 0, 255, 255, TestName = "Full blue hex")]
    [TestCase("#ffffff", 255, 255, 255, 255, TestName = "Full white hex")]
    [TestCase("#000000", 0, 0, 0, 255, TestName = "Full black hex")]
    public void ParseHexColor_WithFullHexColors_ShouldReturnCorrectColor(string hex, byte r, byte g, byte b, byte a)
    {
        // Act
        var result = ColorParser.ParseHexColor(hex);

        // Assert
        Assert.That(result.Red, Is.EqualTo(r));
        Assert.That(result.Green, Is.EqualTo(g));
        Assert.That(result.Blue, Is.EqualTo(b));
        Assert.That(result.Alpha, Is.EqualTo(a));
    }

    [TestCase("#f00", 255, 0, 0, 255, TestName = "Short red hex")]
    [TestCase("#0f0", 0, 255, 0, 255, TestName = "Short green hex")]
    [TestCase("#00f", 0, 0, 255, 255, TestName = "Short blue hex")]
    [TestCase("#fff", 255, 255, 255, 255, TestName = "Short white hex")]
    [TestCase("#000", 0, 0, 0, 255, TestName = "Short black hex")]
    public void ParseHexColor_WithShortHexColors_ShouldReturnCorrectColor(string hex, byte r, byte g, byte b, byte a)
    {
        // Act
        var result = ColorParser.ParseHexColor(hex);

        // Assert
        Assert.That(result.Red, Is.EqualTo(r));
        Assert.That(result.Green, Is.EqualTo(g));
        Assert.That(result.Blue, Is.EqualTo(b));
        Assert.That(result.Alpha, Is.EqualTo(a));
    }

    [TestCase("#ff000080", 255, 0, 0, 128, TestName = "Full red with alpha")]
    [TestCase("#00ff0040", 0, 255, 0, 64, TestName = "Full green with alpha")]
    [TestCase("#0000ff20", 0, 0, 255, 32, TestName = "Full blue with alpha")]
    public void ParseHexColor_WithAlphaChannel_ShouldReturnCorrectColor(string hex, byte r, byte g, byte b, byte a)
    {
        // Act
        var result = ColorParser.ParseHexColor(hex);

        // Assert
        Assert.That(result.Red, Is.EqualTo(r));
        Assert.That(result.Green, Is.EqualTo(g));
        Assert.That(result.Blue, Is.EqualTo(b));
        Assert.That(result.Alpha, Is.EqualTo(a));
    }

    [TestCase("#f008", 255, 0, 0, 136, TestName = "Short red with alpha")]
    [TestCase("#0f04", 0, 255, 0, 68, TestName = "Short green with alpha")]
    [TestCase("#00f2", 0, 0, 255, 34, TestName = "Short blue with alpha")]
    public void ParseHexColor_WithShortAlphaChannel_ShouldReturnCorrectColor(string hex, byte r, byte g, byte b, byte a)
    {
        // Act
        var result = ColorParser.ParseHexColor(hex);

        // Assert
        Assert.That(result.Red, Is.EqualTo(r));
        Assert.That(result.Green, Is.EqualTo(g));
        Assert.That(result.Blue, Is.EqualTo(b));
        Assert.That(result.Alpha, Is.EqualTo(a));
    }

    [TestCase("#gg0000", TestName = "Invalid hex characters")]
    [TestCase("#ff", TestName = "Too short")]
    [TestCase("#ff00000000", TestName = "Too long")]
    [TestCase("#", TestName = "Only hash")]
    public void ParseHexColor_WithInvalidHex_ShouldReturnTransparent(string hex)
    {
        // Act
        var result = ColorParser.ParseHexColor(hex);

        // Assert
        Assert.That(result, Is.EqualTo(SKColors.Transparent));
    }

    [TestCase("red", TestName = "Red")]
    [TestCase("green", TestName = "Green")]
    [TestCase("blue", TestName = "Blue")]
    [TestCase("white", TestName = "White")]
    [TestCase("black", TestName = "Black")]
    [TestCase("yellow", TestName = "Yellow")]
    [TestCase("cyan", TestName = "Cyan")]
    [TestCase("magenta", TestName = "Magenta")]
    [TestCase("transparent", TestName = "Transparent")]
    public void ParseNamedColor_WithValidNames_ShouldReturnCorrectColor(string colorName)
    {
        // Act
        var result = ColorParser.ParseNamedColor(colorName);

        // Assert
        Assert.That(result, Is.Not.EqualTo(SKColors.Empty));
        
        // Verify specific colors
        var expectedColor = colorName.ToLowerInvariant() switch
        {
            "red" => SKColors.Red,
            "green" => SKColors.Green,
            "blue" => SKColors.Blue,
            "white" => SKColors.White,
            "black" => SKColors.Black,
            "yellow" => SKColors.Yellow,
            "cyan" => SKColors.Cyan,
            "magenta" => SKColors.Magenta,
            "transparent" => SKColors.Transparent,
            _ => SKColors.Transparent
        };
        
        Assert.That(result, Is.EqualTo(expectedColor));
    }

    [TestCase("RED", TestName = "Uppercase")]
    [TestCase("Blue", TestName = "Mixed case")]
    [TestCase("WHITE", TestName = "All caps")]
    public void ParseNamedColor_WithDifferentCasing_ShouldReturnCorrectColor(string colorName)
    {
        // Act
        var result = ColorParser.ParseNamedColor(colorName);

        // Assert
        Assert.That(result, Is.Not.EqualTo(SKColors.Empty));
        Assert.That(result, Is.Not.EqualTo(SKColors.Transparent));
    }

    [TestCase("gray", TestName = "Gray spelling")]
    [TestCase("grey", TestName = "Grey spelling")]
    [TestCase("darkgray", TestName = "Dark gray spelling")]
    [TestCase("darkgrey", TestName = "Dark grey spelling")]
    [TestCase("lightgray", TestName = "Light gray spelling")]
    [TestCase("lightgrey", TestName = "Light grey spelling")]
    public void ParseNamedColor_WithAlternativeSpellings_ShouldReturnCorrectColor(string colorName)
    {
        // Act
        var result = ColorParser.ParseNamedColor(colorName);

        // Assert
        Assert.That(result, Is.Not.EqualTo(SKColors.Empty));
        Assert.That(result, Is.Not.EqualTo(SKColors.Transparent));
    }

    [TestCase("invalidcolor", TestName = "Invalid color name")]
    [TestCase("notacolor", TestName = "Not a color")]
    [TestCase("123", TestName = "Numeric")]
    [TestCase("", TestName = "Empty string")]
    public void ParseNamedColor_WithInvalidNames_ShouldReturnTransparent(string colorName)
    {
        // Act
        var result = ColorParser.ParseNamedColor(colorName);

        // Assert
        Assert.That(result, Is.EqualTo(SKColors.Transparent));
    }

    [Test]
    public void ParseColor_WithValidHexAndNamedColors_ShouldReturnSameResults()
    {
        // Arrange & Act
        var hexRed = ColorParser.ParseColor("#ff0000");
        var namedRed = ColorParser.ParseColor("red");
        
        var hexBlue = ColorParser.ParseColor("#0000ff");
        var namedBlue = ColorParser.ParseColor("blue");

        // Assert
        Assert.That(hexRed, Is.EqualTo(namedRed));
        Assert.That(hexBlue, Is.EqualTo(namedBlue));
    }
}
