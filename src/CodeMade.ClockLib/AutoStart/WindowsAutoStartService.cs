using System.Runtime.Versioning;
using Microsoft.Win32;

namespace CodeMade.ClockLib.AutoStart;

/// <summary>
/// The values of a registry "Run" key, abstracted so the logic can be tested off Windows.
/// </summary>
public interface IRunKey
{
    string? GetValue(string name);
    void SetValue(string name, string value);
    void DeleteValue(string name);
}

/// <summary>
/// Windows: a value under <c>HKCU\Software\Microsoft\Windows\CurrentVersion\Run</c>. No admin rights needed.
/// </summary>
public class WindowsAutoStartService : IAutoStartService
{
    private readonly IRunKey _runKey;
    private readonly string _executablePath;

    public WindowsAutoStartService(IRunKey runKey, string executablePath)
    {
        _runKey = runKey;
        _executablePath = executablePath;
    }

    public bool IsSupported => true;

    public string? UnavailableReason => null;

    public bool IsEnabled => !string.IsNullOrEmpty(_runKey.GetValue(Constants.AppName));

    public void Enable() => _runKey.SetValue(Constants.AppName, $"\"{_executablePath}\"");

    public void Disable() => _runKey.DeleteValue(Constants.AppName);
}

/// <summary>
/// The current user's <c>Run</c> key in the Windows registry.
/// </summary>
[SupportedOSPlatform("windows")]
public class CurrentUserRunKey : IRunKey
{
    private const string KeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";

    public string? GetValue(string name)
    {
        using var key = Registry.CurrentUser.OpenSubKey(KeyPath);
        return key?.GetValue(name) as string;
    }

    public void SetValue(string name, string value)
    {
        using var key = Registry.CurrentUser.CreateSubKey(KeyPath);
        key.SetValue(name, value, RegistryValueKind.String);
    }

    public void DeleteValue(string name)
    {
        using var key = Registry.CurrentUser.OpenSubKey(KeyPath, writable: true);
        key?.DeleteValue(name, throwOnMissingValue: false);
    }
}
