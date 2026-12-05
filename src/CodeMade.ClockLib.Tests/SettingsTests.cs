namespace CodeMade.ClockLib.Tests;

[TestFixture]
public class SettingsTests
{
    private string _fileName = null!;

    [SetUp]
    public void SetUp() => _fileName = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.json");

    [TearDown]
    public void TearDown()
    {
        if (File.Exists(_fileName))
            File.Delete(_fileName);
    }

    [TestCase("0", ZPositionType.AlwaysOnTop)]
    [TestCase("1", ZPositionType.Normal)]
    [TestCase("2", ZPositionType.AlwaysOnBottom)]
    public void Load_ReadsTheStoredPosition(string storedValue, ZPositionType expected)
    {
        File.WriteAllText(_fileName, $$"""{ "ZPosition": {{storedValue}} }""");

        var settings = Settings.Load(_fileName);

        Assert.That(settings.ZPosition, Is.EqualTo(expected));
    }

    [TestCase("3")]
    [TestCase("-1")]
    [TestCase("\"Sideways\"")]
    [TestCase("null")]
    public void Load_WithAnUnknownPosition_FallsBackToAlwaysOnTop(string storedValue)
    {
        File.WriteAllText(_fileName, $$"""{ "ZPosition": {{storedValue}} }""");

        var settings = Settings.Load(_fileName);

        Assert.That(settings.ZPosition, Is.EqualTo(ZPositionType.AlwaysOnTop));
    }

    [TestCase(ZPositionType.AlwaysOnTop, 0)]
    [TestCase(ZPositionType.Normal, 1)]
    [TestCase(ZPositionType.AlwaysOnBottom, 2)]
    public void Save_StoresThePositionAsANumber(ZPositionType position, int expected)
    {
        var settings = Settings.Load(_fileName);
        settings.ZPosition = position;

        settings.Save();

        Assert.That(File.ReadAllText(_fileName), Does.Contain($"\"ZPosition\":{expected}"));
        Assert.That(Settings.Load(_fileName).ZPosition, Is.EqualTo(position));
    }
}
