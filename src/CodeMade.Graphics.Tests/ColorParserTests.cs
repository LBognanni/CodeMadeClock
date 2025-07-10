using SkiaSharp;

namespace CodeMade.Graphics.Tests;

[TestFixture]
public class ColorParserTests
{
    private SKRect _bounds;

    [SetUp]
    public void SetUp()
    {
        _bounds = new SKRect(0, 0, 100, 100);
    }

    [Test]
    public void ParseColor_WithNullString_ShouldReturnTransparentPaint()
    {
        // Act
        using var result = ColorParser.ParseColor(null, _bounds);

        // Assert
        Assert.That(result.Color, Is.EqualTo(SKColors.Transparent));
        Assert.That(result.Shader, Is.Null);
    }

    [Test]
    public void ParseColor_WithEmptyString_ShouldReturnTransparentPaint()
    {
        // Act
        using var result = ColorParser.ParseColor("", _bounds);

        // Assert
        Assert.That(result.Color, Is.EqualTo(SKColors.Transparent));
        Assert.That(result.Shader, Is.Null);
    }

    [Test]
    public void ParseColor_WithHexColor_ShouldReturnPaintWithCorrectColor()
    {
        // Act
        using var result = ColorParser.ParseColor("#ff0000", _bounds);

        // Assert
        Assert.That(result.Color, Is.EqualTo(new SKColor(255, 0, 0, 255)));
        Assert.That(result.Shader, Is.Null);
    }

    [Test]
    public void ParseColor_WithNamedColor_ShouldReturnPaintWithCorrectColor()
    {
        // Act
        using var result = ColorParser.ParseColor("red", _bounds);

        // Assert
        Assert.That(result.Color, Is.EqualTo(SKColors.Red));
        Assert.That(result.Shader, Is.Null);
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
        // Act
        using var hexRed = ColorParser.ParseColor("#ff0000", _bounds);
        using var namedRed = ColorParser.ParseColor("red", _bounds);
        
        using var hexBlue = ColorParser.ParseColor("#0000ff", _bounds);
        using var namedBlue = ColorParser.ParseColor("blue", _bounds);

        // Assert
        Assert.That(hexRed.Color, Is.EqualTo(namedRed.Color));
        Assert.That(hexBlue.Color, Is.EqualTo(namedBlue.Color));
    }

    [Test]
    public void ParseColor_WithLinearGradient_ShouldReturnPaintWithShader()
    {
        // Act
        using var result = ColorParser.ParseColor("0-red-blue", _bounds);

        // Assert
        Assert.That(result.Shader, Is.Not.Null);
        // When using shader, color property is not used, so we just check shader is set
    }

    [Test]
    public void ParseColor_WithLinearGradient_MultipleColors_ShouldReturnPaintWithShader()
    {
        // Act
        using var result = ColorParser.ParseColor("45-red-green-blue", _bounds);

        // Assert
        Assert.That(result.Shader, Is.Not.Null);
        // When using shader, color property is not used, so we just check shader is set
    }

    [Test]
    public void ParseColor_WithLinearGradient_HexColors_ShouldReturnPaintWithShader()
    {
        // Act
        using var result = ColorParser.ParseColor("90-#ff0000-#0000ff", _bounds);

        // Assert
        Assert.That(result.Shader, Is.Not.Null);
        // When using shader, color property is not used, so we just check shader is set
    }

    [Test]
    public void ParseColor_WithInvalidGradient_TooFewColors_ShouldReturnSolidColor()
    {
        // Act
        using var result = ColorParser.ParseColor("45-red", _bounds);

        // Assert
        Assert.That(result.Shader, Is.Null);
        Assert.That(result.Color, Is.Not.EqualTo(SKColors.Empty));
    }

    [Test]
    public void ParseColor_WithInvalidGradient_NonNumericAngle_ShouldReturnSolidColor()
    {
        // Act
        using var result = ColorParser.ParseColor("abc-red-blue", _bounds);

        // Assert
        Assert.That(result.Shader, Is.Null);
        Assert.That(result.Color, Is.Not.EqualTo(SKColors.Empty));
    }

    [Test]
    public void ParseSolidColor_ShouldReturnCorrectColor()
    {
        // Act & Assert
        Assert.That(ColorParser.ParseSolidColor("#ff0000"), Is.EqualTo(new SKColor(255, 0, 0, 255)));
        Assert.That(ColorParser.ParseSolidColor("red"), Is.EqualTo(SKColors.Red));
        Assert.That(ColorParser.ParseSolidColor(null), Is.EqualTo(SKColors.Transparent));
        Assert.That(ColorParser.ParseSolidColor(""), Is.EqualTo(SKColors.Transparent));
    }

    [Test]
    public void ParseColor_WithRadialGradient_CenterPosition_ShouldReturnPaintWithShader()
    {
        // Act
        using var result = ColorParser.ParseColor("(0.5,0.5)-red-green-blue", _bounds);

        // Assert
        Assert.That(result.Shader, Is.Not.Null);
    }

