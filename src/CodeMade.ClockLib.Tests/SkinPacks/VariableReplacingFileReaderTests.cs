using System.Globalization;
using CodeMade.ClockLib.SkinPacks;

namespace CodeMade.ClockLib.Tests.SkinPacks;

[TestFixture]
public class VariableReplacingFileReaderTests
{
    [Test]
    public void GetString_ReplacesVariablesWithTheirValues()
    {
        var reader = CreateReader("{\"Name\": \"$name\"}", new() { ["name"] = "Midnight" });

        Assert.That(reader.GetString("skin.json"), Is.EqualTo("{\"Name\": \"Midnight\"}"));
    }

    [TestCase("it-IT")]
    [TestCase("de-DE")]
    [TestCase("fr-FR")]
    public void GetString_WritesNumbersWithADotInEveryCulture(string cultureName)
    {
        var reader = CreateReader("{\"Radius\": $radius}", new() { ["radius"] = 41.5f });

        var previousCulture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo(cultureName);
        try
        {
            Assert.That(reader.GetString("skin.json"), Is.EqualTo("{\"Radius\": 41.5}"));
        }
        finally
        {
            CultureInfo.CurrentCulture = previousCulture;
        }
    }

    private static VariableReplacingFileReader CreateReader(string json, Dictionary<string, object> variables) =>
        new(new FakeFileReader(new Dictionary<string, string> { ["skin.json"] = json }), variables);
}
