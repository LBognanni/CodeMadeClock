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
    private readonly IDialogService _dialogService;
    private readonly ITimeProvider _timeProvider;
    private bool _useCurrentTime;
    private string? _selectedSkin;
    private TimeSpan _previewTime;
    private string? _selectedBackground;
    private string _logText;
    private DisposableWrapper<SKBitmap>? _previewImage;
    private ClockCanvas? _clockCanvas;
    private readonly Dictionary<string, string> _skinFilePaths; // DisplayName -> FilePath
    private IFileReader? _currentFileReader;
    private IFontCache? _currentFontCache;
    private double _previewWidth;
    private double _previewHeight;
    private bool _isUpdatingPreview;
    private readonly IFileWatcher _fileWatcher;
    private bool _drawOptimized;
    private List<string> _availableSkins;

    /// <summary>
    /// Collection of available skin names for the ComboBox.
    /// </summary>
    public IReadOnlyList<string> AvailableSkins
    {
        get => _availableSkins;
        private set => this.RaiseAndSetIfChanged(ref _availableSkins, value.ToList());
    }

    /// <summary>
    /// Currently selected skin from the dropdown.
    /// </summary>
    public string? SelectedSkin
    {
        get => _selectedSkin;
        set => this.RaiseAndSetIfChanged(ref _selectedSkin, value);
    }

    /// <summary>
    /// Width of the area available for the preview, in device-independent units.
    /// </summary>
    public double PreviewWidth
    {
        get => _previewWidth;
        set => this.RaiseAndSetIfChanged(ref _previewWidth, value);
    }

    /// <summary>
    /// Height of the area available for the preview, in device-independent units.
    /// </summary>
    public double PreviewHeight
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
    /// When true, the preview shows the current time instead of <see cref="PreviewTime"/>.
    /// Off by default: 10:10:25 makes for the nicest-looking preview.
    /// </summary>
    public bool UseCurrentTime
    {
        get => _useCurrentTime;
        set => this.RaiseAndSetIfChanged(ref _useCurrentTime, value);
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
            this.OnPropertyChanged(nameof(PreviewDisplayWidth));
            this.OnPropertyChanged(nameof(PreviewDisplayHeight));
        }
    }

    public bool DrawOptimized
    {
        get => _drawOptimized;
        set => this.RaiseAndSetIfChanged(ref _drawOptimized, value);
    }

    /// <summary>
    /// Width to display the preview at, in device-independent units, so that each bitmap
    /// pixel maps to exactly one device pixel.
    /// </summary>
    public double PreviewDisplayWidth => (_previewImage?.Get().Width ?? 0) / (double)_scaling;

    /// <summary>
    /// Height to display the preview at, in device-independent units, so that each bitmap
    /// pixel maps to exactly one device pixel.
    /// </summary>
    public double PreviewDisplayHeight => (_previewImage?.Get().Height ?? 0) / (double)_scaling;

    /// <summary>
    /// Avalonia image for binding to the preview panel.
    /// </summary>
    public IImage? PreviewAvaloniaImage => PreviewImage.ToAvaloniaImage();

    /// <summary>
    /// Implements ITimeProvider.GetTime() to provide the preview time to the ClockCanvas:
    /// either the fixed <see cref="PreviewTime"/> or, with <see cref="UseCurrentTime"/>, the current time.
    /// </summary>
    public Instant GetTime()
    {
        if (_useCurrentTime)
        {
            return _timeProvider.GetTime();
        }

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
        _dialogService = dialogService;
        _timeProvider = timeProvider;
        _fileWatcher = fileWatcher;
        _logText = string.Empty;
        _previewTime = new TimeSpan(10, 10, 25); // Default to 10:10:25
        _skinFilePaths = new Dictionary<string, string>();

        _availableSkins = new List<string>();
        BackgroundOptions = new List<string>
        {
            "Transparent",
            "LightGray",
            "DarkGray", 
            "Black",
            "White"
        };

        _selectedBackground = "Transparent";
        _previewWidth = 300;
        _previewHeight = 300;
        
        if (Directory.Exists(file))
        {
            // A directory was given: show its skins, starting with the first one
            LoadSkinsFromDirectory(file);
        }
        else
        {
            var initialDirectory = Path.GetDirectoryName(file);

            if (!string.IsNullOrEmpty(initialDirectory))
            {
                LoadSkinsFromDirectory(initialDirectory);
            }

            SelectedSkin = Path.GetFileNameWithoutExtension(file);
        }
        
        // Set up reactive updates for preview when relevant properties change
        this.WhenAnyChanges(
            x => x.PreviewTime,
            x => x.SelectedBackground,
            x => x.PreviewWidth,
            x => x.PreviewHeight,
            x => x.DrawOptimized,
            x => x.Scaling,
            ((Action)UpdatePreview).WithUIThrottling(TimeSpan.FromMilliseconds(100)));
        this.WhenAnyChanges(
            x => x.UseCurrentTime,
            ((Action)UpdatePreview).WithUIThrottling(TimeSpan.FromMilliseconds(100)));

        // Set up reactive updates for loading selected skin
        this.WhenAnyChanges(
            x => x.SelectedSkin,
            ((Action)LoadSelectedSkin).WithUIThrottling(TimeSpan.FromMilliseconds(200)));

        LoadSelectedSkin();
        LogMessage("Preview window initialized");
    }

    private float _scaling = 1;
    
    public float Scaling
    {
        get => _scaling;
        set => this.RaiseAndSetIfChanged(ref _scaling, value);
    }

    /// <summary>
    /// Loads skins from the specified directory.
    /// </summary>
    private void LoadSkinsFromDirectory(string directory)
    {
        var availableSkins = new List<string>();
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
                    availableSkins.Add(fileName);
                }
                catch (Exception ex)
                {
                    LogMessage($"Error processing file '{file}': {ex.Message}", LogLevel.Warning);
                }
            }

            if (availableSkins.Count > 0)
            {
                AvailableSkins = availableSkins;
                SelectedSkin = availableSkins[0];
                LogMessage($"Loaded {availableSkins.Count} skin files from {directory}");
            }
            else
            {
                LogMessage($"No skin files found in {directory}", LogLevel.Warning);
            }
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
            _currentFontCache = new FontCache(_currentFileReader);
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
            
            var actualWidth = GetPreviewPixelWidth(PreviewWidth, PreviewHeight, Scaling, _clockCanvas.Width, _clockCanvas.Height);
            if (actualWidth <= 0)
                return;
            
            // Generate the preview image
            var bitmap = _drawOptimized switch
            {
                false => _clockCanvas.Draw(actualWidth),
                true => _clockCanvas.OptimizeFor(actualWidth).Draw(actualWidth)
            };
            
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
    /// Redraws the preview, e.g. to bring it up to date when showing the current time.
    /// </summary>
    public void RefreshPreview() => UpdatePreview();

    /// <summary>
    /// Encodes the current preview image as PNG.
    /// </summary>
    /// <returns>The PNG bytes, or null if there is no preview image.</returns>
    public byte[]? GetPreviewPng()
    {
        if (_previewImage is null or { IsDisposed: true })
            return null;

        using var data = _previewImage.Get().Encode(SKEncodedImageFormat.Png, 100);
        return data?.ToArray();
    }

    /// <summary>
    /// Saves the current preview image as a PNG next to the selected skin file
    /// (e.g. <c>skin.json</c> is saved as <c>skin.png</c>).
    /// </summary>
    /// <returns>The path of the saved file, or null if nothing was saved.</returns>
    public string? SavePreview()
    {
        try
        {
            if (string.IsNullOrEmpty(_selectedSkin) || !_skinFilePaths.TryGetValue(_selectedSkin, out var skinPath))
            {
                LogMessage("No skin selected, nothing to save", LogLevel.Warning);
                return null;
            }

            var png = GetPreviewPng();
            if (png == null)
            {
                LogMessage("No preview image to save", LogLevel.Warning);
                return null;
            }

            var pngPath = Path.ChangeExtension(skinPath, "png");
            File.WriteAllBytes(pngPath, png);
            LogMessage($"Saved preview to {pngPath}");
            return pngPath;
        }
        catch (Exception ex)
        {
            LogMessage($"Error saving preview: {ex.Message}", LogLevel.Error);
            return null;
        }
    }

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

    /// <summary>
    /// Sets the area available for the preview, in device-independent units.
    /// </summary>
    public void UpdatePreviewSize(double width, double height)
    {
        PreviewWidth = width;
        PreviewHeight = height;
    }

    /// <summary>
    /// Calculates the width in device pixels at which to render a canvas so that it fits the
    /// preview area while keeping its aspect ratio. Rounds once, in device pixels, so the
    /// rendered bitmap can be displayed without resampling.
    /// </summary>
    public static int GetPreviewPixelWidth(double areaWidth, double areaHeight, double scaling, int canvasWidth, int canvasHeight)
    {
        if (canvasWidth <= 0 || canvasHeight <= 0)
            return 0;

        // Layout rounding puts the area on whole device pixels; Round absorbs floating point error
        var areaPixelWidth = (int)Math.Round(areaWidth * scaling);
        var areaPixelHeight = (int)Math.Round(areaHeight * scaling);

        // Widest width whose height (as Canvas.Draw computes it) still fits the area
        var heightLimitedWidth = (int)Math.Floor(areaPixelHeight * (double)canvasWidth / canvasHeight);

        return Math.Max(0, Math.Min(areaPixelWidth, heightLimitedWidth));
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
