using System.Globalization;
using SkiaSharp;

namespace CodeMade.Graphics.Tests;

/// <summary>
/// Numbers in color strings always use '.' as the decimal separator, whatever the user's locale.
/// </summary>
[TestFixture]
public class ColorCultureTests
{
    private static readonly SKRect Bounds = new(0, 0, 100, 100);

    [Test]
    public void ParseColor_WithFractionalNumbers_RendersTheSameInEveryCulture(
        [Values("it-IT", "de-DE", "fr-FR", "en-US")] string cultureName,
        [Values(
            "22.5-red-blue",
            "(0.25,0.75)-red-blue",
            "(0.25,0.75,1.5)-red-blue",
            "c-(.75,.25)-red-blue",
            "c-(.5,.5)-22.5-red-green-blue")] string colorString)
    {
        var expected = Render(colorString, CultureInfo.InvariantCulture);

        var actual = Render(colorString, new CultureInfo(cultureName));

        Assert.That(actual, Is.EqualTo(expected));
    }

    private static byte[] Render(string colorString, CultureInfo culture)
    {
        var previousCulture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = culture;
        try
        {
            using var bitmap = new SKBitmap((int)Bounds.Width, (int)Bounds.Height);
            using var canvas = new SKCanvas(bitmap);
            using var paint = Colors.ParseColor(colorString, Bounds);
            canvas.DrawRect(Bounds, paint);
            return bitmap.Bytes;
        }
        finally
        {
            CultureInfo.CurrentCulture = previousCulture;
        }
    }
}
