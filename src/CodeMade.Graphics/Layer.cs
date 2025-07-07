using SkiaSharp;

namespace CodeMade.Graphics;

/// <summary>
/// Represents the base container of Shapes.
/// Because a Layer is also a Shape, layers can contain other layers.
/// </summary>
public class Layer : IShape
{
    /// <summary>
    /// A list of all the shapes contained in this layer.
    /// </summary>
    public IList<IShape> Shapes { get; set; } = new List<IShape>();

    /// <summary>
    /// Layer rotation, in degrees.
    /// </summary>
    public double Rotate { get; set; }

    /// <summary>
    /// Layer offset in Canvas Units.
    /// </summary>
    public Vertex Offset { get; set; } = new Vertex();

    /// <summary>
    /// Draws the layer and all its contained shapes on the specified canvas.
    /// </summary>
    /// <param name="canvas">The canvas to draw on.</param>
    public virtual void Draw(SKCanvas canvas)
    {
        canvas.Save();

        // Apply offset transformation
        canvas.Translate((float)Offset.X, (float)Offset.Y);

        // Apply rotation transformation
        if (Rotate != 0)
        {
            canvas.RotateDegrees((float)Rotate);
        }

        // Draw all shapes in this layer
        foreach (var shape in Shapes)
        {
            shape.Draw(canvas);
        }

        canvas.Restore();
    }

    /// <summary>
    /// Gets the bounding rectangle of the layer.
    /// </summary>
    public virtual SKRect Bounds
    {
        get
        {
            if (!Shapes.Any())
                return SKRect.Empty;

            var bounds = Shapes.First().Bounds;
            foreach (var shape in Shapes.Skip(1))
            {
                bounds = SKRect.Union(bounds, shape.Bounds);
            }

            // Apply transformations to bounds
            if (Rotate != 0 || Offset.X != 0 || Offset.Y != 0)
            {
                var matrix = SKMatrix.CreateIdentity();
                matrix = matrix.PostConcat(SKMatrix.CreateTranslation((float)Offset.X, (float)Offset.Y));
                if (Rotate != 0)
                {
                    matrix = matrix.PostConcat(SKMatrix.CreateRotationDegrees((float)Rotate));
                }
                bounds = matrix.MapRect(bounds);
            }

            return bounds;
        }
    }
}
