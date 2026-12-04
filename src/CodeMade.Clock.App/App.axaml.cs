using System;
using System.Reflection;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using CodeMade.ClockLib;
using CodeMade.ClockLib.AutoStart;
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

    class AvaNotificationSender : INotificationSender
    {
        public void Send(string title, string message, string buttonText, string url)
        {
            Dispatcher.UIThread.Post(() =>
            {
                var window = new UpdateAlert(title, message, buttonText);
                window.Show();
            });
        }
    }

    private void CheckForUpdates()
    {
        var checker = new VersionChecker(
            new GitHubVersionGetter(Constants.GitHubUser, Constants.GitHubRepo, prefix: "v"),
            Assembly.GetExecutingAssembly()?.GetName()?.Version ?? new Version("0.0.0"),
            new AvaNotificationSender(),
            new FileBasedTempData(),
            Constants.AppName
        );
        
        Task.Run(async () =>
        {
            try
            {
                await checker.NotifyIfNewVersion();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        });
    }

    /// <summary>
    /// Keeps the start-at-login entry pointing at this executable, in case the app was moved.
    /// </summary>
    private static void RefreshStartAtLogin()
    {
        try
        {
            AutoStartServiceFactory.Create().Refresh();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
        }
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
                RefreshStartAtLogin();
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