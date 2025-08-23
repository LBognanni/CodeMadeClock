using Newtonsoft.Json;

namespace CodeMade.ClockLib;

public class Settings : ISettings
{
    public bool HasSettings { get; private set; }
    public Size Size { get; set; }
    public Point Location { get; set; }
    public string SelectedSkinpack { get; set; }
    public string SelectedSkin { get; set; }
    public ZPositionType ZPosition { get; set; }

    [JsonIgnore] private readonly string _fileName;

    private Settings(string fileName)
    {
        Size = new Size(256, 256);
        Location = new Point(0, 0);
        HasSettings = false;
        SelectedSkin = "blue.json";
        SelectedSkinpack = "default";
        ZPosition = ZPositionType.AlwaysOnTop;
        _fileName = fileName;
    }

    public static Settings Load(string fileName)
    {
        var settings = new Settings(fileName);

        if (File.Exists(fileName))
        {
            JsonConvert.PopulateObject(File.ReadAllText(fileName), settings);
            settings.HasSettings = true;
        }

        return settings;
    }

    public void Save()
    {
        File.WriteAllText(_fileName, JsonConvert.SerializeObject(this));
    }
}