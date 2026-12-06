using System.Runtime.CompilerServices;
using ImageMagick;
using SkiaSharp;

namespace CodeMade.Graphics.Tests;

public static class TestInitialize
{
    [ModuleInitializer]
    public static void Init()
    {
        Verifier.UseProjectRelativeDirectory("snapshots");
        VerifierSettings.DisableRequireUniquePrefix();
        VerifyImageMagick.Initialize();
        // RootMeanSquared matches what ErrorMetric.Fuzz returned before ImageMagick 7.1.2, which changed
        // the Fuzz formula and roughly doubled its values.
        VerifyImageMagick.RegisterComparer(0.05, ErrorMetric.RootMeanSquared, "png");
    }

    public static Task VerifySnapshot(this SKBitmap bitmap)
    {
        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);

        using var ms = new MemoryStream(data.ToArray());
        return Verify(ms, "png");
    }
}