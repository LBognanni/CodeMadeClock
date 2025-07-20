using Newtonsoft.Json;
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


    public static Canvas Load(string fileName, params Type[] knownTypes) =>
        Load(fileName, new FileReader(Path.GetDirectoryName(fileName)), knownTypes);

    public static Canvas Load(string fileName, IFileReader fileReader, params Type[] knownTypes)
    {
        string json = "";
        TryAgain<IOException>(() => json = fileReader.GetString(fileName));

        var canvas = JsonConvert.DeserializeObject<Canvas>(json, GetSerializerSettings(fileReader, knownTypes));

        return canvas!;
    }

    internal static JsonSerializerSettings GetSerializerSettings(IFileReader fileReader, params Type[]knownTypes)
    {
        return new JsonSerializerSettings
        {
            TypeNameAssemblyFormatHandling = TypeNameAssemblyFormatHandling.Simple,
            TypeNameHandling = TypeNameHandling.Auto,
            SerializationBinder = new KnownTypesBinder(knownTypes),
            ContractResolver = new FileReaderContractResolver(fileReader)
        };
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
