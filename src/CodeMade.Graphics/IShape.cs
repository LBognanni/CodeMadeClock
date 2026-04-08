using System.Text.Json.Serialization;
using CodeMade.Graphics.Timed;
using CodeMade.Graphics.Timed.TimedLayers;
using CodeMade.Graphics.Timed.TimedText;
using SkiaSharp;

namespace CodeMade.Graphics;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(Shape), "Shape")]
[JsonDerivedType(typeof(CircleShape), "CircleShape")]
[JsonDerivedType(typeof(DeleteCircleShape), "DeleteCircleShape")]
[JsonDerivedType(typeof(DonutShape), "DonutShape")]
[JsonDerivedType(typeof(RectangleShape), "RectangleShape")]
[JsonDerivedType(typeof(BitmapShape), "BitmapShape")]
[JsonDerivedType(typeof(TextShape), "TextShape")]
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
public interface IShape
{
    /// <summary>
    /// Draws the shape on the specified canvas.
    /// </summary>
    /// <param name="canvas">The canvas to draw on.</param>
    void Draw(SKCanvas canvas);

    SKRect Bounds { get; }
}
