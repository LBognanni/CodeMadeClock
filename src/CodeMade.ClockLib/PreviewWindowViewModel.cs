using System.ComponentModel;
using Avalonia;
using Avalonia.Media;
using Avalonia.Threading;
using CodeMade.ClockLib.Reactive;
using CodeMade.ClockLib.Reactive.Throttling;
using CodeMade.ClockLib.SkinPacks;
using CodeMade.Graphics;
using CodeMade.Graphics.Timed;
using NodaTime;
using SkiaSharp;

namespace CodeMade.ClockLib;

/// <summary>
/// ViewModel for the PreviewWindow that provides properties for skin selection, time display, and background options.
/// Implements ITimeProvider to provide the preview time directly to the ClockCanvas.
/// </summary>
public class PreviewWindowViewModel : ViewModel<PreviewWindowViewModel>, ITimeProvider, IDisposable
{
    private readonly ITimeProvider _timeProvider;
    private readonly IDialogService _dialogService;
    private string? _selectedDirectory;
    private string? _selectedSkin;
    private TimeSpan _previewTime;
    private string? _selectedBackground;
    private string _logText;
    private DisposableWrapper<SKBitmap>? _previewImage;
    private ClockCanvas? _clockCanvas;
    private readonly Dictionary<string, string> _skinFilePaths; // DisplayName -> FilePath
    private IFileReader? _currentFileReader;
    private IFontCache? _currentFontCache;
    private int _previewWidth;
    private int _previewHeight;
    private bool _isUpdatingPreview;
    private readonly IFileWatcher _fileWatcher;

    /// <summary>
    /// Collection of available skin names for the ComboBox.
    /// </summary>
    public List<string> AvailableSkins { get; private set; }

    /// <summary>
    /// Currently selected skin from the dropdown.
    /// </summary>
    public string? SelectedSkin
    {
        get => _selectedSkin;
        set => this.RaiseAndSetIfChanged(ref _selectedSkin, value);
    }

    /// <summary>
    /// Width of the preview image.
    /// </summary>
    public int PreviewWidth
    {
        get => _previewWidth;
        set => this.RaiseAndSetIfChanged(ref _previewWidth, value);
    }

    /// <summary>
    /// Height of the preview image.
    /// </summary>
    public int PreviewHeight
    {
        get => _previewHeight;
        set => this.RaiseAndSetIfChanged(ref _previewHeight, value);
    }

    /// <summary>
    /// Collection of background options for the background ComboBox.
    /// </summary>
    public List<string> BackgroundOptions { get; }

    /// <summary>
    /// Currently selected background option.
    /// </summary>
    public string? SelectedBackground
    {
        get => _selectedBackground;
        set => this.RaiseAndSetIfChanged(ref _selectedBackground, value);
    }

    /// <summary>
    /// Time to display in the preview (bound to TimePicker).
    /// </summary>
    public TimeSpan PreviewTime
    {
        get => _previewTime;
        set => this.RaiseAndSetIfChanged(ref _previewTime, value);
    }

    /// <summary>
    /// Log text for the log TextBox.
    /// </summary>
    public string LogText
    {
        get => _logText;
        set => this.RaiseAndSetIfChanged(ref _logText, value);
    }

    /// <summary>
    /// Preview image to display in the preview panel.
    /// </summary>
    public DisposableWrapper<SKBitmap>? PreviewImage
    {
        get => _previewImage;
        set
        {
            this.RaiseAndSetIfChanged(ref _previewImage, value);
            this.OnPropertyChanged(nameof(PreviewAvaloniaImage));
        }
    }

    /// <summary>
    /// Avalonia image for binding to the preview panel.
    /// </summary>
    public IImage? PreviewAvaloniaImage => PreviewImage.ToAvaloniaImage();

    /// <summary>
    /// Implements ITimeProvider.GetTime() to provide the preview time to the ClockCanvas.
    /// </summary>
    public Instant GetTime()
    {
        // Create a fixed time based on the preview time setting using local timezone
        var today = LocalDate.FromDateTime(DateTime.Today);
        var previewLocalTime = today.At(LocalTime.FromTimeOnly(TimeOnly.FromTimeSpan(_previewTime)));
        return previewLocalTime.InZoneStrictly(DateTimeZoneProviders.Tzdb.GetSystemDefault()).ToInstant();
    }

    public PreviewWindowViewModel(ITimeProvider timeProvider, IDialogService dialogService, string file) 
        : this(timeProvider, dialogService, file, new FileWatcher())
    {
    }

