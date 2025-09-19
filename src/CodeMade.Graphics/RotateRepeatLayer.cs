using SkiaSharp;

namespace CodeMade.Graphics;

/// <summary>
/// A layer whose contents will get drawn rotated at various angles.
/// 
/// It's especially useful for repeating hour and minute ticks on a clock face.
/// 
/// For example, you could have a rectangle at (-1, -20) with size(2, 10), when setting 
/// the value of RepeatCount to 12 and the value of RepeatRotate to 30 you will have drawn the hour ticks on a clock.
/// This is because the rectangle will be drawn 12 times, each time rotated by 30 degrees more than the previous.
/// </summary>
/// <example>
/// {
///     "$type": "RotateRepeatLayer",
///     "Shapes": [
///         {
///             "$type": "Shape",
///             "Color": "#aefe",
///             "Path": "0,-42 1.5,-40 0,-35 -1.5,-40"
///         }
///     ],
///     "Offset": {
///         "X": 49,
///         "Y": 49
///     },
///     "RepeatRotate": 30,
///     "RepeatCount": 12
/// }
/// </example>
/// <inheritdoc cref="Layer"/>
public class RotateRepeatLayer : Layer
{
    /// <summary>
    /// Number of times the content will be repeated.
    /// </summary>
    public int RepeatCount { get; set; } = 1;

    /// <summary>
    /// The angle(deg) at which to repeat the contents.
    /// </summary>
    public double RepeatRotate { get; set; } = 0;

    /// <summary>
    /// The angle(deg) at which to start repeating the contents.
    /// </summary>
    public double Start { get; set; } = 0;

    /// <summary>
    /// Draws the layer and all its contained shapes on the specified canvas,
    /// repeating the content at different rotation angles.
    /// </summary>
    /// <param name="canvas">The canvas to draw on.</param>
    public override void Draw(SKCanvas canvas)
    {
        canvas.Save();

        // Apply offset transformation
        canvas.Translate((float)Offset.X, (float)Offset.Y);

        // Apply base rotation transformation
        if (Rotate != 0)
        {
            canvas.RotateDegrees((float)Rotate);
        }

        // Draw the shapes RepeatCount times, each time with additional rotation
        for (int i = 0; i < RepeatCount; i++)
        {
            canvas.Save();

            // Apply the repeat rotation for this iteration
            var currentRotation = Start + (i * RepeatRotate);
            if (currentRotation != 0)
            {
                canvas.RotateDegrees((float)currentRotation);
            }

            // Draw all shapes in this layer
            foreach (var shape in Shapes)
            {
                shape.Draw(canvas);
            }

            canvas.Restore();
        }

        canvas.Restore();
    }

    /// <summary>
    /// Gets the bounding rectangle of the layer, considering all repeated rotations.
    /// </summary>
    public override SKRect Bounds
    {
        get
        {
            if (!Shapes.Any() || RepeatCount <= 0)
                return SKRect.Empty;

            // Calculate bounds for each repeated instance
            var allBounds = new List<SKRect>();

            for (int i = 0; i < RepeatCount; i++)
            {
                var currentRotation = Start + (i * RepeatRotate);
                var totalRotation = Rotate + currentRotation;

                foreach (var shape in Shapes)
                {
                    var shapeBounds = shape.Bounds;

                    // Apply transformations to bounds
                    if (totalRotation != 0 || Offset.X != 0 || Offset.Y != 0)
                    {
                        var matrix = SKMatrix.CreateIdentity();
                        matrix = matrix.PostConcat(SKMatrix.CreateTranslation((float)Offset.X, (float)Offset.Y));
                        if (totalRotation != 0)
                        {
                            matrix = matrix.PostConcat(SKMatrix.CreateRotationDegrees((float)totalRotation));
                        }
                        shapeBounds = matrix.MapRect(shapeBounds);
                    }

                    allBounds.Add(shapeBounds);
                }
            }

            // Union all bounds
            if (!allBounds.Any())
                return SKRect.Empty;

            var result = allBounds.First();
            foreach (var bounds in allBounds.Skip(1))
            {
                result = SKRect.Union(result, bounds);
            }

            return result;
        }
    }
}
