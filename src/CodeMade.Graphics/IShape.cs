using SkiaSharp;

namespace CodeMade.Graphics;

public interface IShape
{
    /// <summary>
    /// Draws the shape on the specified canvas.
    /// </summary>
    /// <param name="canvas">The canvas to draw on.</param>
    void Draw(SKCanvas canvas);

    SKRect Bounds { get; }
}
