using System.Runtime.InteropServices;

namespace CodeMade.ClockLib.AutoStart;

/// <summary>
/// Creates the <see cref="IAutoStartService"/> for the current platform.
/// </summary>
public static class AutoStartServiceFactory
{
    private const string MacOSLabel = "com.codemade.codemade-clock"; // CFBundleIdentifier in Info.plist

    public static IAutoStartService Create()
    {
        var executablePath = Environment.ProcessPath;
        if (string.IsNullOrEmpty(executablePath))
            return new NullAutoStartService("The location of the app could not be determined.");

        if (OperatingSystem.IsWindows())
            return new WindowsAutoStartService(new CurrentUserRunKey(), executablePath);

        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

        if (OperatingSystem.IsMacOS())
            return new MacOsLaunchAgentAutoStartService(Path.Combine(home, "Library", "LaunchAgents"), MacOSLabel, executablePath);

        if (OperatingSystem.IsLinux())
            return CreateForLinux(Environment.GetEnvironmentVariable, home);

        return new NullAutoStartService("Not available on this operating system.");
    }

    /// <summary>
    /// On Linux the clock is distributed as an AppImage. Inside one, the process runs from a temporary
    /// mount and <c>$APPIMAGE</c> holds the path of the AppImage file, which is what has to be started.
    /// Without it (e.g. a development build), there is no stable path to start, so the option is unavailable.
    /// </summary>
    internal static IAutoStartService CreateForLinux(Func<string, string?> getEnvironmentVariable, string home)
    {
        var appImage = getEnvironmentVariable("APPIMAGE");
        if (string.IsNullOrEmpty(appImage))
            return new NullAutoStartService("Only available when running the AppImage.");

        // Per the XDG Base Directory spec, use ~/.config when XDG_CONFIG_HOME is unset or empty
        var configHome = getEnvironmentVariable("XDG_CONFIG_HOME");
        if (string.IsNullOrEmpty(configHome))
            configHome = Path.Combine(home, ".config");

        return new LinuxXdgAutoStartService(configHome, appImage);
    }
}
