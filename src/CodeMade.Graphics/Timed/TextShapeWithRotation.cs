


using SkiaSharp;

namespace CodeMade.Graphics.Timed;

public enum RotateTextMode
{
    None,
    RotateIn,
    RotateOut,
    RotateBegin,
    RotateEnd
}

public class TextShapeWithRotation : TextShape
{
    public TextShapeWithRotation(IFontCache fontCache)
        : base(fontCache, "", new Vertex(0,0))
    {
    }

    public TextShapeWithRotation(IFontCache fontCache, string text, string? fontName, int fontSizePx, Vertex position, string color)
        : base(fontCache, text, position)
    {
        FontName = fontName;
        FontSize = fontSizePx;
        Color = color;
    }

    public float Rotation { get; set; }
    public RotateTextMode RotateMode { get; set; }

    protected override void RenderString(SKCanvas canvas, float x, float y, SKTextAlign textAlign, SKFont font, SKPaint paint)
    {
        if (RotateMode == RotateTextMode.RotateBegin)
        {
            textAlign = SKTextAlign.Left;
        }
        if (RotateMode == RotateTextMode.RotateEnd)
        {
            textAlign = SKTextAlign.Right;
        }

        canvas.Save();
        canvas.RotateDegrees(Rotation, x, y);
        canvas.Translate(0, font.Metrics.CapHeight / 2);
        canvas.DrawText(Text, x, y, textAlign, font, paint);
        canvas.Restore();
    }
}