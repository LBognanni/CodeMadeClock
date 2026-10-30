using Avalonia.Controls;

namespace CodeMade.Clock.App.Tests;

[TestFixture]
public class ClockTrayTests
{
    private readonly List<string> _calls = new();

    [SetUp]
    public void SetUp() => _calls.Clear();

    private ClockTray CreateTray() => new(new ClockTrayActions(
        ToggleOnTop: () => _calls.Add("on top"),
        Bigger: () => _calls.Add("bigger"),
        Smaller: () => _calls.Add("smaller"),
        ShowSettings: () => _calls.Add("settings"),
        Exit: () => _calls.Add("exit")));

    private static NativeMenuItem Item(ClockTray tray, string header) =>
        tray.Menu.Items.OfType<NativeMenuItem>().Single(item => item.Header == header);

    [Test]
    public void Menu_MirrorsTheWindowContextMenu()
    {
        using var tray = CreateTray();

        var entries = tray.Menu.Items.Select(item =>
            item is NativeMenuItemSeparator ? "---" : ((NativeMenuItem)item).Header);

        Assert.That(entries, Is.EqualTo(new[] { "Always on Top", "Bigger", "Smaller", "---", "Settings...", "Exit" }));
    }

    [TestCase("Always on Top", "on top")]
    [TestCase("Bigger", "bigger")]
    [TestCase("Smaller", "smaller")]
    [TestCase("Settings...", "settings")]
    [TestCase("Exit", "exit")]
    public void MenuItem_WhenInvoked_RunsItsAction(string header, string expectedCall)
    {
        using var tray = CreateTray();

        Item(tray, header).Command!.Execute(null);

        Assert.That(_calls, Is.EqualTo(new[] { expectedCall }));
    }

    [Test]
    public void AlwaysOnTop_UpdatesTheCheckMark()
    {
        using var tray = CreateTray();
        var item = Item(tray, "Always on Top");
        Assert.That(item.ToggleType, Is.EqualTo(MenuItemToggleType.CheckBox));
        Assert.That(item.IsChecked, Is.False);

        tray.AlwaysOnTop = true;

        Assert.That(item.IsChecked, Is.True);
    }
}
