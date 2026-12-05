using System;
using Avalonia.Controls;
using CodeMade.Clock.App.Platform.Linux;
using CodeMade.Clock.App.Platform.MacOS;
using CodeMade.Clock.App.Platform.Windows;

namespace CodeMade.Clock.App.Platform;

/// <summary>
/// Creates the <see cref="IWindowLayerService"/> for the current platform.
/// </summary>
internal static class WindowLayerServiceFactory
{
    /// <summary>
    /// Creates the service for <paramref name="window"/>, which must have opened so that it has a native handle.
    /// Falls back to <see cref="NullWindowLayerService"/> when the native code can't be used.
    /// </summary>
    public static IWindowLayerService Create(Window window)
    {
        try
        {
            if (window.TryGetPlatformHandle() is { Handle: var handle } platformHandle && handle != IntPtr.Zero)
            {
                if (OperatingSystem.IsWindows())
                    return new WindowsWindowLayerService(window, handle);

                if (OperatingSystem.IsMacOS() && MacOsWindowLayerService.TryCreate(window, platformHandle) is { } macOs)
                    return macOs;

                if (OperatingSystem.IsLinux() && platformHandle.HandleDescriptor == "XID" &&
                    X11WindowLayerService.TryCreate(window, handle) is { } x11)
                    return x11;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Could not set up the window position: {ex}");
        }

        return new NullWindowLayerService(window);
    }
}
