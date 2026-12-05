using System.Text.Json;
using System.Text.Json.Serialization;
using CodeMade.Graphics.Serialization;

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
            var json = File.ReadAllText(fileName);
            using var doc = JsonDocument.Parse(json, JsonDefaults.DocumentOptions);
            var root = doc.RootElement;

            if (root.TryGetProperty(nameof(Size), out var sizeEl))
                settings.Size = JsonSerializer.Deserialize(sizeEl.GetRawText(), SettingsJsonContext.Default.Size) ?? settings.Size;
            if (root.TryGetProperty(nameof(Location), out var locEl))
                settings.Location = JsonSerializer.Deserialize(locEl.GetRawText(), SettingsJsonContext.Default.Point) ?? settings.Location;
            if (root.TryGetProperty(nameof(SelectedSkinpack), out var spEl))
                settings.SelectedSkinpack = spEl.GetString() ?? settings.SelectedSkinpack;
            if (root.TryGetProperty(nameof(SelectedSkin), out var ssEl))
                settings.SelectedSkin = ssEl.GetString() ?? settings.SelectedSkin;
            if (root.TryGetProperty(nameof(ZPosition), out var zpEl))
                settings.ZPosition = ReadZPosition(zpEl);

            settings.HasSettings = true;
        }

        return settings;
    }

    /// <summary>
    /// Reads the stored position, falling back to <see cref="ZPositionType.AlwaysOnTop"/> for anything unknown
    /// </summary>
    private static ZPositionType ReadZPosition(JsonElement element)
    {
        if (element.ValueKind == JsonValueKind.Number && element.TryGetInt32(out var value))
        {
            var position = (ZPositionType)value;
            if (position is ZPositionType.AlwaysOnTop or ZPositionType.Normal or ZPositionType.AlwaysOnBottom)
                return position;
        }

        return ZPositionType.AlwaysOnTop;
    }

    public void Save()
    {
        var dto = new SettingsData
        {
            Size = Size,
            Location = Location,
            SelectedSkinpack = SelectedSkinpack,
            SelectedSkin = SelectedSkin,
            ZPosition = ZPosition
        };
        File.WriteAllText(_fileName, JsonSerializer.Serialize(dto, SettingsJsonContext.Default.SettingsData));
    }
}

internal class SettingsData
{
    public Size Size { get; set; } = null!;
    public Point Location { get; set; } = null!;
    public string SelectedSkinpack { get; set; } = "";
    public string SelectedSkin { get; set; } = "";
    public ZPositionType ZPosition { get; set; }
}

[JsonSerializable(typeof(SettingsData))]
[JsonSerializable(typeof(Size))]
[JsonSerializable(typeof(Point))]
internal partial class SettingsJsonContext : JsonSerializerContext
{
}
