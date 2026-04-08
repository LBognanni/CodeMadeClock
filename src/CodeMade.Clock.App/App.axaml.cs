using System;
using System.Reflection;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using CodeMade.GithubUpdateChecker;
using NativeNotification;
using NativeNotification.Interface;

namespace CodeMade.Clock.App;

public partial class App : Application
{
    private static string? _previewFilePath;
    private static string? _mainSkinFilePath;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private void CheckForUpdates()
    {
        var checker = VersionChecker.Create(
            "LBognanni", 
            "CodeMadeClock", 
            Assembly.GetExecutingAssembly()?.GetName()?.Version ?? new Version("0.0.0"),
            "CodeMade Clock",
            "v",
            v => $"{v.Major}.{v.Minor}.{v.Build}.{v.Revision}");
        Task.Run(async () => await checker.NotifyIfNewVersion());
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
                CheckForUpdates();
                desktop.MainWindow = new MainWindow(_mainSkinFilePath);
            }
        }

        base.OnFrameworkInitializationCompleted();
    }

    public static void SetPreviewFile(string filePath)
    {
        _previewFilePath = filePath;
    }

    public static void SetMainSkinFile(string filePath)
    {
        _mainSkinFilePath = filePath;
    }

    public static string? GetMainSkinFile()
    {
        return _mainSkinFilePath;
    }
}