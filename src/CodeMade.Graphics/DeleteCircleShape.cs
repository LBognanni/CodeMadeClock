using SkiaSharp;

namespace CodeMade.Graphics;

/// <summary>
/// A circle shape that deletes/clears the circular area on the canvas.
/// </summary>
public class DeleteCircleShape : CircleShape
{
    /// <summary>
    /// Initializes a new instance of the DeleteCircleShape class.
    /// </summary>
    public DeleteCircleShape()
    {
    }

    /// <summary>
    /// Initializes a new instance of the DeleteCircleShape class with the specified position and radius.
    /// </summary>
    /// <param name="position">The center position of the circle.</param>
    /// <param name="radius">The radius of the circle.</param>
    public DeleteCircleShape(Vertex position, double radius) : base(position, radius)
    {
    }

    /// <summary>
    /// Initializes a new instance of the DeleteCircleShape class with the specified coordinates and radius.
    /// </summary>
    /// <param name="x">X coordinate of the center.</param>
    /// <param name="y">Y coordinate of the center.</param>
    /// <param name="radius">The radius of the circle.</param>
    public DeleteCircleShape(double x, double y, double radius) : base(x, y, radius)
    {
    }

    /// <summary>
    /// Draws the delete circle on the specified canvas by clearing the circular area.
    /// </summary>
    /// <param name="canvas">The canvas to draw on.</param>
    public override void Draw(SKCanvas canvas)
    {
        if (Radius <= 0)
            return;

        var center = new SKPoint((float)Position.X, (float)Position.Y);

        using var path = new SKPath();
        path.AddCircle(center.X, center.Y, (float)Radius);

        canvas.Save();
        canvas.ClipPath(path, SKClipOperation.Intersect, antialias: true);
        canvas.Clear(SKColors.Transparent);
        canvas.Restore();
    }
}
