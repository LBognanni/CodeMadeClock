using SkiaSharp;

namespace CodeMade.Graphics;

/// <summary>
/// A layer that is filled with a solid color.
/// This is the same as a normal Layer, but it is filled with one color instead of being transparent.
/// </summary>
public class SolidLayer : Layer
{
    private string _backgroundColor = "transparent";

    /// <summary>
    /// A color name or string. Cannot be a gradient.
    /// </summary>
    public string BackgroundColor
    {
        get => _backgroundColor;
        set => _backgroundColor = value ?? "transparent";
    }

    /// <summary>
    /// Initializes a new instance of the SolidLayer class.
    /// </summary>
    public SolidLayer()
    {
    }

    /// <summary>
    /// Initializes a new instance of the SolidLayer class with the specified background color.
    /// </summary>
    /// <param name="backgroundColor">The background color.</param>
    public SolidLayer(string backgroundColor)
    {
        BackgroundColor = backgroundColor;
    }

    /// <summary>
    /// Draws the layer with a solid background color and all its contained shapes on the specified canvas.
    /// </summary>
    /// <param name="canvas">The canvas to draw on.</param>
    public override void Draw(SKCanvas canvas)
    {
        canvas.Save();

        // Apply offset transformation
        canvas.Translate((float)Offset.X, (float)Offset.Y);

        // Apply rotation transformation
        if (Rotate != 0)
        {
            canvas.RotateDegrees((float)Rotate);
        }

        // Draw background color if specified
        if (!string.IsNullOrEmpty(BackgroundColor) && BackgroundColor != "transparent")
        {
            var color = ColorParser.ParseColor(BackgroundColor);
            using var paint = new SKPaint
            {
                Color = color,
                Style = SKPaintStyle.Fill
            };
            
            // Fill the entire canvas with the background color
            canvas.DrawPaint(paint);
        }

        // Draw all shapes in this layer
        foreach (var shape in Shapes)
        {
            shape.Draw(canvas);
        }

        canvas.Restore();
    }
}
