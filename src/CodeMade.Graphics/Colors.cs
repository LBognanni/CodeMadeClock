using SkiaSharp;
using System;
using System.Globalization;

namespace CodeMade.Graphics;

/// <summary>
/// 
/// Clock supports several color styles: solid, linear gradients, conical gradients, and radial gradients
/// 
/// ## 🎨 Solid colors
/// 
/// Colors in the serialization format are inspired by HTML and CSS, and can be represented in one of the following formats:
/// 
///  - `#rrggbbaa`: Each part of the color is encoded by a 2 digits hex value between 00 and FF. The alpha component is optional. For example, fully opaque red is `#ff0000ff` or `#ff0000`. There are a number of online color pickers to help you find the perfect color! [Here is one](https://htmlcolors.com/color-picker)
///  - `#rgba` Same as the above but each digit will be automatically doubled. So `#fed3` will be converted to `#ffeedd33`. Again, red will be `#f00f` or `#f00`
///  - The name of any [known color](https://docs.microsoft.com/en-us/dotnet/api/system.drawing.knowncolor?view=net-5.0), like `red` or `blue`
///  
/// ## ➡ Linear gradients
/// 
/// You can specify linear gradients by using the format `angle-color1-color2[...-colorN]` where `angle` is the angle in degrees, and `color1` and `color2` are the colors in any of the formats above.
/// Examples of valid linear gradients are:
///  - `0-red-blue` will draw a horizontal linear gradient from red to blue
///  - `45-red-blue-green` will draw a linear gradient from red to blue to green, angled at 45 degrees
///  - `90-#fff-#0008` will draw a vertical linear gradient from solid white to 50% transparent black
/// 
/// ## ❇ Radial gradients
/// 
/// Radial gradients take the form of `(cx,cy[,sz])-color1-color2[...-colorN]` where `cx` and `cy` are the coordinates of the center of the gradient, sz is the size of the gradient, and `color1..N` are the colors in any of the formats above.
/// `cx` and `cy` are expressed in fractional values, where (0.5, 0.5)is the center of the rectangle, and (0, 0) is the top left corner.
/// `sz` is optional and defaults to 1.
/// 
/// Examples of valid radial gradients are:
///  - `(0.5,0.5)-red-green-blue` will draw a radial gradient from red to green to blue, with the center of the gradient at the center of the rectangle, and a radius of half the size of the shape
///  - `(0.5,0)-#fff-#000` will draw a radial gradient from white to black, with the center of the gradient at the center of the top edge of the rectangle, and a radius of half the size of the shape
///  - `(0.5,0,2)-#fff-#000` will draw a radial gradient from white to black, with the center of the gradient at the center of the top edge of the rectangle, and a radius of the size of the shape
/// 
/// ## 🔄 Conical gradients
/// 
/// Conical gradients take the form of `c[-(cx,cy)][-angle]-color1-color2[...-colorN]` where `cx` and `cy` are the coordinates of the center of the gradient, 
/// `angle` is the starting angle in degrees, and `color1..N` are the colors in any of the formats above.
/// `cx` and `cy` are optional and default to 0.5, 0.5 (the center of the rectangle). `angle` is also optional and defaults to 0.
/// 
/// Note that the first color is not repeated at the end of the gradient, so if you want a smooth transition you should repeat the first color at the end.
/// 
/// Examples of valid conical gradients are:
///  - `c-red-green-blue` will draw a conical gradient from red to green to blue, starting at 0 degrees, and with the center of the gradient at the center of the rectangle
///  - `c-red-green-blue-red` will do the same as above, but will have a smooth transition between blue and red
///  - `c-(.75,.25)-#fff-#000` will draw a conical gradient from white to black, starting at 0 degrees, and with the center of the gradient at 75% of the width and 25% of the height of the rectangle
///  - `c-(.5,.5)-45-#fff-#000` will draw a conical gradient from white to black, starting at 45 degrees, and with the center of the gradient at the center of the rectangle
/// </summary>
public static class Colors
{
    /// <summary>
    /// Parses a color string into an SKPaint with appropriate color or gradient.
    /// </summary>
    /// <param name="colorString">The color string to parse.</param>
    /// <param name="bounds">The bounds of the shape for gradient calculations.</param>
    /// <returns>The parsed SKPaint.</returns>
    public static SKPaint ParseColor(string? colorString, SKRect bounds)
    {
        var paint = new SKPaint
        {
            Style = SKPaintStyle.Fill,
            IsAntialias = true
        };

        if (string.IsNullOrEmpty(colorString))
        {
            paint.Color = SKColors.Transparent;
            return paint;
        }

        // Handle linear gradients (angle-color1-color2[...-colorN])
        if (IsLinearGradient(colorString))
        {
            paint.Shader = CreateLinearGradient(colorString, bounds);
            return paint;
        }

        // Handle radial gradients ((cx,cy[,sz])-color1-color2[...-colorN])
        if (IsRadialGradient(colorString))
        {
            paint.Shader = CreateRadialGradient(colorString, bounds);
            return paint;
        }

        // Handle conical gradients (c[-(cx,cy)][-angle]-color1-color2[...-colorN])
        if (IsConicalGradient(colorString))
        {
            paint.Shader = CreateConicalGradient(colorString, bounds);
            return paint;
        }

        // Handle solid colors
        paint.Color = ParseSolidColor(colorString);
        return paint;
    }

