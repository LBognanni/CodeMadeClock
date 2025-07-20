using System.Reactive.Concurrency;
using System.Reactive.Linq;
using CodeMade.ClockLib.LocationMoving;
using CodeMade.ClockLib.SkinPacks;
using CodeMade.Graphics.Timed;
using ReactiveUI;
using SkiaSharp;
using ITimer = CodeMade.Graphics.Timed.ITimer;

namespace CodeMade.ClockLib;

public class frmClockViewModel : ReactiveObject
{
    private readonly ISettings _settings;
    private readonly SkinPackCollection _skinpacks;
    private readonly ITimer _timer;
    private readonly ILocationFixer _locationFixer;

    private ClockCanvas? _canvas;
    private ClockCanvas? _renderCanvas;

    private int _width;
    private int _height;
    private SKBitmap? _image;
    private Point _location;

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

    public frmClockViewModel(ISettings settings, SkinPackCollection skinpacks, ITimer timer, ILocationFixer locationFixer, string? skinOverride = null, IScheduler? scheduler = null, int throttleTimeInMs = 500, params Type[] knownTypes)
    {
        _settings = settings;
        _skinpacks = skinpacks;
        _timer = timer;
        _location = new Point(0, 0);
        _locationFixer = locationFixer;
        scheduler ??= RxApp.MainThreadScheduler;
        LoadSkin(skinOverride, knownTypes);
        LoadSize();

        this.WhenAnyValue(x => x.Width, x => x.Height)
            .Throttle(TimeSpan.FromMilliseconds(throttleTimeInMs))
            .ObserveOn(scheduler)
            .Subscribe(size =>
            {
                ForceUpdateImage();
            });

        this.WhenAnyValue(x => x.Width, x => x.Height, x => x.Location)
            .Throttle(TimeSpan.FromMilliseconds(throttleTimeInMs))
            .ObserveOn(scheduler)
            .Subscribe(things =>
            {
                (int w, int h, Point loc) = things;
                _settings.Size = new Size(w, h);
                _settings.Location = loc;
                _settings.Save();
            });

        Observable.Interval(TimeSpan.FromMilliseconds(250))
            .ObserveOn(scheduler)
            .Subscribe(_ =>
            {
                UpdateImage();
            });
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
            Width = _settings.Size.Width;
            Height = _settings.Size.Height;
            Location = _locationFixer.FixLocation(_settings.Location, _settings.Size);
        }
        else
        {
            Width = Height = 256;
        }
    }

    private void UpdateImage()
    {
        if (_canvas == null)
        {
            throw new Exception("Bug: Can't update a null canvas.");
        }
        
        _renderCanvas ??= _canvas.OptimizeFor(Width);
        _renderCanvas.Update();

        _image?.Dispose();
        Image = _renderCanvas.Draw(Width);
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
        Width = (int)(Width * multiplier);
        Height = (int)(Height * multiplier);
    }

    public void Bigger() => UpdateSize(1.25);
    public void Smaller() => UpdateSize(0.8);

}
