using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;

namespace CodeMade.Clock.App;

public partial class App : Application
{
    private static string? _previewFilePath;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            if (!string.IsNullOrEmpty(_previewFilePath))
            {
                desktop.MainWindow = new PreviewWindow(_previewFilePath);
            }
            else
            {
                desktop.MainWindow = new MainWindow();
            }
        }

        base.OnFrameworkInitializationCompleted();
    }

    public static void SetPreviewFile(string filePath)
    {
        _previewFilePath = filePath;
    }
}