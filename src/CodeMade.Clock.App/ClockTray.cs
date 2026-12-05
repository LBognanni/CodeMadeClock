using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using CodeMade.ClockLib;

namespace CodeMade.Clock.App;

/// <summary>
/// The commands available from the tray menu
/// </summary>
internal sealed record ClockTrayActions(
    Action ShowClock,
    Action<ZPositionType> SetPosition,
    Action Bigger,
    Action Smaller,
    Action ShowSettings,
    Action Exit);

/// <summary>
/// System tray / menu bar icon offering the same commands as the window's context menu.
/// If the desktop has no tray, the icon simply does not appear and the window keeps working.
/// </summary>
internal sealed class ClockTray : IDisposable
{
    private readonly Action _showClock;
    private readonly Dictionary<ZPositionType, NativeMenuItem> _positionItems;
    private ZPositionType _position;
    private TrayIcon? _icon;
    private TrayIcons? _icons;

    public ClockTray(ClockTrayActions actions)
    {
        _showClock = actions.ShowClock;
        _positionItems = new Dictionary<ZPositionType, NativeMenuItem>
        {
            [ZPositionType.AlwaysOnTop] = PositionItem("Always on Top", ZPositionType.AlwaysOnTop, actions.SetPosition),
            [ZPositionType.Normal] = PositionItem("Normal", ZPositionType.Normal, actions.SetPosition),
            [ZPositionType.AlwaysOnBottom] = PositionItem("On Desktop", ZPositionType.AlwaysOnBottom, actions.SetPosition),
        };

        Menu = new NativeMenu
        {
            new NativeMenuItem("Show Clock") { Command = new ActionCommand(actions.ShowClock) },
            new NativeMenuItemSeparator(),
            _positionItems[ZPositionType.AlwaysOnTop],
            _positionItems[ZPositionType.Normal],
            _positionItems[ZPositionType.AlwaysOnBottom],
            new NativeMenuItemSeparator(),
            new NativeMenuItem("Bigger") { Command = new ActionCommand(actions.Bigger) },
            new NativeMenuItem("Smaller") { Command = new ActionCommand(actions.Smaller) },
            new NativeMenuItemSeparator(),
            new NativeMenuItem("Settings...") { Command = new ActionCommand(actions.ShowSettings) },
            new NativeMenuItem("Exit") { Command = new ActionCommand(actions.Exit) },
        };
        UpdatePositionItems();
    }

    public NativeMenu Menu { get; }

    /// <summary>
    /// The position whose item is checked
    /// </summary>
    public ZPositionType Position
    {
        get => _position;
        set
        {
            _position = value;
            UpdatePositionItems();
        }
    }

    private static NativeMenuItem PositionItem(string header, ZPositionType position, Action<ZPositionType> setPosition) =>
        new(header)
        {
            ToggleType = MenuItemToggleType.Radio,
            Command = new ActionCommand(() => setPosition(position)),
        };

    private void UpdatePositionItems()
    {
        foreach (var (position, item) in _positionItems)
            item.IsChecked = position == _position;
    }

    /// <summary>
    /// Adds the icon to the tray
    /// </summary>
    public void Show(Application application, WindowIcon? icon)
    {
        _icon = new TrayIcon { Icon = icon, ToolTipText = "CodeMade Clock", Menu = Menu, IsVisible = true };
        // On macOS a click opens the menu instead
        _icon.Clicked += OnIconClicked;
        _icons = TrayIcon.GetIcons(application);
        if (_icons is null)
        {
            _icons = new TrayIcons();
            TrayIcon.SetIcons(application, _icons);
        }

        _icons.Add(_icon);
    }

    /// <summary>
    /// Whether the icon added by <see cref="Show"/> is actually visible to the user
    /// </summary>
    public Task<bool> IsVisibleAsync() =>
        _icon is null ? Task.FromResult(false) : TrayAvailability.CheckAsync(_icon);

    public void Dispose()
    {
        if (_icon is null) return;

        _icon.Clicked -= OnIconClicked;
        _icons?.Remove(_icon);
        _icon.Dispose();
        _icon = null;
    }

    private void OnIconClicked(object? sender, EventArgs e) => _showClock();

    private sealed class ActionCommand(Action action) : ICommand
    {
        public event EventHandler? CanExecuteChanged { add { } remove { } }
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter) => action();
    }
}
