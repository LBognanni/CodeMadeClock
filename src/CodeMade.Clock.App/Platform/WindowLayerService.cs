using Avalonia.Controls;
using CodeMade.ClockLib;

namespace CodeMade.Clock.App.Platform;

/// <summary>
/// What every <see cref="IWindowLayerService"/> shares: remembering the position and bringing the window back.
/// </summary>
internal abstract class WindowLayerService(Window window) : IWindowLayerService
{
    protected Window Window { get; } = window;

    /// <summary>
    /// The position last passed to <see cref="Apply"/>
    /// </summary>
    protected ZPositionType Position { get; private set; } = ZPositionType.AlwaysOnTop;

    public void Apply(ZPositionType position)
    {
        Position = position;
        ApplyPosition(position);
    }

    /// <summary>
    /// Shows and activates the window, then applies the position again: a "Normal" window stays in front
    /// of the other windows, an "On Desktop" one goes back behind them.
    /// </summary>
    public virtual void BringBack()
    {
        if (Window.WindowState == WindowState.Minimized)
            Window.WindowState = WindowState.Normal;
        Window.Show();
        Window.Activate();
        Apply(Position);
    }

    /// <summary>
    /// Moves the window to <paramref name="position"/>
    /// </summary>
    protected abstract void ApplyPosition(ZPositionType position);

    public virtual void Dispose()
    {
    }
}
