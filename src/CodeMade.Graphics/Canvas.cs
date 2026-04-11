using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using CodeMade.Graphics.Serialization;
using SkiaSharp;

namespace CodeMade.Graphics;

/// <summary>
/// This is the starting block of any rendered image. It contains one or more layers, which in turn contain various shapes
/// that make up the final image.
/// 
/// Most importantly, it defines the Width and Height properties, which represent the Canvas Units that are used everywhere else. 
/// Canvas Units don't necessarily match with pixels because skins can be rendered at any size.
/// 
/// There is no need to specify $type because Canvas is only to be used as the root element.
/// </summary>
/// <example>
/// {
///     "Width": 101,
///     "Height": 101,
///     "Layers": [
///        // ... layers ...
///     ]
/// }
/// </example>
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
    /// <see cref="Layer" />
    /// <see cref="SolidLayer"/>
    /// <see cref="GaussianBlurLayer"/>
    /// <see cref="RotateRepeatLayer"/>
    public List<Layer> Layers { get; set; } = new List<Layer>();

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
    /// Draws the canvas and all its layers, creating and returning a bitmap with the rendered content.
    /// </summary>
    /// <param name="finalImageWidth">The final image width to render at.</param>
    /// <returns>An SKBitmap containing the rendered image.</returns>
    public virtual SKBitmap Draw(int finalImageWidth)
    {
        if (Width <= 0 || Height <= 0)
            throw new InvalidOperationException("Canvas Width and Height must be greater than zero.");

        // Calculate the final image height (maintain aspect ratio)
        var finalImageHeight = (int)(finalImageWidth * (double)Height / Width);

        // Create bitmap and canvas
        var bitmap = new SKBitmap(finalImageWidth, finalImageHeight);
        using var canvas = new SKCanvas(bitmap);
        
        // Clear the canvas with transparent background
        canvas.Clear(SKColors.Transparent);

        // Calculate scale factors
        var scaleX = (float)finalImageWidth / Width;
        var scaleY = (float)finalImageHeight / Height;

        canvas.Save();

        // Apply scaling transformation
        canvas.Scale(scaleX, scaleY);

        // Draw all layers
        foreach (var layer in Layers)
        {
            layer.Draw(canvas);
        }

        canvas.Restore();
        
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

    public static Canvas Load(string fileName, IFileReader fileReader, IFontCache fontCache, params Type[] knownTypes)
    {
        string json = "";
        TryAgain<IOException>(() => json = fileReader.GetString(fileName));

        json = JsonDefaults.NormalizeLegacyTypeDiscriminators(json);
        var options = GetSerializerOptions(fileReader, fontCache);
        var typeInfo = (JsonTypeInfo<Canvas>)options.TypeInfoResolver!.GetTypeInfo(typeof(Canvas), options)!;
        var canvas = JsonSerializer.Deserialize(json, typeInfo);

        return canvas!;
    }

    internal static JsonSerializerOptions GetSerializerOptions(IFileReader fileReader, IFontCache fontCache)
    {
        var options = JsonDefaults.CreateOptions();
        options.TypeInfoResolver = new DependencyInjectionTypeInfoResolver(GraphicsJsonContext.Default, fileReader, fontCache);
        return options;
    }

    private static void TryAgain<TException>(Func<string> fn) where TException : Exception
    {
        for (int nTries = 1; ; ++nTries)
        {
            try
            {
                fn();
            }
            catch (TException)
            {
                if (nTries < 5)
                {
                    Thread.Sleep(100);
                    continue;
                }
                throw;
            }
            break;
        }
    }

}
