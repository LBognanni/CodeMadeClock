using System.Xml.Serialization;
using JetBrains.Annotations;
using SkiaSharp;

namespace CodeMade.Graphics;

/// <summary>
/// Draws a rectangle containing the specified image
/// </summary>
/// <example>
/// {
///     "$type": "BitmapShape",
///     "Path": "inner-shadow.png",
///     "Left": 6,
///     "Top": 6,
///     "Width": 86,
///     "Height": 86
/// }
/// </example>
public class BitmapShape : RectangleShape
{
    private readonly IFileReader? _fileReader;

    /// <summary>
    /// Path to the .bmp, .png or .jpg image, that should be redistributed with this skin
    /// </summary>
    public string? Path { get; [UsedImplicitly] init; }

    public BitmapShape(IFileReader? fileReader)
    {
        Image = new Lazy<SKImage>(ImageFactory);
        _fileReader = fileReader;
    }

    [XmlIgnore]
    public Lazy<SKImage> Image { get; set; }

    [XmlIgnore]
    public SKImage? FixedImage { get; init; }

    private SKImage ImageFactory()
    {
        if (string.IsNullOrEmpty(Path))
        {
            throw new ArgumentException("Image path was not specified");
        }

        if (_fileReader == null)
        {
            throw new ArgumentException("DEVELOPER EXCEPTION: You have a BitmapShape without file reader");
        }

        return _fileReader.LoadImage(Path);
    }

    public override void Draw(SKCanvas g)
    {
        var rect = new SKRect((float)Left, (float)Top, (float)Left + (float)Width, (float)Top + (float)Height);
        g.DrawImage(FixedImage ?? Image.Value, rect, SKSamplingOptions.Default);
    }
}
