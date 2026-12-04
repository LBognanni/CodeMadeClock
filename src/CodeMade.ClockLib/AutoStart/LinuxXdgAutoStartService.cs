using System.Text;

namespace CodeMade.ClockLib.AutoStart;

/// <summary>
/// Linux: a desktop entry in <c>$XDG_CONFIG_HOME/autostart</c>, honoured by GNOME, KDE, Cinnamon, XFCE and others.
/// </summary>
public class LinuxXdgAutoStartService : IAutoStartService
{
    private const string FileName = "codemade-clock.desktop";
    private readonly string _desktopFile;
    private readonly string _executablePath;

    /// <param name="configHome">The XDG config directory, usually <c>~/.config</c>.</param>
    /// <param name="executablePath">The program to start. For an AppImage, the AppImage file itself.</param>
    public LinuxXdgAutoStartService(string configHome, string executablePath)
    {
        _desktopFile = Path.Combine(configHome, "autostart", FileName);
        _executablePath = executablePath;
    }

    public bool IsSupported => true;

    public string? UnavailableReason => null;

    public bool IsEnabled
    {
        get
        {
            if (!File.Exists(_desktopFile))
                return false;

            // Desktop environments may disable an entry in place instead of deleting it
            var lines = File.ReadAllLines(_desktopFile).Select(l => l.Trim());
            return !lines.Any(l => l.Equals("Hidden=true", StringComparison.OrdinalIgnoreCase) ||
                                   l.Equals("X-GNOME-Autostart-enabled=false", StringComparison.OrdinalIgnoreCase));
        }
    }

    public void Enable()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_desktopFile)!);
        File.WriteAllText(_desktopFile, $"""
            [Desktop Entry]
            Type=Application
            Name={Constants.AppName}
            Comment=Desktop clock
            Exec={QuoteExecArgument(_executablePath)}
            Terminal=false
            X-GNOME-Autostart-enabled=true

            """);
    }

    public void Disable()
    {
        if (File.Exists(_desktopFile))
            File.Delete(_desktopFile);
    }

    /// <summary>
    /// Quotes an argument for the Exec key, following the Desktop Entry Specification:
    /// inside double quotes, <c>"</c>, <c>`</c>, <c>$</c> and <c>\</c> are escaped with a backslash;
    /// the key's value is then a string, where each backslash is written as <c>\\</c>; and <c>%</c> is written as <c>%%</c>.
    /// </summary>
    internal static string QuoteExecArgument(string argument)
    {
        var quoted = new StringBuilder("\"");
        foreach (var c in argument)
        {
            switch (c)
            {
                case '"' or '`' or '$' or '\\':
                    quoted.Append(@"\\").Append(c == '\\' ? @"\\" : c.ToString());
                    break;
                case '%':
                    quoted.Append("%%");
                    break;
                default:
                    quoted.Append(c);
                    break;
            }
        }
        return quoted.Append('"').ToString();
    }
}
