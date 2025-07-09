using SkiaSharp;

namespace CodeMade.Graphics;

/// <summary>
/// Provides static methods for parsing color strings into SKColor objects.
/// </summary>
public static class ColorParser
{
    /// <summary>
    /// Parses a color string into an SKColor.
    /// </summary>
    /// <param name="colorString">The color string to parse.</param>
    /// <returns>The parsed SKColor.</returns>
    public static SKColor ParseColor(string? colorString)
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

        if (hex.Length == 8 && uint.TryParse(hex, System.Globalization.NumberStyles.HexNumber, null, out var colorValue))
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
