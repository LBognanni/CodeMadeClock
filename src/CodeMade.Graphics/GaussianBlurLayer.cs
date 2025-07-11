using SkiaSharp;

namespace CodeMade.Graphics;

/// <summary>
/// A gaussian blur layer. Anything contained in this layer will be blurred.
/// </summary>
public class GaussianBlurLayer : Layer
{
    /// <summary>
    /// The blur radius.
    /// </summary>
    public double BlurRadius { get; set; } = 0.0;

    /// <summary>
    /// Draws the layer and all its contained shapes on the specified canvas,
    /// applying gaussian blur to the content.
    /// </summary>
    /// <param name="canvas">The canvas to draw on.</param>
    public override void Draw(SKCanvas canvas)
    {
        if (BlurRadius <= 0 || !Shapes.Any())
        {
            // No blur needed or no shapes to draw
            base.Draw(canvas);
            return;
        }

        // Create a blur filter
        using var blurFilter = SKImageFilter.CreateBlur((float)BlurRadius, (float)BlurRadius);
        using var paint = new SKPaint
        {
            ImageFilter = blurFilter
        };

        // Calculate bounds for the layer content
        var layerBounds = GetUnTransformedBounds();
        if (layerBounds.IsEmpty)
        {
            return;
        }

        // Expand bounds to account for blur radius
        var blurExpansion = (float)(BlurRadius * 3); // Blur typically extends ~3x radius
        layerBounds.Inflate(blurExpansion, blurExpansion);

        // Create a surface for the layer content
        var imageInfo = new SKImageInfo(
            (int)Math.Ceiling(layerBounds.Width),
            (int)Math.Ceiling(layerBounds.Height),
            SKColorType.Rgba8888,
            SKAlphaType.Premul);

        using var surface = SKSurface.Create(imageInfo);
        if (surface?.Canvas == null)
        {
            // Fallback to base draw if surface creation fails
            base.Draw(canvas);
            return;
        }

        var layerCanvas = surface.Canvas;
        layerCanvas.Clear(SKColors.Transparent);

        // Translate to account for the bounds offset
        layerCanvas.Translate(-layerBounds.Left, -layerBounds.Top);

        // Draw all shapes in this layer to the temporary surface
        foreach (var shape in Shapes)
        {
            shape.Draw(layerCanvas);
        }

        // Apply the layer transformations and draw the blurred content
        canvas.Save();

        // Apply offset transformation
        canvas.Translate((float)Offset.X, (float)Offset.Y);

        // Apply rotation transformation
        if (Rotate != 0)
        {
            canvas.RotateDegrees((float)Rotate);
        }

        // Draw the surface with blur applied
        using var image = surface.Snapshot();
        canvas.DrawImage(image, layerBounds.Left, layerBounds.Top, paint);

        canvas.Restore();
    }

    /// <summary>
    /// Gets the bounding rectangle of the layer content without transformations.
    /// </summary>
    /// <returns>The untransformed bounds of all shapes in the layer.</returns>
    private SKRect GetUnTransformedBounds()
    {
        if (!Shapes.Any())
            return SKRect.Empty;

        var bounds = Shapes.First().Bounds;
        foreach (var shape in Shapes.Skip(1))
        {
            bounds = SKRect.Union(bounds, shape.Bounds);
        }

        return bounds;
    }

    /// <summary>
    /// Gets the bounding rectangle of the layer, including blur expansion.
    /// </summary>
    public override SKRect Bounds
    {
        get
        {
            var bounds = base.Bounds;
            
            if (BlurRadius > 0 && !bounds.IsEmpty)
            {
                // Expand bounds to account for blur radius
                var blurExpansion = (float)(BlurRadius * 3);
                bounds.Inflate(blurExpansion, blurExpansion);
            }

            return bounds;
        }
    }
}
