using NodaTime;
using SkiaSharp;

namespace CodeMade.Graphics.Timed.TimedLayers;

/// <summary>
/// A layer that is only visible every other second
/// </summary>
internal class BlinkLayer : TimedLayer
{
    private bool _visible = true;

    public override void Update(LocalTime time)
    {
        _visible = time.Second % 2 == 0;
    }

    public override void Draw(SKCanvas g)
    {
        if (!_visible)
        {
            return;
        }

        base.Draw(g);
    }
}