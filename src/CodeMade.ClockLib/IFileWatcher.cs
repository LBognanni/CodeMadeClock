namespace CodeMade.ClockLib;

/// <summary>
/// Interface for file watching functionality.
/// </summary>
public interface IFileWatcher : IDisposable
{
    /// <summary>
    /// Starts watching the specified file for changes.
    /// </summary>
    /// <param name="filePath">The path to the file to watch.</param>
    /// <param name="onFileChanged">Action to invoke when the file changes, receiving the file path.</param>
    void StartWatching(string filePath, Action<string> onFileChanged);

    /// <summary>
    /// Stops watching the current file.
    /// </summary>
    void StopWatching();
}
