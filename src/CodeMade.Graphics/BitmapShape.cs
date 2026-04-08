using System.Text.Json.Serialization;
using System.Xml.Serialization;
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
/// <see cref="RectangleShape"/>
public class BitmapShape : RectangleShape
{
    private readonly IFileReader? _fileReader;

    /// <summary>
    /// Path to the .bmp, .png or .jpg image, that should be redistributed with this skin
    /// </summary>
    public string? Path { get; set; }

    public BitmapShape(IFileReader? fileReader)
    {
        Image = new Lazy<DisposableWrapper<SKBitmap>>(ImageFactory);
        _fileReader = fileReader;
    }

    [XmlIgnore, JsonIgnore]
    public Lazy<DisposableWrapper<SKBitmap>> Image { get; set; }

    [XmlIgnore, JsonIgnore]
    public DisposableWrapper<SKBitmap>? FixedImage { get; init; }

    private DisposableWrapper<SKBitmap> ImageFactory()
    {
        if (string.IsNullOrEmpty(Path))
        {
            throw new ArgumentException("Image path was not specified");
        }

        if (_fileReader == null)
        {
            throw new ArgumentException("DEVELOPER EXCEPTION: You have a BitmapShape without file reader");
        }

        return _fileReader.LoadImage(Path).Wrap();
    }

    public override void Draw(SKCanvas g)
    {
        var rect = new SKRect((float)Left, (float)Top, (float)Left + (float)Width, (float)Top + (float)Height);
        if(FixedImage != null)
        {
            g.DrawBitmap(FixedImage.Get(), rect);
        }
        else
        {
            g.DrawBitmap(Image.Value.Get(), rect);
        }
    }
}
