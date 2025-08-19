using SkiaSharp;

namespace CodeMade.Graphics;

/// <summary>
/// A circle shape that can be drawn on a canvas.
/// </summary>
public class CircleShape : IShape
{
    /// <summary>
    /// Represents the center of the circle.
    /// </summary>
    public Vertex Position { get; set; } = new();

    /// <summary>
    /// Circle radius.
    /// </summary>
    public double Radius { get; set; }

    /// <summary>
    /// Circle color. Can be a solid color or a gradient.
    /// </summary>
    public string Color { get; set; } = "black";

    /// <summary>
    /// Initializes a new instance of the CircleShape class.
    /// </summary>
    public CircleShape()
    {
    }

    /// <summary>
    /// Initializes a new instance of the CircleShape class with the specified position and radius.
    /// </summary>
    /// <param name="position">The center position of the circle.</param>
    /// <param name="radius">The radius of the circle.</param>
    public CircleShape(Vertex position, double radius)
    {
        Position = position;
        Radius = radius;
    }

    /// <summary>
    /// Initializes a new instance of the CircleShape class with the specified coordinates and radius.
    /// </summary>
    /// <param name="x">X coordinate of the center.</param>
    /// <param name="y">Y coordinate of the center.</param>
    /// <param name="radius">The radius of the circle.</param>
    public CircleShape(double x, double y, double radius)
    {
        Position = new Vertex(x, y);
        Radius = radius;
    }

    /// <summary>
    /// Draws the circle on the specified canvas.
    /// </summary>
    /// <param name="canvas">The canvas to draw on.</param>
    public virtual void Draw(SKCanvas canvas)
    {
        if (Radius <= 0)
            return;

        var center = new SKPoint((float)Position.X, (float)Position.Y);
        var rect = new SKRect(center.X - (float)Radius, center.Y - (float)Radius, 
                             center.X + (float)Radius, center.Y + (float)Radius);

        using var paint = ColorParser.ParseColor(Color, rect);
        paint.Style = SKPaintStyle.Fill;
        paint.IsAntialias = true;

        canvas.DrawCircle(center, (float)Radius, paint);
    }

    /// <summary>
    /// Gets the bounding rectangle of the shape.
    /// </summary>
    public SKRect Bounds => new SKRect((float)(Position.X - Radius), (float)(Position.Y - Radius), 
                                      (float)(Position.X + Radius), (float)(Position.Y + Radius));
}
