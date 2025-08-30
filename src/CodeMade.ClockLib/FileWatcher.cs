namespace CodeMade.ClockLib;

/// <summary>
/// Implementation of IFileWatcher using FileSystemWatcher.
/// </summary>
public class FileWatcher : IFileWatcher
{
    private FileSystemWatcher? _fileSystemWatcher;
    private string? _currentFilePath;
    private Action<string>? _onFileChanged;

    /// <summary>
    /// Starts watching the specified file for changes.
    /// </summary>
    /// <param name="filePath">The path to the file to watch.</param>
    /// <param name="onFileChanged">Action to invoke when the file changes, receiving the file path.</param>
    public void StartWatching(string filePath, Action<string> onFileChanged)
    {
        StopWatching();
        
        try
        {
            var directory = Path.GetDirectoryName(filePath);
            var fileName = Path.GetFileName(filePath);
            
            if (string.IsNullOrEmpty(directory) || string.IsNullOrEmpty(fileName))
                return;

            _currentFilePath = filePath;
            _onFileChanged = onFileChanged;
            _fileSystemWatcher = new FileSystemWatcher(directory, fileName)
            {
                NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.Size
            };

            _fileSystemWatcher.Changed += OnFileSystemWatcherChanged;
            _fileSystemWatcher.EnableRaisingEvents = true;
        }
        catch (Exception)
        {
            // Swallow exceptions - file watching is not critical functionality
            StopWatching();
        }
    }

    /// <summary>
    /// Stops watching the current file.
    /// </summary>
    public void StopWatching()
    {
        if (_fileSystemWatcher != null)
        {
            _fileSystemWatcher.Dispose();
            _fileSystemWatcher = null;
        }
        _currentFilePath = null;
        _onFileChanged = null;
    }

    /// <summary>
    /// Handles FileSystemWatcher change events.
    /// </summary>
    private void OnFileSystemWatcherChanged(object sender, FileSystemEventArgs e)
    {
        if (_currentFilePath != null && _onFileChanged != null)
        {
            _onFileChanged(_currentFilePath);
        }
    }

    /// <summary>
    /// Disposes the file watcher.
    /// </summary>
    public void Dispose()
    {
        StopWatching();
    }
}
