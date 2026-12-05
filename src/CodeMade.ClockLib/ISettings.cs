namespace CodeMade.ClockLib;

public interface ISettings
{
    bool HasSettings { get; }
    Point Location { get; set; }
    string SelectedSkin { get; set; }
    string SelectedSkinpack { get; set; }
    Size Size { get; set; }
    void Save();
    ZPositionType ZPosition { get; set; }
}

/// <summary>
/// Where the clock sits among the other windows. The settings file stores the number,
/// so the values must never change.
/// </summary>
public enum ZPositionType
{
    /// <summary>In front of all other windows (the default)</summary>
    AlwaysOnTop = 0,

    /// <summary>An ordinary window</summary>
    Normal = 1,

    /// <summary>Behind all other windows, on the desktop</summary>
    AlwaysOnBottom = 2,
}