    [Test]
    public void ParseColor_WithRadialGradient_WithSize_ShouldReturnPaintWithShader()
    {
        // Act
        using var result = ColorParser.ParseColor("(0.5,0,2)-#fff-#000", _bounds);

        // Assert
        Assert.That(result.Shader, Is.Not.Null);
    }

    [Test]
    public void ParseColor_WithRadialGradient_TwoColors_ShouldReturnPaintWithShader()
    {
        // Act
        using var result = ColorParser.ParseColor("(0.75,0.25)-white-black", _bounds);

        // Assert
        Assert.That(result.Shader, Is.Not.Null);
    }

    [Test]
    public void ParseColor_WithInvalidRadialGradient_MissingClosingParen_ShouldReturnSolidColor()
    {
        // Act
        using var result = ColorParser.ParseColor("(0.5,0.5-red-blue", _bounds);

        // Assert
        Assert.That(result.Shader, Is.Null);
        Assert.That(result.Color, Is.Not.EqualTo(SKColors.Empty));
    }

    [Test]
    public void ParseColor_WithInvalidRadialGradient_InvalidCoordinates_ShouldThrowException()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => 
        {
            using var result = ColorParser.ParseColor("(abc,0.5)-red-blue", _bounds);
        });
    }

    [Test]
    public void ParseColor_WithInvalidRadialGradient_TooFewCoordinates_ShouldThrowException()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => 
        {
            using var result = ColorParser.ParseColor("(0.5)-red-blue", _bounds);
        });
    }

    [Test]
    public void ParseColor_WithConicalGradient_BasicFormat_ShouldReturnPaintWithShader()
    {
        // Act
        using var result = ColorParser.ParseColor("c-red-green-blue", _bounds);

        // Assert
        Assert.That(result.Shader, Is.Not.Null);
    }

    [Test]
    public void ParseColor_WithConicalGradient_WithSmoothTransition_ShouldReturnPaintWithShader()
    {
        // Act
        using var result = ColorParser.ParseColor("c-red-green-blue-red", _bounds);

        // Assert
        Assert.That(result.Shader, Is.Not.Null);
    }

    [Test]
    public void ParseColor_WithConicalGradient_WithCenter_ShouldReturnPaintWithShader()
    {
        // Act
        using var result = ColorParser.ParseColor("c-(.75,.25)-#fff-#000", _bounds);

        // Assert
        Assert.That(result.Shader, Is.Not.Null);
    }

    [Test]
    public void ParseColor_WithConicalGradient_WithCenterAndAngle_ShouldReturnPaintWithShader()
    {
        // Act
        using var result = ColorParser.ParseColor("c-(.5,.5)-45-#fff-#000", _bounds);

        // Assert
        Assert.That(result.Shader, Is.Not.Null);
    }

    [Test]
    public void ParseColor_WithConicalGradient_WithAngleOnly_ShouldReturnPaintWithShader()
    {
        // Act
        using var result = ColorParser.ParseColor("c-90-red-blue", _bounds);

        // Assert
        Assert.That(result.Shader, Is.Not.Null);
    }

    [Test]
    public void ParseColor_WithConicalGradient_AlternativeFormat_ShouldReturnPaintWithShader()
    {
        // Act
        using var result = ColorParser.ParseColor("c(.5,.5)-red-blue", _bounds);

        // Assert
        Assert.That(result.Shader, Is.Not.Null);
    }

    [Test]
    public void ParseColor_WithInvalidConicalGradient_InvalidCoordinates_ShouldThrowException()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => 
        {
            using var result = ColorParser.ParseColor("c-(abc,0.5)-red-blue", _bounds);
        });
    }

    [Test]
    public void ParseColor_WithInvalidConicalGradient_MissingClosingParen_ShouldThrowException()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => 
        {
            using var result = ColorParser.ParseColor("c-(0.5,0.5-red-blue", _bounds);
        });
    }

    [Test]
    public void ParseColor_WithInvalidConicalGradient_TooManyCoordinates_ShouldThrowException()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => 
        {
            using var result = ColorParser.ParseColor("c-(0.5,0.5,0.3)-red-blue", _bounds);
        });
    }

    [Test]
    public void ParseColor_WithInvalidConicalGradient_JustC_ShouldReturnSolidColor()
    {
        // Act
        using var result = ColorParser.ParseColor("c", _bounds);

        // Assert
        Assert.That(result.Shader, Is.Null);
        Assert.That(result.Color, Is.Not.EqualTo(SKColors.Empty));
    }

    [Test]
    public void ParseColor_WithInvalidConicalGradient_TooFewColorsWithAngle_ShouldThrowException()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => 
        {
            using var result = ColorParser.ParseColor("c-90-red", _bounds);
        });
    }
}
