namespace CodeMade.ClockLib.AutoStart;

/// <summary>
/// Starts the clock when the user logs in, using each platform's per-user mechanism.
/// The enabled state is read from the OS rather than from settings, so it stays correct
/// if the user removes the entry elsewhere.
/// </summary>
public interface IAutoStartService
{
    /// <summary>Whether starting at login is available on this platform.</summary>
    bool IsSupported { get; }

    /// <summary>Why starting at login is not available, when <see cref="IsSupported"/> is false.</summary>
    string? UnavailableReason { get; }

    /// <summary>Whether the clock is currently set to start at login.</summary>
    bool IsEnabled { get; }

    /// <summary>Sets the clock to start at login, pointing at the current executable.</summary>
    void Enable();

    /// <summary>Stops the clock from starting at login.</summary>
    void Disable();
}

public static class AutoStartServiceExtensions
{
    /// <summary>
    /// If starting at login is enabled, rewrites the entry with the current executable path,
    /// so it keeps working after the app has been moved.
    /// </summary>
    public static void Refresh(this IAutoStartService service)
    {
        if (service.IsEnabled)
            service.Enable();
    }
}

/// <summary>Used where starting at login is not available.</summary>
public class NullAutoStartService(string reason) : IAutoStartService
{
    public bool IsSupported => false;
    public string? UnavailableReason => reason;
    public bool IsEnabled => false;
    public void Enable() { }
    public void Disable() { }
}
