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
        VerifyImageMagick.RegisterComparer(0.05, ErrorMetric.Fuzz,  "png");
    }

    public static Task VerifySnapshot(this SKBitmap bitmap)
    {
        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);

        using var ms = new MemoryStream(data.ToArray());
        return Verify(ms, "png");
    }
}