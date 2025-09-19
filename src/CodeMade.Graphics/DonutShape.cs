using SkiaSharp;

namespace CodeMade.Graphics;

/// <summary>
/// A donut shape: a circle shape with an inner circle blanked out.
/// </summary>
/// <inheritdoc cref="CircleShape" />
/// <example>
/// {
/// 	"$type": "DonutShape",
/// 	"Position": {
/// 		"X": 52,
/// 		"Y": 52
/// 	},
/// 	"Radius": 49,
/// 	"Color": "30-#bbb-#777",
/// 	"InnerRadius": 46
/// }
/// </example>
public class DonutShape : IShape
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
    /// Inner radius of the donut. Must be smaller than the radius.
    /// </summary>
    public double InnerRadius { get; set; }

    /// <summary>
    /// Circle color. Can be a solid color or a gradient.
    /// </summary>
    public string Color { get; set; } = "black";

    /// <summary>
    /// Initializes a new instance of the DonutShape class.
    /// </summary>
    public DonutShape()
    {
    }

    /// <summary>
    /// Initializes a new instance of the DonutShape class with the specified position and radii.
    /// </summary>
    /// <param name="position">The center position of the donut.</param>
    /// <param name="radius">The outer radius of the donut.</param>
    /// <param name="innerRadius">The inner radius of the donut.</param>
    public DonutShape(Vertex position, double radius, double innerRadius)
    {
        Position = position;
        Radius = radius;
        InnerRadius = innerRadius;
    }

    /// <summary>
    /// Initializes a new instance of the DonutShape class with the specified coordinates and radii.
    /// </summary>
    /// <param name="x">X coordinate of the center.</param>
    /// <param name="y">Y coordinate of the center.</param>
    /// <param name="radius">The outer radius of the donut.</param>
    /// <param name="innerRadius">The inner radius of the donut.</param>
    public DonutShape(double x, double y, double radius, double innerRadius)
    {
        Position = new Vertex(x, y);
        Radius = radius;
        InnerRadius = innerRadius;
    }

    /// <summary>
    /// Draws the donut on the specified canvas.
    /// </summary>
    /// <param name="canvas">The canvas to draw on.</param>
    public void Draw(SKCanvas canvas)
    {
        if (Radius <= 0 || InnerRadius < 0 || InnerRadius >= Radius)
            return;

        var center = new SKPoint((float)Position.X, (float)Position.Y);
        var rect = new SKRect(center.X - (float)Radius, center.Y - (float)Radius, 
                             center.X + (float)Radius, center.Y + (float)Radius);

        using var paint = Colors.ParseColor(Color, rect);
        paint.Style = SKPaintStyle.Fill;
        paint.IsAntialias = true;

        // Create a path for the donut shape
        using var path = new SKPath();
        path.AddCircle(center.X, center.Y, (float)Radius);
        path.AddCircle(center.X, center.Y, (float)InnerRadius, SKPathDirection.CounterClockwise);
        path.FillType = SKPathFillType.EvenOdd;

        canvas.DrawPath(path, paint);
    }

    /// <summary>
    /// Gets the bounding rectangle of the shape.
    /// </summary>
    public SKRect Bounds => new SKRect((float)(Position.X - Radius), (float)(Position.Y - Radius), 
                                      (float)(Position.X + Radius), (float)(Position.Y + Radius));
}
