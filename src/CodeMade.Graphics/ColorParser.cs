using SkiaSharp;
using System;
using System.Globalization;

namespace CodeMade.Graphics;

/// <summary>
/// Provides static methods for parsing color strings into SKPaint objects.
/// </summary>
public static class ColorParser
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
        if (colorString.StartsWith("#"))
        {
            return ParseHexColor(colorString);
        }

        // Handle named colors
        return ParseNamedColor(colorString);
    }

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
        return float.TryParse(parts[0], out _);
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
        var angle = float.Parse(parts[0]);
        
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
        return colorString.StartsWith("(") && colorString.Contains(")-");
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
        var splitIndex = colorString.IndexOf(")-");
        if (splitIndex == -1)
            throw new ArgumentException("Invalid radial gradient format");

        var coordinatesPart = colorString.Substring(1, splitIndex - 1); // Remove opening '('
        var colorsPart = colorString.Substring(splitIndex + 2); // Skip ")-"

        // Parse coordinates and size
        var coordParts = coordinatesPart.Split(',');
        if (coordParts.Length < 2 || coordParts.Length > 3)
            throw new ArgumentException("Invalid radial gradient coordinates format");

        if (!float.TryParse(coordParts[0], out var cx) || !float.TryParse(coordParts[1], out var cy))
            throw new ArgumentException("Invalid radial gradient coordinates");

        var sz = 1.0f; // Default size
        if (coordParts.Length == 3 && !float.TryParse(coordParts[2], out sz))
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
