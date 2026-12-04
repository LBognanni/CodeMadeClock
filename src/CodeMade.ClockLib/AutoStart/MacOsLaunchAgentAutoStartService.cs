using System.Xml.Linq;

namespace CodeMade.ClockLib.AutoStart;

/// <summary>
/// macOS: a LaunchAgent in <c>~/Library/LaunchAgents</c> that runs the app when the user logs in.
/// </summary>
public class MacOsLaunchAgentAutoStartService : IAutoStartService
{
    private readonly string _plistFile;
    private readonly string _label;
    private readonly string _executablePath;

    /// <param name="launchAgentsDirectory">Usually <c>~/Library/LaunchAgents</c>.</param>
    /// <param name="label">A unique label for the agent, such as the bundle identifier.</param>
    /// <param name="executablePath">The executable inside the app bundle.</param>
    public MacOsLaunchAgentAutoStartService(string launchAgentsDirectory, string label, string executablePath)
    {
        _plistFile = Path.Combine(launchAgentsDirectory, label + ".plist");
        _label = label;
        _executablePath = executablePath;
    }

    public bool IsSupported => true;

    public string? UnavailableReason => null;

    public bool IsEnabled => File.Exists(_plistFile);

    public void Enable()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_plistFile)!);
        var plist = new XDocument(
            new XDocumentType("plist", "-//Apple//DTD PLIST 1.0//EN", "http://www.apple.com/DTDs/PropertyList-1.0.dtd", null),
            new XElement("plist", new XAttribute("version", "1.0"),
                new XElement("dict",
                    new XElement("key", "Label"), new XElement("string", _label),
                    new XElement("key", "ProgramArguments"), new XElement("array", new XElement("string", _executablePath)),
                    new XElement("key", "RunAtLoad"), new XElement("true"),
                    // Only start in graphical login sessions, not e.g. over SSH
                    new XElement("key", "LimitLoadToSessionType"), new XElement("string", "Aqua"),
                    new XElement("key", "ProcessType"), new XElement("string", "Interactive"))));
        plist.Save(_plistFile);
    }

    public void Disable()
    {
        if (File.Exists(_plistFile))
            File.Delete(_plistFile);
    }
}
