using System.Text.Json;
using System.Text.Json.Serialization;

namespace CodeMade.ClockLib.SkinPacks;

public class VariableConverter : JsonConverterFactory
{
    private readonly IDictionary<string, object> _variables;
    static readonly Type[] AcceptedTypes =
    {
        typeof(int),
        typeof(string),
        typeof(decimal),
        typeof(float),
        typeof(double),
        typeof(bool),
    };

    public VariableConverter(IDictionary<string, object> variables)
    {
        _variables = variables;
    }

    public override bool CanConvert(Type typeToConvert)
    {
        return AcceptedTypes.Contains(typeToConvert);
    }

    public override JsonConverter? CreateConverter(Type typeToConvert, JsonSerializerOptions options)
    {
        var converterType = typeof(VariableConverterInner<>).MakeGenericType(typeToConvert);
        return (JsonConverter)Activator.CreateInstance(converterType, _variables)!;
    }

    private class VariableConverterInner<T> : JsonConverter<T>
    {
        private readonly IDictionary<string, object> _variables;

        public VariableConverterInner(IDictionary<string, object> variables)
        {
            _variables = variables;
        }

        public override T? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.String)
            {
                var s = reader.GetString();
                if (s != null && s.StartsWith("$"))
                {
                    if (_variables.TryGetValue(s, out var value))
                    {
                        return (T)Convert.ChangeType(value, typeToConvert);
                    }
                }

                if (typeToConvert == typeof(string))
                    return (T)(object)s!;
            }

            // Fall back to default deserialization
            return JsonSerializer.Deserialize<T>(ref reader);
        }

        public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
        {
            JsonSerializer.Serialize(writer, value);
        }
    }
}