    public PreviewWindowViewModel(ITimeProvider timeProvider, IDialogService dialogService, string file, IFileWatcher fileWatcher)
    {
        _timeProvider = timeProvider;
        _dialogService = dialogService;
        _fileWatcher = fileWatcher;
        _logText = string.Empty;
        _previewTime = new TimeSpan(10, 10, 25); // Default to 10:10:25
        _skinFilePaths = new Dictionary<string, string>();

        AvailableSkins = new List<string>();
        BackgroundOptions = new List<string>
        {
            "Transparent",
            "Light Gray",
            "Dark Gray", 
            "Black",
            "White"
        };

        _selectedBackground = "Transparent";
        _previewWidth = 300;
        _previewHeight = 300;
        
        var initialDirectory = Path.GetDirectoryName(file);
        
        if (!string.IsNullOrEmpty(initialDirectory))
        {
            LoadSkinsFromDirectory(initialDirectory);
        }

        SelectedSkin = Path.GetFileNameWithoutExtension(file);
        
        // Set up reactive updates for preview when relevant properties change
        this.WhenAnyChanges(
            x => x.PreviewTime, 
            x => x.SelectedBackground,
            x => x.PreviewWidth,
            x => x.PreviewHeight,
            ((Action)UpdatePreview).WithUIThrottling(TimeSpan.FromMilliseconds(100)));

        // Set up reactive updates for loading selected skin
        this.WhenAnyChanges(
            x => x.SelectedSkin,
            ((Action)LoadSelectedSkin).WithUIThrottling(TimeSpan.FromMilliseconds(200)));

        LoadSelectedSkin();
        LogMessage("Preview window initialized");
    }

    /// <summary>
    /// Loads skins from the specified directory.
    /// </summary>
    private void LoadSkinsFromDirectory(string directory)
    {
        AvailableSkins.Clear();
        _skinFilePaths.Clear();
        
        try
        {
            if (!Directory.Exists(directory))
            {
                LogMessage($"Directory does not exist: {directory}", LogLevel.Warning);
                return;
            }

            // Look for JSON files that might be skin definitions
            var jsonFiles = Directory.GetFiles(directory, "*.json", SearchOption.AllDirectories);
            
            foreach (var file in jsonFiles)
            {
                try
                {
                    var fileName = Path.GetFileNameWithoutExtension(file);
                    _skinFilePaths[fileName] = file;
                    AvailableSkins.Add(fileName);
                }
                catch (Exception ex)
                {
                    LogMessage($"Error processing file '{file}': {ex.Message}", LogLevel.Warning);
                }
            }

            if (AvailableSkins.Count > 0)
            {
                SelectedSkin = AvailableSkins[0];
                LogMessage($"Loaded {AvailableSkins.Count} skin files from {directory}");
            }
            else
            {
                LogMessage($"No skin files found in {directory}", LogLevel.Warning);
            }

            _selectedDirectory = directory;
        }
        catch (Exception ex)
        {
            LogMessage($"Error loading skins from directory '{directory}': {ex.Message}", LogLevel.Error);
        }
    }

    /// <summary>
    /// Loads the selected skin and updates the preview.
    /// </summary>
    private void LoadSelectedSkin()
    {
        if (string.IsNullOrEmpty(_selectedSkin))
        {
            return;
        }

        try
        {
            if (!_skinFilePaths.TryGetValue(_selectedSkin, out var filePath))
            {
                LogMessage($"Could not find skin: {_selectedSkin}", LogLevel.Warning);
                return;
            }

            // Create file reader and font cache if needed
            var directory = Path.GetDirectoryName(filePath) ?? string.Empty;
            _currentFileReader = new CombinedFileReader(directory);
            _currentFontCache ??= new FontCache(_currentFileReader);
            _fileWatcher.StartWatching(filePath, _ => LoadSelectedSkin());

            // Load the canvas directly from the JSON file
            var canvas = Canvas.Load(filePath, _currentFileReader, _currentFontCache);
            
            if (canvas != null)
            {
                _clockCanvas = new ClockCanvas(this, canvas); // Use this as the time provider
                LogMessage($"Loaded skin: {_selectedSkin}");
                
                UpdatePreview();
            }
            else
            {
                LogMessage($"Failed to load skin canvas: {_selectedSkin}", LogLevel.Warning);
            }
        }
        catch (Exception ex)
        {
            LogMessage($"Error loading skin '{_selectedSkin}': {ex.Message}", LogLevel.Error);
        }
    }

