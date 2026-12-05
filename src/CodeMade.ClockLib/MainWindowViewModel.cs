using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using CodeMade.ClockLib.LocationMoving;
using CodeMade.ClockLib.Reactive;
using CodeMade.ClockLib.Reactive.Throttling;
using CodeMade.ClockLib.SkinPacks;
using CodeMade.Graphics.Timed;
using SkiaSharp;

namespace CodeMade.ClockLib;

public class MainWindowViewModel : ViewModel<MainWindowViewModel>, IDisposable
{
    private readonly ISettings _settings;
    private readonly SkinPackCollection _skinpacks;
    private readonly ITimeProvider _timer;
    private readonly ILocationFixer _locationFixer;
    private IFontCache? _fontCache;
    private FileReader? _fileReader;
    private IScreenProvider _screenProvider;

    private ClockCanvas? _canvas;
    private ClockCanvas? _renderCanvas;

    private int _width = 256;
    private int _height = 256;
    private DisposableWrapper<SKBitmap>? _image;
    private PixelPoint _position;

    public int Width 
    { 
        get => _width; 
        set => this.RaiseAndSetIfChanged(ref _width, value); 
    }
    
    public int Height 
    { 
        get => _height; 
        set => this.RaiseAndSetIfChanged(ref _height, value); 
    }
    
    public DisposableWrapper<SKBitmap>? Image
    {
        get => _image;
        set
        {
            this.RaiseAndSetIfChanged(ref _image, value);
            this.OnPropertyChanged(nameof(AvaImage));
        }
    }

    public IImage? AvaImage => Image.ToAvaloniaImage();

    public PixelPoint WindowPosition
    {
        get => _position;
        set => this.RaiseAndSetIfChanged(ref _position, value);
    }

    private ZPositionType _zPosition;

    /// <summary>
    /// Where the clock sits among the other windows
    /// </summary>
    public ZPositionType Position
    {
        get => _zPosition;
        set
        {
            if (!RaiseAndSetIfChanged(ref _zPosition, value)) return;
            OnPropertyChanged(nameof(IsAlwaysOnTop));
            OnPropertyChanged(nameof(IsNormal));
            OnPropertyChanged(nameof(IsOnDesktop));
        }
    }

    /// <summary>Whether the clock is in front of all other windows</summary>
    public bool IsAlwaysOnTop => _zPosition == ZPositionType.AlwaysOnTop;

    /// <summary>Whether the clock is an ordinary window</summary>
    public bool IsNormal => _zPosition == ZPositionType.Normal;

    /// <summary>Whether the clock is behind all other windows</summary>
    public bool IsOnDesktop => _zPosition == ZPositionType.AlwaysOnBottom;

    /// <summary>
    /// Moves the clock in front of, among or behind the other windows
    /// </summary>
    public void SetPosition(ZPositionType position) => Position = position;

    public static MainWindowViewModel Create(IPathsProvider pathsProvider, IScreenProvider screens, string? skinOverride = null)
    {
        var settingsPath = pathsProvider.GetSettingsPath();
        Console.WriteLine($"Settings path: {settingsPath}");
        var settings = CodeMade.ClockLib.Settings.Load(settingsPath);
        var fallbackPath = Path.Combine(pathsProvider.GetCurrentPath(), "clocks");
        var skinPacksPath = pathsProvider.GetSkinPacksPath();
        Console.WriteLine($"SkinPacksPath: {skinPacksPath}");
        var skinPacks = SkinPackCollection.Load(skinPacksPath, fallbackPath,
            new Type[] { });
        var timer = new SystemTimeProvider();
        return new MainWindowViewModel(settings, skinPacks, timer, new LocationFixer(screens), screens, skinOverride: skinOverride, timeProvider: timer, scheduler: new ThrottleService(new AvaloniaDispatcher(), timer));
    }

