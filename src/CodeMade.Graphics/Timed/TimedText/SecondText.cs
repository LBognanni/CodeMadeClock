
using NodaTime;

namespace CodeMade.Graphics.Timed.TimedText;

/// <summary>
/// A text shape that displays the current second
/// 
/// Shares the same properties as the TextShape, however the `Text` property is ignored.
/// </summary>
/// <see cref="CodeMade.Graphics.TextShape"/>"/>
/// <example>
///	{	
///	    "$type": "SecondText",
///     "FontName": "Tahoma",
///     "FontSize": 6,
///     "Color": "#cefc",
///     "Centered": true,
///     "Position": {
///         "X": 50,
///         "Y": 67
///     }
///	},
/// </example>
/// <inheritdoc cref="TimedText"/>
public class SecondText : TimedText
{
    public SecondText(IFontCache fontCache) : base(fontCache)
    {
    }

    public SecondText(IFontCache fontCache, string text, string fontName, int fontSizePx, Vertex position, string color) : base(fontCache, text, fontName, fontSizePx, position, color)
    {
    }

    public override void Update(LocalTime time)
    {
        Text = time.Second.ToString(Format);
    }
}