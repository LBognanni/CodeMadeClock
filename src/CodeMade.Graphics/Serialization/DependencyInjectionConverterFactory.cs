using System.Text.Json;
using System.Text.Json.Serialization;
using CodeMade.Graphics.Timed;
using CodeMade.Graphics.Timed.TimedText;

namespace CodeMade.Graphics.Serialization;

/// <summary>
/// A JsonConverterFactory that handles creation of types requiring IFileReader and/or IFontCache
/// constructor injection during deserialization.
/// </summary>
internal class DependencyInjectionConverterFactory : JsonConverterFactory
{
    private readonly IFileReader _fileReader;
    private readonly IFontCache _fontCache;

    // Types that need IFileReader only
    private static readonly HashSet<Type> FileReaderTypes = [typeof(BitmapShape)];

    // Types that need IFontCache only
    private static readonly HashSet<Type> FontCacheTypes =
    [
        typeof(TextShape),
        typeof(HourText),
        typeof(MinuteText),
        typeof(SecondText),
        typeof(NumbersLayer)
    ];

    public DependencyInjectionConverterFactory(IFileReader fileReader, IFontCache fontCache)
    {
        _fileReader = fileReader;
        _fontCache = fontCache;
    }

    public override bool CanConvert(Type typeToConvert)
    {
        return FileReaderTypes.Contains(typeToConvert) || FontCacheTypes.Contains(typeToConvert);
    }

    public override JsonConverter? CreateConverter(Type typeToConvert, JsonSerializerOptions options)
    {
        if (FileReaderTypes.Contains(typeToConvert))
        {
            var converterType = typeof(FileReaderConverter<>).MakeGenericType(typeToConvert);
            return (JsonConverter)Activator.CreateInstance(converterType, _fileReader)!;
        }

        if (FontCacheTypes.Contains(typeToConvert))
        {
            var converterType = typeof(FontCacheConverter<>).MakeGenericType(typeToConvert);
            return (JsonConverter)Activator.CreateInstance(converterType, _fontCache)!;
        }

        return null;
    }

    private class FileReaderConverter<T> : JsonConverter<T> where T : class
    {
        private readonly IFileReader _fileReader;

        public FileReaderConverter(IFileReader fileReader)
        {
            _fileReader = fileReader;
        }

        public override T? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var instance = (T)Activator.CreateInstance(typeToConvert, _fileReader)!;
            return PopulateFromJson(ref reader, instance, options);
        }

        public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
        {
            JsonSerializer.Serialize(writer, value, value.GetType(), options);
        }
    }

    private class FontCacheConverter<T> : JsonConverter<T> where T : class
    {
        private readonly IFontCache _fontCache;

        public FontCacheConverter(IFontCache fontCache)
        {
            _fontCache = fontCache;
        }

        public override T? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var instance = (T)Activator.CreateInstance(typeToConvert, _fontCache)!;
            return PopulateFromJson(ref reader, instance, options);
        }

        public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
        {
            JsonSerializer.Serialize(writer, value, value.GetType(), options);
        }
    }

    private static T PopulateFromJson<T>(ref Utf8JsonReader reader, T instance, JsonSerializerOptions options) where T : class
    {
        if (reader.TokenType != JsonTokenType.StartObject)
            throw new JsonException("Expected StartObject token");

        var type = typeof(T);

        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.EndObject)
                return instance;

            if (reader.TokenType != JsonTokenType.PropertyName)
                throw new JsonException("Expected PropertyName token");

            var propertyName = reader.GetString()!;
            reader.Read();

            // Skip the $type discriminator
            if (propertyName == "$type")
            {
                reader.Skip();
                continue;
            }

            // Find the property by name (case-insensitive match for PascalCase)
            var property = type.GetProperty(propertyName,
                System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.IgnoreCase);

            if (property != null && property.CanWrite)
            {
                var value = JsonSerializer.Deserialize(ref reader, property.PropertyType, options);
                property.SetValue(instance, value);
            }
            else
            {
                reader.Skip();
            }
        }

        throw new JsonException("Unexpected end of JSON");
    }
}
