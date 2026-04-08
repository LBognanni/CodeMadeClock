using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using CodeMade.Graphics.Timed;
using CodeMade.Graphics.Timed.TimedText;

namespace CodeMade.Graphics.Serialization;

/// <summary>
/// Wraps another IJsonTypeInfoResolver and overrides CreateObject for types
/// that require IFileReader or IFontCache constructor injection.
/// This approach works with STJ's polymorphic type resolution, unlike custom converters.
/// </summary>
internal class DependencyInjectionTypeInfoResolver : IJsonTypeInfoResolver
{
    private readonly IJsonTypeInfoResolver _inner;
    private readonly IFileReader _fileReader;
    private readonly IFontCache _fontCache;

    public DependencyInjectionTypeInfoResolver(IJsonTypeInfoResolver inner, IFileReader fileReader, IFontCache fontCache)
    {
        _inner = inner;
        _fileReader = fileReader;
        _fontCache = fontCache;
    }

    public JsonTypeInfo? GetTypeInfo(Type type, JsonSerializerOptions options)
    {
        var typeInfo = _inner.GetTypeInfo(type, options);
        if (typeInfo?.Kind == JsonTypeInfoKind.Object)
        {
            if (type == typeof(BitmapShape))
            {
                var fileReader = _fileReader;
                typeInfo.CreateObject = () => new BitmapShape(fileReader);
            }
            else if (type == typeof(TextShape))
            {
                var fontCache = _fontCache;
                typeInfo.CreateObject = () => new TextShape(fontCache);
            }
            else if (type == typeof(HourText))
            {
                var fontCache = _fontCache;
                typeInfo.CreateObject = () => new HourText(fontCache);
            }
            else if (type == typeof(MinuteText))
            {
                var fontCache = _fontCache;
                typeInfo.CreateObject = () => new MinuteText(fontCache);
            }
            else if (type == typeof(SecondText))
            {
                var fontCache = _fontCache;
                typeInfo.CreateObject = () => new SecondText(fontCache);
            }
            else if (type == typeof(NumbersLayer))
            {
                var fontCache = _fontCache;
                typeInfo.CreateObject = () => (NumbersLayer)Activator.CreateInstance(typeof(NumbersLayer), fontCache)!;
            }
        }

        return typeInfo;
    }
}
