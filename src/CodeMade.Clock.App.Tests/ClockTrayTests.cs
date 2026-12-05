using Avalonia.Controls;
using CodeMade.ClockLib;

namespace CodeMade.Clock.App.Tests;

[TestFixture]
public class ClockTrayTests
{
    private readonly List<string> _calls = new();

    [SetUp]
    public void SetUp() => _calls.Clear();

    private ClockTray CreateTray() => new(new ClockTrayActions(
        ShowClock: () => _calls.Add("show"),
        SetPosition: position => _calls.Add($"position {position}"),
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

        Assert.That(entries, Is.EqualTo(new[]
        {
            "Show Clock", "---",
            "Always on Top", "Normal", "On Desktop", "---",
            "Bigger", "Smaller", "---",
            "Settings...", "Exit",
        }));
    }

    [TestCase("Show Clock", "show")]
    [TestCase("Always on Top", "position AlwaysOnTop")]
    [TestCase("Normal", "position Normal")]
    [TestCase("On Desktop", "position AlwaysOnBottom")]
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

    [TestCase(ZPositionType.AlwaysOnTop, "Always on Top")]
    [TestCase(ZPositionType.Normal, "Normal")]
    [TestCase(ZPositionType.AlwaysOnBottom, "On Desktop")]
    public void Position_ChecksExactlyOneItem(ZPositionType position, string expectedHeader)
    {
        using var tray = CreateTray();
        var items = new[] { "Always on Top", "Normal", "On Desktop" }.Select(header => Item(tray, header)).ToList();
        Assert.That(items.Select(item => item.ToggleType), Is.All.EqualTo(MenuItemToggleType.Radio));

        // Start from a different position, so that every case is a change
        tray.Position = position == ZPositionType.Normal ? ZPositionType.AlwaysOnBottom : ZPositionType.Normal;
        tray.Position = position;

        Assert.That(tray.Position, Is.EqualTo(position));
        Assert.That(items.Where(item => item.IsChecked).Select(item => item.Header), Is.EqualTo(new[] { expectedHeader }));
    }
}
