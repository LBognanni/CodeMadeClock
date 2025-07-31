using System.Reactive.Concurrency;
using System.Reactive.Linq;
using CodeMade.ClockLib.LocationMoving;
using CodeMade.ClockLib.Reactive;
using CodeMade.ClockLib.Reactive.Throttling;
using CodeMade.ClockLib.SkinPacks;
using CodeMade.Graphics.Timed;
using SkiaSharp;
using ITimer = CodeMade.Graphics.Timed.ITimer;

namespace CodeMade.ClockLib;

public class frmClockViewModel : ViewModel<frmClockViewModel>, IDisposable
{
    private readonly ISettings _settings;
    private readonly SkinPackCollection _skinpacks;
    private readonly ITimer _timer;
    private readonly ILocationFixer _locationFixer;

    private ClockCanvas? _canvas;
    private ClockCanvas? _renderCanvas;

    private Size _size;
    private SKBitmap? _image;
    private Point _location;

    public Size Size 
    { 
        get => _size; 
        set => this.RaiseAndSetIfChanged(ref _size, value); 
    }
    
    public SKBitmap? Image 
    { 
        get => _image; 
        set => this.RaiseAndSetIfChanged(ref _image, value); 
    }
    public Point Location 
    { 
        get => _location; 
        set => this.RaiseAndSetIfChanged(ref _location, value); 
    }

    public frmClockViewModel(ISettings settings, SkinPackCollection skinpacks, ITimer timer,
        ILocationFixer locationFixer, string? skinOverride = null, IThrottleService? scheduler = null,
        int throttleTimeInMs = 500, ITimeProvider? timeProvider = null, params Type[] knownTypes)
    {
        _settings = settings;
        _skinpacks = skinpacks;
        _timer = timer;
        _location = new Point(0, 0);
        _locationFixer = locationFixer;
        scheduler ??= ThrottleServiceProvider.Instance;
        LoadSkin(skinOverride, knownTypes);
        LoadSize();

        this.WhenAnyChanges(
            x => x.Size,
            ((Action)ForceUpdateImage).WithUIThrottling(TimeSpan.FromMilliseconds(throttleTimeInMs), scheduler));


        this.WhenAnyChanges(x => x.Size, x => x.Location,
            ((Action)UpdateSettings).WithUIThrottling(TimeSpan.FromMilliseconds(throttleTimeInMs), scheduler));

        this.Every(TimeSpan.FromMilliseconds(250), UpdateImage, timeProvider: timeProvider);
    }

    private void UpdateSettings()
    {
        _settings.Size = this.Size;
        _settings.Location = this.Location;
        _settings.Save();
    }

    public void ForceUpdateImage()
    {
        _renderCanvas = null;
        UpdateImage();
    }

    private void LoadSize()
    {
        if (_settings.HasSettings)
        {
            Size = _settings.Size;
            Location = _locationFixer.FixLocation(_settings.Location, _settings.Size);
        }
        else
        {
            Size= new Size(256, 256);
        }
    }

    private void UpdateImage()
    {
        if (_canvas == null)
        {
            throw new Exception("Bug: Can't update a null canvas.");
        }
        
        _renderCanvas ??= _canvas.OptimizeFor(Size.Width);
        _renderCanvas.Update();

        _image?.Dispose();
        Image = _renderCanvas.Draw(Size.Width);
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
            canvas = Canvas.Load(skinOverride, knownTypes);
        }
        _canvas = new ClockCanvas(_timer, canvas);
        _renderCanvas = null;
    }


    private void UpdateSize(double multiplier)
    {
        Size = new Size((int)(Size.Width * multiplier), (int)(Size.Height * multiplier));
    }

    public void Bigger() => UpdateSize(1.25);
    public void Smaller() => UpdateSize(0.8);

}
