namespace CodeMade.ClockLib;

public interface ISettings
{
    bool HasSettings { get; }
    Point Location { get; set; }
    string SelectedSkin { get; set; }
    string SelectedSkinpack { get; set; }
    Size Size { get; set; }
    void Save();
}