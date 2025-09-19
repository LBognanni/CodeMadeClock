using SkiaSharp;

namespace CodeMade.Graphics;

/// <summary>
/// A rectangle shape that can be drawn on a canvas.
/// </summary>
/// <example>
/// {
///     "$type": "RectangleShape",
///     "Left": -1.5,
///     "Top": -60,
///     "Width": 3,
///     "Height": 11,
///     "Color": "#0008"
/// }
/// </example>
public class RectangleShape : IShape
{
    /// <summary>
    /// X coordinate of the leftmost side.
    /// </summary>
    public double Left { get; set; }

    /// <summary>
    /// Y coordinate of the top side.
    /// </summary>
    public double Top { get; set; }

    /// <summary>
    /// Width of the rectangle.
    /// </summary>
    public double Width { get; set; }

    /// <summary>
    /// Height of the rectangle.
    /// </summary>
    public double Height { get; set; }

    /// <summary>
    /// Fill color.
    /// </summary>
    /// <see cref="Colors"/>
    public string Color { get; set; } = "black";

    /// <summary>
    /// True to enable anti-aliasing on this rectangle. Set this to true if the rectangle is going to be rotated.
    /// </summary>
    public bool Smooth { get; set; }

    /// <summary>
    /// The radius of the corners of the rectangle. If set to 0, the rectangle will have sharp corners.
    /// If set to a value greater than 0, the rectangle will have rounded corners, and the "Smooth" option will also implicitly be true.
    /// </summary>
    public double CornerRadius { get; set; }

    /// <summary>
    /// Initializes a new instance of the RectangleShape class.
    /// </summary>
    public RectangleShape()
    {
    }

    /// <summary>
    /// Initializes a new instance of the RectangleShape class with the specified dimensions.
    /// </summary>
    /// <param name="left">X coordinate of the leftmost side.</param>
    /// <param name="top">Y coordinate of the top side.</param>
    /// <param name="width">Width of the rectangle.</param>
    /// <param name="height">Height of the rectangle.</param>
    public RectangleShape(double left, double top, double width, double height)
    {
        Left = left;
        Top = top;
        Width = width;
        Height = height;
    }

    /// <summary>
    /// Draws the rectangle on the specified canvas.
    /// </summary>
    /// <param name="canvas">The canvas to draw on.</param>
    public virtual void Draw(SKCanvas canvas)
    {
        if (Width <= 0 || Height <= 0)
            return;

        var rect = new SKRect((float)Left, (float)Top, (float)(Left + Width), (float)(Top + Height));

        using var paint = Colors.ParseColor(Color, rect);
        paint.Style = SKPaintStyle.Fill;
        paint.IsAntialias = Smooth || CornerRadius > 0;

        if (CornerRadius > 0)
        {
            // Draw rounded rectangle
            canvas.DrawRoundRect(rect, (float)CornerRadius, (float)CornerRadius, paint);
        }
        else
        {
            // Draw regular rectangle
            canvas.DrawRect(rect, paint);
        }
    }

    /// <summary>
    /// Gets the bounding rectangle of the shape.
    /// </summary>
    public SKRect Bounds => new SKRect((float)Left, (float)Top, (float)(Left + Width), (float)(Top + Height));
}
