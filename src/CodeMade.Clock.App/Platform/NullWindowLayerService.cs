using Avalonia.Controls;
using CodeMade.ClockLib;

namespace CodeMade.Clock.App.Platform;

/// <summary>
/// Only sets <see cref="Window.Topmost"/>, for platforms without native support.
/// "On Desktop" behaves like "Normal" there.
/// </summary>
internal sealed class NullWindowLayerService(Window window) : WindowLayerService(window)
{
    protected override void ApplyPosition(ZPositionType position) =>
        Window.Topmost = position == ZPositionType.AlwaysOnTop;
}
