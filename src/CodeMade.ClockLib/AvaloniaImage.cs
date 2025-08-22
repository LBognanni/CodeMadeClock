using Avalonia;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Rendering.SceneGraph;
using Avalonia.Skia;
using SkiaSharp;

namespace CodeMade.ClockLib;

static class SkiaExtensions
{
    private record class SkiaBitmapDrawOperation : ICustomDrawOperation
    {
        public Avalonia.Rect Bounds { get; set; }

        public DisposableWrapper<SKBitmap>? Bitmap { get; init; }

        public void Dispose()
        {
            //nop
        }

        public bool Equals(ICustomDrawOperation? other) => false;

        public bool HitTest(Avalonia.Point p) => Bounds.Contains(p);

        public void Render(ImmediateDrawingContext context)
        {
            // there is some fuckery around disposing, probably because it happens in different threads.
            // If a bitmap was already disposed, we definitely do not want to render it, as that
            // will cause an unrecoverable segmentation fault deep in skiasharp
            // TODO: figure out how to handle disposing in a better way
            if (Bitmap is { IsDisposed: true })
                return;
                    
            if (Bitmap?.Get() is { } bitmap && context.PlatformImpl.GetFeature<ISkiaSharpApiLeaseFeature>() is { } leaseFeature)
            {
                var lease = leaseFeature.Lease();
                using (lease)
                {
                    lease.SkCanvas.DrawBitmap(bitmap, SKRect.Create((float)Bounds.X, (float)Bounds.Y, (float)Bounds.Width, (float)Bounds.Height));
                }
            }
        }
    }

    private class AvaloniaImage : IImage, IDisposable
    {
        private readonly DisposableWrapper<SKBitmap>? _source;
        SkiaBitmapDrawOperation? _drawImageOperation;

        public AvaloniaImage(DisposableWrapper<SKBitmap>? source)
        {
            _source = source;
            if (source?.Get().Info.Size is { } size)
            {
                Size = new Avalonia.Size(size.Width, size.Height);
            }
        }

        public Avalonia.Size Size { get; }

        public void Dispose() => _source?.Dispose();

        public void Draw(DrawingContext context, Rect sourceRect, Rect destRect)
        {
            if (_drawImageOperation is null)
            {
                _drawImageOperation = new SkiaBitmapDrawOperation()
                {
                    Bitmap = _source,
                };
            };
            _drawImageOperation.Bounds = sourceRect;
            context.Custom(_drawImageOperation);
        }
    }

    public static IImage? ToAvaloniaImage(this DisposableWrapper<SKBitmap>? bitmap)
    {
        return bitmap is not null ? new AvaloniaImage(bitmap) : null;
    }
}
