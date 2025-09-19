using SkiaSharp;

namespace CodeMade.Graphics;

/// <summary>
/// Draws a string of text at the specified coordinates.
/// The text will be either printed using a system font specified in FontName or a specific .ttf font file specified in FontFile.
/// </summary>
/// <example>
/// {
///     "$type": "TextShape",
///     "Text": "codemade.net",
///     "Font": "Tahoma",
///     "FontSize": 6,
///     "Color": "#cefc",
///     "Centered": true,
///     "Position": {
///         "X": 50,
///         "Y": 67
///     }
/// }
/// </example>
public class TextShape : IShape
{
    private readonly IFontCache _fontCache;

    /// <summary>
    /// Text to print.
    /// </summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>
    /// Name of the font. It should be a font that is installed in the system.
    /// If FontFile is specified, this will be ignored.
    /// </summary>
    public string? FontName { get; set; } = "Arial";

    /// <summary>
    /// Location of the text, in canvas units.
    /// </summary>
    public Vertex Position { get; set; } = new();

    /// <summary>
    /// Color of the text. It should be a simple color, gradients are not supported.
    /// </summary>
    public string Color { get; set; } = "black";

    /// <summary>
    /// True if the text should be centered at Position, false if it should begin at Position.
    /// </summary>
    public bool Centered { get; set; } = false;

    /// <summary>
    /// Alias of FontName.
    /// </summary>
    public string? Font
    {
        get => FontName;
        set => FontName = value;
    }

    /// <summary>
    /// Font size.
    /// </summary>
    public float FontSize { get; set; } = 12;

    public float FontSizePx
    {
        get => FontSize;
        set => FontSize = value;
    }

    /// <summary>
    /// Name of a custom font file that should be redistributed with this skin.
    /// If using this, the FontName property is ignored.
    /// </summary>
    public string? FontFile { get; set; }

    /// <summary>
    /// Initializes a new instance of the TextShape class.
    /// </summary>
    /// <param name="fontCache">The font cache to use for loading fonts.</param>
    public TextShape(IFontCache fontCache)
    {
        _fontCache = fontCache ?? throw new ArgumentNullException(nameof(fontCache));
    }

    /// <summary>
    /// Initializes a new instance of the TextShape class with the specified text and position.
    /// </summary>
    /// <param name="fontCache">The font cache to use for loading fonts.</param>
    /// <param name="text">The text to display.</param>
    /// <param name="position">The position of the text.</param>
    public TextShape(IFontCache fontCache, string text, Vertex position) : this(fontCache)
    {
        Text = text;
        Position = position;
    }

    /// <summary>
    /// Initializes a new instance of the TextShape class with the specified text and coordinates.
    /// </summary>
    /// <param name="fontCache">The font cache to use for loading fonts.</param>
    /// <param name="text">The text to display.</param>
    /// <param name="x">X coordinate of the text position.</param>
    /// <param name="y">Y coordinate of the text position.</param>
    public TextShape(IFontCache fontCache, string text, double x, double y) : this(fontCache)
    {
        Text = text;
        Position = new Vertex(x, y);
    }

    /// <summary>
    /// Draws the text on the specified canvas.
    /// </summary>
    /// <param name="canvas">The canvas to draw on.</param>
    public virtual void Draw(SKCanvas canvas)
    {
        if (string.IsNullOrEmpty(Text))
            return;

        var typeface = GetTypeface();
        if (typeface == null)
            return;

        using var font = new SKFont(typeface, FontSize);
        using var paint = new SKPaint
        {
            Color = Colors.ParseSolidColor(Color),
            IsAntialias = true
        };

        var x = (float)Position.X;
        var y = (float)Position.Y;
        var textAlign = Centered ? SKTextAlign.Center : SKTextAlign.Left;

        RenderString(canvas, x, y, textAlign, font, paint);
    }

    protected virtual void RenderString(SKCanvas canvas, float x, float y, SKTextAlign textAlign, SKFont font, SKPaint paint)
    {
        y += font.Metrics.CapHeight / 2;
        canvas.DrawText(Text, x, y, textAlign, font, paint);
    }

    /// <summary>
    /// Gets the bounding rectangle of the shape.
    /// </summary>
    public SKRect Bounds
    {
        get
        {
            if (string.IsNullOrEmpty(Text))
                return SKRect.Empty;

            var typeface = GetTypeface();
            if (typeface == null)
                return SKRect.Empty;

            using var font = new SKFont(typeface, FontSize);
            var textWidth = font.MeasureText(Text);
            var fontMetrics = font.Metrics;
            var textHeight = fontMetrics.Descent - fontMetrics.Ascent;

            var x = (float)Position.X;
            var y = (float)Position.Y;

            if (Centered)
            {
                // Adjust bounds for centered text
                return new SKRect(x - textWidth / 2, y + fontMetrics.Ascent, 
                                 x + textWidth / 2, y + fontMetrics.Descent);
            }
            else
            {
                // Adjust bounds for left-aligned text
                return new SKRect(x, y + fontMetrics.Ascent, 
                                 x + textWidth, y + fontMetrics.Descent);
            }
        }
    }

    protected SKTypeface? GetTypeface()
    {
        try
        {
            if (!string.IsNullOrEmpty(FontFile))
            {
                return _fontCache.GetTypefaceFromFile(FontFile);
            }

            if(!string.IsNullOrEmpty(FontName))
            {
                return _fontCache.GetTypeface(FontName);
            }

            throw new Exception("No font specified");
        }
        catch
        {
            // If font loading fails, return null and the shape won't be drawn
            return null;
        }
    }
}
