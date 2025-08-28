using CodeMade.ClockLib;

namespace CodeMade.ClockLib.Tests.TestResources;

/// <summary>
/// Mock implementation of IFileWatcher for testing purposes.
/// </summary>
public class MockFileWatcher : IFileWatcher
{
    private string? _watchedFilePath;
    private Action<string>? _onFileChanged;

    /// <summary>
    /// Gets the currently watched file path.
    /// </summary>
    public string? WatchedFilePath => _watchedFilePath;

    /// <summary>
    /// Gets whether the watcher is currently watching a file.
    /// </summary>
    public bool IsWatching => !string.IsNullOrEmpty(_watchedFilePath);

    /// <summary>
    /// Starts watching the specified file for changes.
    /// </summary>
    /// <param name="filePath">The path to the file to watch.</param>
    /// <param name="onFileChanged">Action to invoke when the file changes, receiving the file path.</param>
    public void StartWatching(string filePath, Action<string> onFileChanged)
    {
        _watchedFilePath = filePath;
        _onFileChanged = onFileChanged;
    }

    /// <summary>
    /// Stops watching the current file.
    /// </summary>
    public void StopWatching()
    {
        _watchedFilePath = null;
        _onFileChanged = null;
    }

    /// <summary>
    /// Simulates a file change event for testing.
    /// </summary>
    /// <param name="filePath">The path of the file that changed.</param>
    public void SimulateFileChange(string filePath)
    {
        _onFileChanged?.Invoke(filePath);
    }

    /// <summary>
    /// Disposes the file watcher.
    /// </summary>
    public void Dispose()
    {
        StopWatching();
    }
}
