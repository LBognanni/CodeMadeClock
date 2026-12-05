using System;
using CodeMade.ClockLib;

namespace CodeMade.Clock.App.Platform;

/// <summary>
/// Keeps a window in front of, among or behind the other windows.
/// Avalonia only offers <see cref="Avalonia.Controls.Window.Topmost"/>, so going behind needs native code per platform.
/// </summary>
internal interface IWindowLayerService : IDisposable
{
    /// <summary>
    /// Puts the window on top of all other windows, among them, or behind them.
    /// </summary>
    void Apply(ZPositionType position);

    /// <summary>
    /// Shows the window after "Show desktop" hid it, then applies the current position again.
    /// </summary>
    void BringBack();
}
