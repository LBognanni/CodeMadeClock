using System.Xml.Linq;
using CodeMade.ClockLib.AutoStart;

namespace CodeMade.ClockLib.Tests.AutoStart;

[TestFixture]
public class LinuxXdgAutoStartServiceTests
{
    private string _configHome = null!;
    private string DesktopFile => Path.Combine(_configHome, "autostart", "codemade-clock.desktop");

    [SetUp]
    public void SetUp() => _configHome = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(_configHome))
            Directory.Delete(_configHome, true);
    }

    [Test]
    public void IsEnabled_WithoutDesktopFile_IsFalse()
    {
        var service = new LinuxXdgAutoStartService(_configHome, "/opt/clock/CodeMade.Clock.AppImage");

        Assert.That(service.IsEnabled, Is.False);
    }

    [Test]
    public void Enable_WritesDesktopFileInAutostartFolder()
    {
        var service = new LinuxXdgAutoStartService(_configHome, "/opt/clock/CodeMade.Clock.AppImage");

        service.Enable();

        Assert.That(service.IsEnabled, Is.True);
        var lines = File.ReadAllLines(DesktopFile);
        Assert.That(lines[0], Is.EqualTo("[Desktop Entry]"));
        Assert.That(lines, Does.Contain("Type=Application"));
        Assert.That(lines, Does.Contain("Name=CodeMade Clock"));
        Assert.That(lines, Does.Contain("Exec=\"/opt/clock/CodeMade.Clock.AppImage\""));
    }

    [Test]
    public void Enable_EscapesSpecialCharactersInExec()
    {
        var service = new LinuxXdgAutoStartService(_configHome, "/home/me/My \"Apps\"/$clock\\100%.AppImage");

        service.Enable();

        Assert.That(File.ReadAllLines(DesktopFile),
            Does.Contain("Exec=\"/home/me/My \\\\\"Apps\\\\\"/\\\\$clock\\\\\\\\100%%.AppImage\""));
    }

    [Test]
    public void Disable_RemovesDesktopFile()
    {
        var service = new LinuxXdgAutoStartService(_configHome, "/opt/clock/CodeMade.Clock.AppImage");
        service.Enable();

        service.Disable();

        Assert.That(service.IsEnabled, Is.False);
        Assert.That(File.Exists(DesktopFile), Is.False);
    }

    [TestCase("Hidden=true")]
    [TestCase("X-GNOME-Autostart-enabled=false")]
    public void IsEnabled_WhenDesktopEnvironmentDisabledTheEntry_IsFalse(string disablingLine)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(DesktopFile)!);
        File.WriteAllLines(DesktopFile, ["[Desktop Entry]", "Type=Application", "Exec=\"/x\"", disablingLine]);
        var service = new LinuxXdgAutoStartService(_configHome, "/opt/clock/CodeMade.Clock.AppImage");

        Assert.That(service.IsEnabled, Is.False);
    }

    [Test]
    public void Refresh_WhenEnabled_UpdatesExecToCurrentPath()
    {
        new LinuxXdgAutoStartService(_configHome, "/old/place/CodeMade.Clock.AppImage").Enable();

        new LinuxXdgAutoStartService(_configHome, "/new/place/CodeMade.Clock.AppImage").Refresh();

        Assert.That(File.ReadAllLines(DesktopFile), Does.Contain("Exec=\"/new/place/CodeMade.Clock.AppImage\""));
    }

    [Test]
    public void Refresh_WhenDisabled_DoesNotCreateEntry()
    {
        new LinuxXdgAutoStartService(_configHome, "/opt/clock/CodeMade.Clock.AppImage").Refresh();

        Assert.That(File.Exists(DesktopFile), Is.False);
    }
}

[TestFixture]
public class MacOsLaunchAgentAutoStartServiceTests
{
    private const string Label = "com.codemade.codemade-clock";
    private string _launchAgents = null!;
    private string PlistFile => Path.Combine(_launchAgents, Label + ".plist");

