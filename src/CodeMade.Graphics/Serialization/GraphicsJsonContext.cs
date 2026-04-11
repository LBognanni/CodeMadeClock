using System.Text.Json;
using System.Text.Json.Serialization;
using CodeMade.Graphics.Timed;
using CodeMade.Graphics.Timed.TimedLayers;
using CodeMade.Graphics.Timed.TimedText;

namespace CodeMade.Graphics.Serialization;

[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.Unspecified,
    DefaultIgnoreCondition = JsonIgnoreCondition.Never,
    WriteIndented = true,
    AllowTrailingCommas = true,
    ReadCommentHandling = JsonCommentHandling.Skip)]
[JsonSerializable(typeof(Canvas))]
[JsonSerializable(typeof(IShape))]
[JsonSerializable(typeof(Layer))]
[JsonSerializable(typeof(SolidLayer))]
[JsonSerializable(typeof(GaussianBlurLayer))]
[JsonSerializable(typeof(RotateRepeatLayer))]
[JsonSerializable(typeof(Shape))]
[JsonSerializable(typeof(CircleShape))]
[JsonSerializable(typeof(DeleteCircleShape))]
[JsonSerializable(typeof(DonutShape))]
[JsonSerializable(typeof(RectangleShape))]
[JsonSerializable(typeof(BitmapShape))]
[JsonSerializable(typeof(TextShape))]
[JsonSerializable(typeof(TimedLayer))]
[JsonSerializable(typeof(HoursLayer))]
[JsonSerializable(typeof(MinutesLayer))]
[JsonSerializable(typeof(SecondsLayer))]
[JsonSerializable(typeof(BlinkLayer))]
[JsonSerializable(typeof(NumbersLayer))]
[JsonSerializable(typeof(HourText))]
[JsonSerializable(typeof(MinuteText))]
[JsonSerializable(typeof(SecondText))]
[JsonSerializable(typeof(Vertex))]
[JsonSerializable(typeof(RotateTextMode))]
[JsonSerializable(typeof(string[]))]
[JsonSerializable(typeof(int[]))]
internal partial class GraphicsJsonContext : JsonSerializerContext
{
}
