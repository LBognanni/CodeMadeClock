using SkiaSharp;

namespace CodeMade.Graphics;

/// <summary>
/// This is the starting block of any rendered image. It contains one or more layers, which in turn contain various shapes
/// that make up the final image.
/// </summary>
public class Canvas
{
    /// <summary>
    /// Suggested output width.
    /// Should be an integer value greater than zero.
    /// </summary>
    public int Width { get; set; }

    /// <summary>
    /// Suggested output height.
    /// Should be an integer value greater than zero.
    /// </summary>
    public int Height { get; set; }

    /// <summary>
    /// A collection of layers that make up the image.
    /// </summary>
    public IList<Layer> Layers { get; set; } = new List<Layer>();

    /// <summary>
    /// Initializes a new instance of the Canvas class.
    /// </summary>
    public Canvas()
    {
    }

    /// <summary>
    /// Initializes a new instance of the Canvas class with the specified dimensions.
    /// </summary>
    /// <param name="width">The suggested output width.</param>
    /// <param name="height">The suggested output height.</param>
    public Canvas(int width, int height)
    {
        Width = width;
        Height = height;
    }

    /// <summary>
    /// Draws the canvas and all its layers to the specified canvas with scaling.
    /// </summary>
    /// <param name="canvas">The SkiaSharp canvas to draw on.</param>
    /// <param name="finalImageWidth">The final image width to render at.</param>
    /// <param name="finalImageHeight">The final image height to render at. If not specified, it will be calculated to maintain aspect ratio.</param>
    public void Draw(SKCanvas canvas, int finalImageWidth, int? finalImageHeight = null)
    {
        if (Width <= 0 || Height <= 0)
            throw new InvalidOperationException("Canvas Width and Height must be greater than zero.");

        // Calculate the final image height if not provided (maintain aspect ratio)
        var actualFinalImageHeight = finalImageHeight ?? (int)(finalImageWidth * (double)Height / Width);

        // Calculate scale factors
        var scaleX = (float)finalImageWidth / Width;
        var scaleY = (float)actualFinalImageHeight / Height;

        canvas.Save();

        // Apply scaling transformation
        canvas.Scale(scaleX, scaleY);

        // Draw all layers
        foreach (var layer in Layers)
        {
            layer.Draw(canvas);
        }

        canvas.Restore();
    }

    /// <summary>
    /// Creates an SKBitmap with the rendered canvas content.
    /// </summary>
    /// <param name="finalImageWidth">The final image width to render at.</param>
    /// <param name="finalImageHeight">The final image height to render at. If not specified, it will be calculated to maintain aspect ratio.</param>
    /// <returns>An SKBitmap containing the rendered image.</returns>
    public SKBitmap CreateBitmap(int finalImageWidth, int? finalImageHeight = null)
    {
        var actualFinalImageHeight = finalImageHeight ?? (int)(finalImageWidth * (double)Height / Width);
        
        var bitmap = new SKBitmap(finalImageWidth, actualFinalImageHeight);
        using var canvas = new SKCanvas(bitmap);
        
        // Clear the canvas with transparent background
        canvas.Clear(SKColors.Transparent);
        
        Draw(canvas, finalImageWidth, finalImageHeight);
        
        return bitmap;
    }

    /// <summary>
    /// Gets the bounding rectangle of the canvas in canvas units.
    /// </summary>
    public SKRect Bounds => new SKRect(0, 0, Width, Height);

    /// <summary>
    /// Calculates the scale factor for a given final image width.
    /// </summary>
    /// <param name="finalImageWidth">The final image width.</param>
    /// <returns>The scale factor.</returns>
    public float GetScaleFactor(int finalImageWidth)
    {
        if (Width <= 0)
            throw new InvalidOperationException("Canvas Width must be greater than zero.");
            
        return (float)finalImageWidth / Width;
    }
}