    /// <summary>
    /// Parses a color string into an SKColor (for backward compatibility).
    /// </summary>
    /// <param name="colorString">The color string to parse.</param>
    /// <returns>The parsed SKColor.</returns>
    public static SKColor ParseSolidColor(string? colorString)
    {
        if (string.IsNullOrEmpty(colorString))
            return SKColors.Transparent;

        // Handle hex colors
        if (colorString.StartsWith('#'))
        {
            return ParseHexColor(colorString);
        }

        // Handle named colors
        return ParseNamedColor(colorString);
    }

    /// <summary>
    /// Parses a number in a color string. Skin files always use '.' as the decimal separator,
    /// so the user's culture must not be used.
    /// </summary>
    private static bool TryParseNumber(string s, out float result) =>
        float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out result);

    /// <summary>
    /// Checks if the color string represents a linear gradient.
    /// </summary>
    /// <param name="colorString">The color string to check.</param>
    /// <returns>True if it's a linear gradient format.</returns>
    private static bool IsLinearGradient(string colorString)
    {
        // Linear gradient format: angle-color1-color2[...-colorN]
        var parts = colorString.Split('-');
        if (parts.Length < 3) return false;

        // First part should be a valid angle
        return TryParseNumber(parts[0], out _);
    }

    /// <summary>
    /// Creates a linear gradient shader from the color string.
    /// </summary>
    /// <param name="colorString">The linear gradient color string.</param>
    /// <param name="bounds">The bounds for gradient positioning.</param>
    /// <returns>The linear gradient shader.</returns>
    private static SKShader CreateLinearGradient(string colorString, SKRect bounds)
    {
        var parts = colorString.Split('-');
        var angle = float.Parse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture);
        
        // Parse colors
        var colors = new SKColor[parts.Length - 1];
        for (var i = 1; i < parts.Length; i++)
        {
            colors[i - 1] = ParseSolidColor(parts[i]);
        }

        // Calculate start and end points based on angle
        var (startPoint, endPoint) = CalculateGradientPoints(angle, bounds);

        return SKShader.CreateLinearGradient(
            startPoint,
            endPoint,
            colors,
            null, // Use equal distribution
            SKShaderTileMode.Clamp);
    }

    /// <summary>
    /// Checks if the color string represents a radial gradient.
    /// </summary>
    /// <param name="colorString">The color string to check.</param>
    /// <returns>True if it's a radial gradient format.</returns>
    private static bool IsRadialGradient(string colorString)
    {
        // Radial gradient format: (cx,cy[,sz])-color1-color2[...-colorN]
        return colorString.StartsWith('(') && colorString.Contains(")-");
    }

    /// <summary>
    /// Creates a radial gradient shader from the color string.
    /// </summary>
    /// <param name="colorString">The radial gradient color string.</param>
    /// <param name="bounds">The bounds for gradient positioning.</param>
    /// <returns>The radial gradient shader.</returns>
    private static SKShader CreateRadialGradient(string colorString, SKRect bounds)
    {
        // Split at the first occurrence of ")-"
        var splitIndex = colorString.IndexOf(")-", StringComparison.Ordinal);
        if (splitIndex == -1)
            throw new ArgumentException("Invalid radial gradient format");

        var coordinatesPart = colorString.Substring(1, splitIndex - 1); // Remove opening '('
        var colorsPart = colorString.Substring(splitIndex + 2); // Skip ")-"

        // Parse coordinates and size
        var coordParts = coordinatesPart.Split(',');
        if (coordParts.Length < 2 || coordParts.Length > 3)
            throw new ArgumentException("Invalid radial gradient coordinates format");

        if (!TryParseNumber(coordParts[0], out var cx) || !TryParseNumber(coordParts[1], out var cy))
            throw new ArgumentException("Invalid radial gradient coordinates");

        var sz = 1.0f; // Default size
        if (coordParts.Length == 3 && !TryParseNumber(coordParts[2], out sz))
            throw new ArgumentException("Invalid radial gradient size");

        // Parse colors
        var colorParts = colorsPart.Split('-');
        var colors = new SKColor[colorParts.Length];
        for (var i = 0; i < colorParts.Length; i++)
        {
            colors[i] = ParseSolidColor(colorParts[i]);
        }

        // Calculate center point and radius
        var centerX = bounds.Left + cx * bounds.Width;
        var centerY = bounds.Top + cy * bounds.Height;
        var center = new SKPoint(centerX, centerY);
        
        // Calculate radius based on size factor and bounds
        var maxDimension = Math.Max(bounds.Width, bounds.Height);
        var radius = sz * maxDimension / 2;

        return SKShader.CreateRadialGradient(
            center,
            radius,
            colors,
            null, // Use equal distribution
            SKShaderTileMode.Clamp);
    }

    /// <summary>
    /// Checks if the color string represents a conical gradient.
    /// </summary>
    /// <param name="colorString">The color string to check.</param>
    /// <returns>True if it's a conical gradient format.</returns>
    private static bool IsConicalGradient(string colorString)
    {
        // Conical gradient format: c[-(cx,cy)][-angle]-color1-color2[...-colorN]
        if (!colorString.StartsWith('c'))
            return false;
            
        // Must have at least c-color1-color2 format
        var parts = colorString.Split('-');
        return parts.Length >= 3;
    }

    /// <summary>
    /// Creates a conical gradient shader from the color string.
    /// </summary>
    /// <param name="colorString">The conical gradient color string.</param>
    /// <param name="bounds">The bounds for gradient positioning.</param>
    /// <returns>The conical gradient shader.</returns>
    private static SKShader CreateConicalGradient(string colorString, SKRect bounds)
    {
        // Remove the 'c' prefix
        var gradientString = colorString.Substring(1);
        
        // Default values
        var cx = 0.5f;
        var cy = 0.5f;
        var angle = 0f;
        string colorsPart;

        // Parse the format: [-(cx,cy)][-angle]-color1-color2[...-colorN]
        if (gradientString.StartsWith("-(", StringComparison.Ordinal) || gradientString.StartsWith('('))
        {
            // Has coordinates specified
            var startIndex = gradientString.StartsWith("-(", StringComparison.Ordinal) ? 2 : 1;
            var endIndex = gradientString.IndexOf(')', startIndex);
            if (endIndex == -1)
                throw new ArgumentException("Invalid conical gradient coordinates format");

            var coordinatesPart = gradientString.Substring(startIndex, endIndex - startIndex);
            var coordParts = coordinatesPart.Split(',');
            if (coordParts.Length != 2)
                throw new ArgumentException("Invalid conical gradient coordinates format");

            if (!TryParseNumber(coordParts[0], out cx) || !TryParseNumber(coordParts[1], out cy))
                throw new ArgumentException("Invalid conical gradient coordinates");

            // Remove coordinates part and continue parsing
            gradientString = gradientString.Substring(endIndex + 1);
        }

        // Check if there's an angle specified
        if (gradientString.StartsWith('-') && gradientString.Length > 1)
        {
            var nextDashIndex = gradientString.IndexOf('-', 1);
            if (nextDashIndex > 1)
            {
                var angleString = gradientString.Substring(1, nextDashIndex - 1);
                if (TryParseNumber(angleString, out angle))
                {
                    // Remove angle part
                    gradientString = gradientString.Substring(nextDashIndex);
                }
            }
        }

        // Remove leading dash if present
        if (gradientString.StartsWith('-'))
        {
            colorsPart = gradientString.Substring(1);
        }
        else
        {
            colorsPart = gradientString;
        }

        // Parse colors
        var colorParts = colorsPart.Split('-');
        if (colorParts.Length < 2)
            throw new ArgumentException("Conical gradient must have at least 2 colors");

        var colors = new SKColor[colorParts.Length];
        for (var i = 0; i < colorParts.Length; i++)
        {
            colors[i] = ParseSolidColor(colorParts[i]);
        }

        // Calculate center point
        var centerX = bounds.Left + cx * bounds.Width;
        var centerY = bounds.Top + cy * bounds.Height;
        var center = new SKPoint(centerX, centerY);

        // This is to keep compatibility with old system.drawing era skins
        angle += 270;
        // Convert angle to radians for matrix transformation
        var startAngleRadians = angle * Math.PI / 180.0f;
        
        // Create rotation matrix if angle is specified
        if (angle != 0)
        {
            var matrix = SKMatrix.CreateRotation((float)startAngleRadians, centerX, centerY);
            return SKShader.CreateSweepGradient(
                center,
                colors,
                null, // Use equal distribution
                matrix);
        }
        else
        {
            return SKShader.CreateSweepGradient(
                center,
                colors,
                null); // Use equal distribution
        }
    }

    /// <summary>
    /// Calculates the start and end points for a linear gradient based on angle and bounds.
    /// </summary>
    /// <param name="angle">The angle in degrees.</param>
    /// <param name="bounds">The bounds of the shape.</param>
    /// <returns>The start and end points.</returns>
    private static (SKPoint start, SKPoint end) CalculateGradientPoints(float angle, SKRect bounds)
    {
        var radians = angle * Math.PI / 180.0;
        var centerX = bounds.MidX;
        var centerY = bounds.MidY;
        
        // Calculate the maximum distance from center to edge
        var maxDistance = Math.Max(bounds.Width, bounds.Height) / 2;
        
        var dx = (float)(Math.Cos(radians) * maxDistance);
        var dy = (float)(Math.Sin(radians) * maxDistance);
        
        var startPoint = new SKPoint(centerX - dx, centerY - dy);
        var endPoint = new SKPoint(centerX + dx, centerY + dy);
        
        return (startPoint, endPoint);
    }

    /// <summary>
    /// Parses a hex color string into an SKColor.
    /// </summary>
    /// <param name="hex">The hex color string (e.g., "#ff0000" or "#f00").</param>
    /// <returns>The parsed SKColor.</returns>
    public static SKColor ParseHexColor(string hex)
    {
        hex = hex.TrimStart('#');

        // Handle short form (#rgb or #rgba)
        if (hex.Length == 3 || hex.Length == 4)
        {
            var expanded = "";
            foreach (var c in hex)
            {
                expanded += c.ToString() + c.ToString();
            }
            hex = expanded;
        }

        // Handle long form (#rrggbb or #rrggbbaa)
        if (hex.Length == 6)
        {
            hex += "ff"; // Add full alpha
        }

        if (hex.Length == 8 && uint.TryParse(hex, NumberStyles.HexNumber, null, out var colorValue))
        {
            var r = (byte)((colorValue >> 24) & 0xFF);
            var g = (byte)((colorValue >> 16) & 0xFF);
            var b = (byte)((colorValue >> 8) & 0xFF);
            var a = (byte)(colorValue & 0xFF);
            
            return new SKColor(r, g, b, a);
        }

        return SKColors.Transparent;
    }

    /// <summary>
    /// Parses a named color string into an SKColor.
    /// </summary>
    /// <param name="colorName">The named color (e.g., "red", "blue").</param>
    /// <returns>The parsed SKColor.</returns>
    public static SKColor ParseNamedColor(string colorName)
    {
        return colorName.ToLowerInvariant() switch
        {
            "transparent" => SKColors.Transparent,
            "black" => SKColors.Black,
            "white" => SKColors.White,
            "red" => SKColors.Red,
            "green" => SKColors.Green,
            "blue" => SKColors.Blue,
            "yellow" => SKColors.Yellow,
            "cyan" => SKColors.Cyan,
            "magenta" => SKColors.Magenta,
            "gray" or "grey" => SKColors.Gray,
            "darkgray" or "darkgrey" => SKColors.DarkGray,
            "lightgray" or "lightgrey" => SKColors.LightGray,
            "orange" => SKColors.Orange,
            "purple" => SKColors.Purple,
            "brown" => SKColors.Brown,
            "pink" => SKColors.Pink,
            "lime" => SKColors.Lime,
            "navy" => SKColors.Navy,
            "maroon" => SKColors.Maroon,
            "olive" => SKColors.Olive,
            "silver" => SKColors.Silver,
            "teal" => SKColors.Teal,
            _ => SKColors.Transparent
        };
    }
}