    public MainWindowViewModel(ISettings settings, SkinPackCollection skinpacks, ITimeProvider timer,
        ILocationFixer locationFixer, IScreenProvider screenProvider, string? skinOverride = null, IThrottleService? scheduler = null,
        int throttleTimeInMs = 500, IDelayProvider? timeProvider = null, params Type[] knownTypes)
    {
        _settings = settings;
        _skinpacks = skinpacks;
        _timer = timer;
        _locationFixer = locationFixer;
        _screenProvider = screenProvider;
        scheduler ??= ThrottleServiceProvider.Instance;
        _zPosition = _settings.ZPosition;

        LoadSkin(skinOverride, knownTypes);
        LoadSize();

        this.WhenAnyChanges(
            x => x.Width, x => x.Height,
            ((Action)ForceUpdateImage).WithUIThrottling(TimeSpan.FromMilliseconds(throttleTimeInMs), scheduler));


        this.WhenAnyChanges(x => x.Width, x => x.Height, x => x.WindowPosition, x => x.Position,
            ((Action)UpdateSettings).WithUIThrottling(TimeSpan.FromMilliseconds(throttleTimeInMs), scheduler));

        this.Every(TimeSpan.FromMilliseconds(250), UpdateImage, timeProvider: timeProvider);
    }
    
    private void UpdateSettings()
    {
        _settings.Size = new Size(_width, _height);
        _settings.Location = new  Point(_position.X, _position.Y);
        _settings.ZPosition = _zPosition;
        _settings.Save();
    }
    
    public ISettings Settings => _settings;
    public SkinPackCollection SkinPacks => _skinpacks;
    
    private object _locker = new object();
    
    public void ForceUpdateImage()
    {
        lock (_locker)
        {
            _renderCanvas = null;
            UpdateImage();
        }
    }

    private void LoadSize()
    {
        if (_settings.HasSettings)
        {
            Width = _settings.Size.Width;
            Height = _settings.Size.Height;
            var pos = _locationFixer.FixLocation(_settings.Location, _settings.Size);
            WindowPosition = new PixelPoint(pos.X, pos.Y);
        }
        else
        {
            Width = 256;
            Height = 256;
        }
    }

    private float _renderScaling = 1f;

    public void UpdateRenderScaling(float scaling)
    {
        if (Math.Abs(scaling - _renderScaling) > 0.01f)
        {
            _renderScaling = scaling;
            ForceUpdateImage();
        }
    }

    private float GetCurrentScaling() => _renderScaling;

    private void UpdateImage()
    {
        if (_canvas == null)
        {
            throw new Exception("Bug: Can't update a null canvas.");
        }

        var scale = GetCurrentScaling();
        var renderWidth = (int)(Width * scale);

        _renderCanvas ??= _canvas.OptimizeFor(renderWidth);
        _renderCanvas.Update();

        var oldImage = _image;
        var image = _renderCanvas.Draw(renderWidth).Wrap();
        Image = image;
        _height = (int)(image.Get().Height / scale);
        oldImage?.Dispose();
    }

    private void UpdateFileReader(string path)
    {
        if (_fileReader == null || _fileReader.StartingPath != path)
        {
            _fileReader = new FileReader(path);
            _fontCache = new FontCache(_fileReader);
        }
    }
    
    public void LoadSkin(string? skinOverride, Type[] knownTypes)
    {
        Canvas canvas;
        if (string.IsNullOrEmpty(skinOverride) || !File.Exists(skinOverride))
        {
            var skin = _skinpacks.Find(_settings.SelectedSkinpack)?.Skins
                .FirstOrDefault(s => s.Name.Equals(_settings.SelectedSkin, StringComparison.OrdinalIgnoreCase)) ??
                       _skinpacks.DefaultSkin;
            canvas = skin.Canvas ?? throw new Exception("Canvas not found.");
        }
        else
        {
            UpdateFileReader(Path.GetDirectoryName(skinOverride)!);
            canvas = Canvas.Load(skinOverride, _fileReader!, _fontCache!, knownTypes);
        }
        _canvas = new ClockCanvas(_timer, canvas);
        _renderCanvas = null;
    }

    /// <summary>
    /// Updates the currently displayed skin to match the current settings.
    /// </summary>
    public void UpdateSkinFromSettings()
    {
        LoadSkin(null, new Type[] { });
        ForceUpdateImage();
    }


    private void UpdateSize(double multiplier)
    {
        Width = (int)(Width * multiplier);
        Height = (int)(Height * multiplier);
    }

    public void Bigger() => UpdateSize(1.25);
    public void Smaller() => UpdateSize(0.8);

    public new void Dispose()
    {
        _image?.Dispose();
        _image = null;
        base.Dispose();
    }
}
