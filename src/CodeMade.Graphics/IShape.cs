using SkiaSharp;

namespace CodeMade.Graphics;

/// <summary>
/// Represents a shape that can be drawn on a canvas.
/// </summary>
public interface IShape
{
    /// <summary>
    /// Draws the shape on the specified canvas.
    /// </summary>
    /// <param name="canvas">The canvas to draw on.</param>
    void Draw(SKCanvas canvas);
    
    /// <summary>
    /// Gets the bounding rectangle of the shape.
    /// </summary>
    SKRect Bounds { get; }
}
