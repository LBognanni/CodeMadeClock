using System;
using System.Threading.Tasks;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;

namespace CodeMade.Clock.App;

/// <summary>
/// The commands available from the tray menu
/// </summary>
internal sealed record ClockTrayActions(
    Action ToggleOnTop,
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
    private readonly NativeMenuItem _alwaysOnTop;
    private TrayIcon? _icon;
    private TrayIcons? _icons;

    public ClockTray(ClockTrayActions actions)
    {
        _alwaysOnTop = new NativeMenuItem("Always on Top")
        {
            ToggleType = MenuItemToggleType.CheckBox,
            Command = new ActionCommand(actions.ToggleOnTop),
        };

        Menu = new NativeMenu
        {
            _alwaysOnTop,
            new NativeMenuItem("Bigger") { Command = new ActionCommand(actions.Bigger) },
            new NativeMenuItem("Smaller") { Command = new ActionCommand(actions.Smaller) },
            new NativeMenuItemSeparator(),
            new NativeMenuItem("Settings...") { Command = new ActionCommand(actions.ShowSettings) },
            new NativeMenuItem("Exit") { Command = new ActionCommand(actions.Exit) },
        };
    }

    public NativeMenu Menu { get; }

    /// <summary>
    /// Whether the "Always on Top" item is checked
    /// </summary>
    public bool AlwaysOnTop
    {
        get => _alwaysOnTop.IsChecked;
        set => _alwaysOnTop.IsChecked = value;
    }

    /// <summary>
    /// Adds the icon to the tray
    /// </summary>
    public void Show(Application application, WindowIcon? icon)
    {
        _icon = new TrayIcon { Icon = icon, ToolTipText = "CodeMade Clock", Menu = Menu, IsVisible = true };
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

        _icons?.Remove(_icon);
        _icon.Dispose();
        _icon = null;
    }

    private sealed class ActionCommand(Action action) : ICommand
    {
        public event EventHandler? CanExecuteChanged { add { } remove { } }
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter) => action();
    }
}