    [SetUp]
    public void SetUp() => _launchAgents = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString(), "LaunchAgents");

    [TearDown]
    public void TearDown()
    {
        var root = Path.GetDirectoryName(_launchAgents)!;
        if (Directory.Exists(root))
            Directory.Delete(root, true);
    }

    [Test]
    public void Enable_WritesLaunchAgentThatRunsAtLoad()
    {
        const string exe = "/Applications/CodeMade Clock & Co.app/Contents/MacOS/CodeMade.Clock.App";
        var service = new MacOsLaunchAgentAutoStartService(_launchAgents, Label, exe);

        service.Enable();

        Assert.That(service.IsEnabled, Is.True);
        var dict = XDocument.Load(PlistFile).Root!.Element("dict")!.Elements().ToList();
        string? ValueAfter(string key) => dict.SkipWhile(e => e.Value != key).Skip(1).FirstOrDefault()?.ToString();
        Assert.That(ValueAfter("Label"), Is.EqualTo($"<string>{Label}</string>"));
        Assert.That(dict.SkipWhile(e => e.Value != "ProgramArguments").Skip(1).First().Elements("string").Select(e => e.Value),
            Is.EqualTo(new[] { exe }));
        Assert.That(ValueAfter("RunAtLoad"), Is.EqualTo("<true />"));
    }

    [Test]
    public void Disable_RemovesLaunchAgent()
    {
        var service = new MacOsLaunchAgentAutoStartService(_launchAgents, Label, "/Applications/x.app/Contents/MacOS/x");
        service.Enable();

        service.Disable();

        Assert.That(service.IsEnabled, Is.False);
        Assert.That(File.Exists(PlistFile), Is.False);
    }

    [Test]
    public void Refresh_WhenEnabled_UpdatesProgramPath()
    {
        new MacOsLaunchAgentAutoStartService(_launchAgents, Label, "/old/x").Enable();

        new MacOsLaunchAgentAutoStartService(_launchAgents, Label, "/new/x").Refresh();

        Assert.That(File.ReadAllText(PlistFile), Does.Contain("<string>/new/x</string>").And.Not.Contain("/old/x"));
    }

    [Test]
    public void Refresh_WhenDisabled_DoesNotCreateLaunchAgent()
    {
        new MacOsLaunchAgentAutoStartService(_launchAgents, Label, "/x").Refresh();

        Assert.That(File.Exists(PlistFile), Is.False);
    }
}

[TestFixture]
public class WindowsAutoStartServiceTests
{
    private class FakeRunKey : IRunKey
    {
        public Dictionary<string, string> Values { get; } = new();
        public string? GetValue(string name) => Values.GetValueOrDefault(name);
        public void SetValue(string name, string value) => Values[name] = value;
        public void DeleteValue(string name) => Values.Remove(name);
    }

    [Test]
    public void Enable_AddsQuotedExePathToRunKey()
    {
        var runKey = new FakeRunKey();
        var service = new WindowsAutoStartService(runKey, @"C:\Program Files\CodeMade.Clock\CodeMade.Clock.App.exe");

        service.Enable();

        Assert.That(service.IsEnabled, Is.True);
        Assert.That(runKey.Values["CodeMade Clock"], Is.EqualTo("\"C:\\Program Files\\CodeMade.Clock\\CodeMade.Clock.App.exe\""));
    }

    [Test]
    public void Disable_RemovesRunKeyValue()
    {
        var runKey = new FakeRunKey();
        var service = new WindowsAutoStartService(runKey, @"C:\x.exe");
        service.Enable();

        service.Disable();

        Assert.That(service.IsEnabled, Is.False);
        Assert.That(runKey.Values, Is.Empty);
    }

    [Test]
    public void Refresh_WhenEnabled_UpdatesExePath()
    {
        var runKey = new FakeRunKey();
        new WindowsAutoStartService(runKey, @"C:\old\x.exe").Enable();

        new WindowsAutoStartService(runKey, @"C:\new\x.exe").Refresh();

        Assert.That(runKey.Values["CodeMade Clock"], Is.EqualTo("\"C:\\new\\x.exe\""));
    }

    [Test]
    public void Refresh_WhenDisabled_DoesNotAddValue()
    {
        var runKey = new FakeRunKey();

        new WindowsAutoStartService(runKey, @"C:\x.exe").Refresh();

        Assert.That(runKey.Values, Is.Empty);
    }
}

[TestFixture]
public class AutoStartServiceFactoryTests
{
    private static Func<string, string?> Env(params (string Name, string Value)[] vars) =>
        name => vars.FirstOrDefault(v => v.Name == name).Value;

    [Test]
    public void CreateForLinux_WithoutAppImage_IsNotAvailable()
    {
        var service = AutoStartServiceFactory.CreateForLinux(Env(), "/home/me");

        Assert.That(service.IsSupported, Is.False);
        Assert.That(service.UnavailableReason, Is.Not.Empty);
    }

    [Test]
    public void CreateForLinux_WithAppImage_StartsTheAppImageFromDefaultConfigHome()
    {
        var home = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        try
        {
            var service = AutoStartServiceFactory.CreateForLinux(Env(("APPIMAGE", "/opt/CodeMade.Clock.AppImage")), home);
            service.Enable();

            Assert.That(service.IsSupported, Is.True);
            Assert.That(File.ReadAllLines(Path.Combine(home, ".config", "autostart", "codemade-clock.desktop")),
                Does.Contain("Exec=\"/opt/CodeMade.Clock.AppImage\""));
        }
        finally
        {
            if (Directory.Exists(home)) Directory.Delete(home, true);
        }
    }

    [Test]
    public void CreateForLinux_WithXdgConfigHome_UsesIt()
    {
        var configHome = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        try
        {
            var service = AutoStartServiceFactory.CreateForLinux(
                Env(("APPIMAGE", "/opt/CodeMade.Clock.AppImage"), ("XDG_CONFIG_HOME", configHome)), "/nonexistent-home");
            service.Enable();

            Assert.That(File.Exists(Path.Combine(configHome, "autostart", "codemade-clock.desktop")), Is.True);
        }
        finally
        {
            if (Directory.Exists(configHome)) Directory.Delete(configHome, true);
        }
    }
}
