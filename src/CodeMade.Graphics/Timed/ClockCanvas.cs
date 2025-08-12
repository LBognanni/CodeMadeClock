using CodeMade.Graphics.Timed.TimedLayers;
using CodeMade.Graphics.Timed.TimedText;
using SkiaSharp;

namespace CodeMade.Graphics.Timed;

public class ClockCanvas : Canvas
{
    protected readonly ITimeProvider _timer;
    protected readonly Canvas _canvas;
    private readonly List<Layer> _layers;

    public ClockCanvas(ITimeProvider timer, Canvas canvas) : base(canvas.Width, canvas.Height)
    {
        _timer = timer;
        _canvas = canvas;
        _layers = FindLayers(canvas.Layers).ToList();
        _hasSmoothSeconds = new Lazy<bool>(() => _layers.OfType<SecondsLayer>().Any(x => x.Smooth));
    }

    private static IEnumerable<Layer> FindLayers(IEnumerable<Layer> layers)
    {
        foreach(var layer in layers)
        {
            foreach (var subLayer in FindLayers(layer.Shapes.OfType<Layer>()))
            {
                yield return subLayer;
            }
            yield return layer;
        }
    }

    private Lazy<bool> _hasSmoothSeconds;

    public bool HasSmoothSeconds => _hasSmoothSeconds.Value;

    public void Update()
    {
        var time = _timer.GetTime();
        foreach (var layer in _layers.OfType<TimedLayer>())
        {
            layer.Update(time);
        }
    }

    public override SKBitmap Draw(int width)
    {
        return _canvas.Draw(width);
    }

    public ClockCanvas OptimizeFor(int width)
    {
        var grouper = new LayerSlicer(
            typeof(HoursLayer),
            typeof(MinutesLayer),
            typeof(SecondsLayer),
            typeof(HourText),
            typeof(MinuteText),
            typeof(SecondText),
            typeof(BlinkLayer)
        );

        var newCanvas = new Canvas(_canvas.Width, _canvas.Height);

        var layerGroups = grouper.GroupLayers(_canvas.Layers).ToList();

        foreach (var (isSkipLayerGroup, layerList) in layerGroups)
        {
            if (isSkipLayerGroup)
            {
                newCanvas.Layers.AddRange(layerList);
            }
            else
            {
                newCanvas.Layers.Add(MergeLayers(width, newCanvas, layerList));
            }
        }

        return new ClockCanvas(_timer, newCanvas);
    }

    private Layer MergeLayers(int width, Canvas newCanvas, IEnumerable<Layer> layerList)
    {
        var s = newCanvas.GetScaleFactor(width);
        var height = (int)(newCanvas.Height * s);
        using var bitmap = new SKBitmap(width, height);
        using var canvas = new SKCanvas(bitmap);
        canvas.Scale(s);
        foreach (var layer in layerList)
        {
            layer.Draw(canvas);
        }

        var wrap = new Layer();
        wrap.Shapes.Add(new BitmapShape(null)
        {
            FixedImage = SKImage.FromBitmap(bitmap),
            Left = 0,
            Top = 0,
            Width = newCanvas.Width,
            Height = newCanvas.Height
        });
        return wrap;
    }
}