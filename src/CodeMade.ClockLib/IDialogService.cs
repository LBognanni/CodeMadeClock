using SkiaSharp;

namespace CodeMade.ClockLib;

public interface IDialogService
{
    Task<bool> ShowConfirmationAsync(string message, string title);
    Task ShowErrorAsync(string message, string title);
    Task<string> ShowOpenFileDialogAsync(string title, string filter);
}

public interface IClipboardService
{
    Task SetImageAsync(SKImage image);
    Task SetTextAsync(string text);
}

public interface IProcessService
{
    Task StartProcessAsync(string url);
}