    /// <summary>
    /// Updates the preview image based on current settings.
    /// </summary>
    private void UpdatePreview()
    {
        if (_clockCanvas == null || _isUpdatingPreview)
            return;

        try
        {
            _isUpdatingPreview = true;
            
            // Update the canvas with the current preview time (GetTime() will be called)
            _clockCanvas.Update();

            // Calculate optimal width based on desired PreviewHeight
            var canvasAspectRatio = (double)_clockCanvas.Width / _clockCanvas.Height;
            var targetWidth = (int)(PreviewHeight * canvasAspectRatio);
            
            // Use the smaller of targetWidth or PreviewWidth to respect both constraints
            var actualWidth = Math.Min(targetWidth, PreviewWidth);
            
            // Generate the preview image
            var bitmap = _clockCanvas.Draw(actualWidth);
            
            // Apply background if not transparent
            if (_selectedBackground != "Transparent")
            {
                bitmap = ApplyBackground(bitmap, _selectedBackground);
            }

            var oldImage = _previewImage;
            PreviewImage = bitmap.Wrap();
            oldImage?.Dispose();

            LogMessage("Preview updated");
        }
        catch (Exception ex)
        {
            LogMessage($"Error updating preview: {ex.Message}", LogLevel.Error);
        }
        finally
        {
            _isUpdatingPreview = false;
        }
    }

    /// <summary>
    /// Applies a background color to the bitmap.
    /// </summary>
    private static SKBitmap ApplyBackground(SKBitmap originalBitmap, string? background)
    {
        var backgroundColor = GetBackgroundColor(background);
        if (backgroundColor == SKColors.Transparent)
            return originalBitmap;

        var newBitmap = new SKBitmap(originalBitmap.Width, originalBitmap.Height);
        using var canvas = new SKCanvas(newBitmap);
        
        canvas.Clear(backgroundColor);
        canvas.DrawBitmap(originalBitmap, 0, 0);
        
        return newBitmap;
    }

    /// <summary>
    /// Converts background name to SKColor.
    /// </summary>
    private static SKColor GetBackgroundColor(string? background) => background switch
    {
        "Light Gray" => SKColors.LightGray,
        "Dark Gray" => SKColors.DarkGray,
        "Black" => SKColors.Black,
        "White" => SKColors.White,
        _ => SKColors.Transparent
    };

    /// <summary>
    /// Command to browse for a folder containing skin files.
    /// </summary>
    public async Task BrowseForFolderAsync()
    {
        try
        {
            var result = await _dialogService.ShowOpenFileDialogAsync(
                "Select Skin File", 
                "JSON files|*.json");

            if (!string.IsNullOrEmpty(result))
            {
                if (File.Exists(result))
                {
                    // If a file was selected, load its directory
                    var directory = Path.GetDirectoryName(result);
                    if (!string.IsNullOrEmpty(directory))
                    {
                        LoadSkinsFromDirectory(directory);
                        
                        // Select the chosen file
                        var fileName = Path.GetFileNameWithoutExtension(result);
                        if (AvailableSkins.Contains(fileName))
                        {
                            SelectedSkin = fileName;
                        }
                    }
                }
                else if (Directory.Exists(result))
                {
                    // If a directory was selected, load all skins from it
                    LoadSkinsFromDirectory(result);
                }
                
                LogMessage($"Loaded skins from: {result}");
            }
        }
        catch (Exception ex)
        {
            LogMessage($"Error browsing for folder: {ex.Message}", LogLevel.Error);
        }
    }

    /// <summary>
    /// Logs a message to the log text area.
    /// </summary>
    private void LogMessage(string message, LogLevel level = LogLevel.Info)
    {
        var timestamp = DateTime.Now.ToString("HH:mm:ss");
        var levelPrefix = level switch
        {
            LogLevel.Warning => "[WARN]",
            LogLevel.Error => "[ERROR]",
            _ => "[INFO]"
        };
        
        var formattedMessage = $"{timestamp} {levelPrefix} {message}";
        
        if (string.IsNullOrEmpty(_logText))
        {
            LogText = formattedMessage;
        }
        else
        {
            LogText += Environment.NewLine + formattedMessage;
        }
    }

    public new void Dispose()
    {
        _fileWatcher.Dispose();
        _previewImage?.Dispose();
        _previewImage = null;
        _currentFontCache?.Dispose();
        _currentFontCache = null;
        base.Dispose();
    }

  public void UpdatePreviewSize(int width, int height)
  {
      _previewWidth = width;
      PreviewHeight = height;
  }

  /// <summary>
  /// Log levels for categorizing log messages.
  /// </summary>
  private enum LogLevel
    {
        Info,
        Warning,
        Error
    }
}
