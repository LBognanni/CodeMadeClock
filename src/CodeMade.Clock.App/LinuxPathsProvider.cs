using System;
using System.IO;
using CodeMade.ClockLib;

namespace CodeMade.Clock.App;

class LinuxPathsProvider : IPathsProvider
{
    private string GetLocalDataPath()
    {
        var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".config/CodeMadeClock");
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