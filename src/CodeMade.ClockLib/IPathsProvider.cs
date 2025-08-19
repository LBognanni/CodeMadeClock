namespace CodeMade.ClockLib;

public interface IPathsProvider
{
    string GetSettingsPath();
    string GetSkinPacksPath();
    string GetCurrentPath();
}