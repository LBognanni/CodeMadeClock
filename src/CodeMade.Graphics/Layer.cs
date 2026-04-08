using System.Text.Json.Serialization;
using CodeMade.Graphics.Timed;
using CodeMade.Graphics.Timed.TimedLayers;
using CodeMade.Graphics.Timed.TimedText;
using SkiaSharp;

namespace CodeMade.Graphics;

/// <summary>
/// Represents the base container of Shapes.
/// Because a Layer is also a Shape, layers can contain other layers.
/// </summary>
/// <example>
/// {
///     "$type": "Layer",
///     "Rotate": 45.2,
///     "Offset": {
///         "X": 30,
///         "Y": 0
///     },
///     "Shapes": [
///         // ... shapes ...
///     ]
/// }
/// </example>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(Layer), "Layer")]
[JsonDerivedType(typeof(SolidLayer), "SolidLayer")]
[JsonDerivedType(typeof(GaussianBlurLayer), "GaussianBlurLayer")]
[JsonDerivedType(typeof(RotateRepeatLayer), "RotateRepeatLayer")]
[JsonDerivedType(typeof(HoursLayer), "HoursLayer")]
[JsonDerivedType(typeof(MinutesLayer), "MinutesLayer")]
[JsonDerivedType(typeof(SecondsLayer), "SecondsLayer")]
[JsonDerivedType(typeof(NumbersLayer), "NumbersLayer")]
[JsonDerivedType(typeof(BlinkLayer), "BlinkLayer")]
[JsonDerivedType(typeof(HourText), "HourText")]
[JsonDerivedType(typeof(MinuteText), "MinuteText")]
[JsonDerivedType(typeof(SecondText), "SecondText")]
public class Layer : IShape
{
    private static int _counter = 0;

    [JsonIgnore]
    public int Id { get; private set; } = Interlocked.Increment(ref _counter);
    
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
    /// <see cref="Canvas"/>
    public Vertex Offset { get; set; } = new Vertex();

    /// <summary>
    /// Draws the layer and all its contained shapes on the specified canvas.
    /// </summary>
    /// <param name="canvas">The canvas to draw on.</param>
    public virtual void Draw(SKCanvas canvas)
    {
        BeforeTransform(canvas);

        ApplyTransform(canvas);

        BeforeRenderShapes(canvas);

        RenderShapes(canvas);

        AfterRenderShapes(canvas);

        ResetTransform(canvas);

        AfterResetTransform(canvas);
    }

    protected virtual void AfterResetTransform(SKCanvas canvas)
    {
    }

    protected virtual void ResetTransform(SKCanvas canvas)
    {
        canvas.Restore();
    }

    protected virtual void AfterRenderShapes(SKCanvas canvas)
    {
    }

    protected virtual void RenderShapes(SKCanvas canvas)
    {
        // Draw all shapes in this layer
        foreach (var shape in Shapes)
        {
            shape.Draw(canvas);
        }
    }

    protected virtual void BeforeRenderShapes(SKCanvas canvas)
    {
    }

    protected virtual void ApplyTransform(SKCanvas canvas)
    {
        // Apply offset transformation
        canvas.Translate((float)Offset.X, (float)Offset.Y);

        // Apply rotation transformation
        if (Rotate != 0)
        {
            canvas.RotateDegrees((float)Rotate);
        }
    }

    protected virtual void BeforeTransform(SKCanvas canvas)
    {
        canvas.Save();
    }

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

    public virtual Layer Copy() 
        => new Layer
        {
            Offset = Offset,
            Rotate = Rotate,
            Id = Id
        };
}
