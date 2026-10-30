using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using Tmds.DBus.Protocol;

namespace CodeMade.Clock.App;

/// <summary>
/// Works out whether a tray icon is really on screen. Creating a <see cref="TrayIcon"/> is not
/// enough: Linux desktops without a StatusNotifier host accept the icon but never display it.
/// </summary>
internal static class TrayAvailability
{
    private static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(3);

    public static Task<bool> CheckAsync(TrayIcon icon) =>
        CheckAsync(icon.NativeMenuExporter is not null, OperatingSystem.IsLinux(), HasLinuxHostAsync);

    /// <summary>
    /// Answers false whenever the tray can't be confirmed
    /// </summary>
    internal static async Task<bool> CheckAsync(bool hasBackend, bool isLinux, Func<Task<bool>> hasLinuxHost,
        TimeSpan? timeout = null)
    {
        if (!hasBackend) return false;
        if (!isLinux) return true;

        try
        {
            return await Task.Run(hasLinuxHost).WaitAsync(timeout ?? DefaultTimeout);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Could not confirm the system tray: {ex.Message}");
            return false;
        }
    }

    private static async Task<bool> HasLinuxHostAsync()
    {
        if (string.IsNullOrEmpty(DBusAddress.Session)) return false;

        using var connection = new DBusConnection(new DBusConnectionOptions(DBusAddress.Session) { AutoConnect = false });
        await connection.ConnectAsync();
        return await connection.CallMethodAsync(CreateHostQuery(connection), static (message, _) =>
        {
            var reader = message.GetBodyReader();
            reader.ReadSignature("b"); // Properties.Get returns a variant
            return reader.ReadBool();
        });
    }

    private static MessageBuffer CreateHostQuery(DBusConnection connection)
    {
        using var writer = connection.GetMessageWriter();
        writer.WriteMethodCallHeader(destination: "org.kde.StatusNotifierWatcher", path: "/StatusNotifierWatcher",
            @interface: "org.freedesktop.DBus.Properties", member: "Get", signature: "ss");
        writer.WriteString("org.kde.StatusNotifierWatcher");
        writer.WriteString("IsStatusNotifierHostRegistered");
        return writer.CreateMessage();
    }
}
