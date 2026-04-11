using System;
using System.IO;
using CodeMade.ClockLib;

namespace CodeMade.Clock.App;

class MacOSPathsProvider : IPathsProvider
{
    private string GetLocalDataPath()
    {
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var path = Path.Combine(home, "Library", "Application Support", "CodeMadeClock");
        if (!Directory.Exists(path))
        {
            Directory.CreateDirectory(path);
        }

        return path;
    }

    public string GetSettingsPath() => Path.Combine(GetLocalDataPath(), "settings.json");

    public string GetSkinPacksPath() => Path.Combine(GetLocalDataPath(), "skinpacks");

    public string GetCurrentPath() => AppContext.BaseDirectory;
}
