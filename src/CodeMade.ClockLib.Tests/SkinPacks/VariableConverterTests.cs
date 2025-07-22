using System.Text.Json.Nodes;
using CodeMade.ClockLib.SkinPacks;
using Newtonsoft.Json;

namespace CodeMade.ClockLib.Tests.SkinPacks;

[TestFixture]
public class VariableConverterTests
{
    private VariableConverter _converter;
    private Dictionary<string, object> _variables;

    [SetUp]
    public void SetUp()
    {
        _variables = new Dictionary<string, object>
        {
            { "$testString", "Hello World" },
            { "$testInt", 42 },
            { "$testFloat", 3.14f },
            { "$testBool", true },
            { "$testDecimal", 123.45m }
        };
        _converter = new VariableConverter(_variables);
    }

    class ExampleClass
    {
        public string? Name { get; set; }
    }

    [Test]
    public void ReadJson_WithVariableString_ReturnsVariableValue()
    {
        // Act
        var result = JsonConvert.DeserializeObject<ExampleClass>("{\"Name\": \"$testString\"}",new JsonSerializerSettings
        {
            Converters = new List<JsonConverter> { _converter }
        });

        // Assert
        Assert.That(result!.Name, Is.EqualTo("Hello World"));
    }
}
