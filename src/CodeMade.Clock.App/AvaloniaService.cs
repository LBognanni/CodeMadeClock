using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using CodeMade.ClockLib;
using SkiaSharp;

namespace CodeMade.Clock.App;

public class AvaloniaService : IClipboardService, IDialogService
{
    /// <summary>
    /// Sets an image to the system clipboard.
    /// </summary>
    /// <param name="image">The SKImage to set to the clipboard</param>
    public async Task SetImageAsync(SKImage image)
    {
        var topLevel = GetTopLevel();
        if (topLevel?.Clipboard == null) return;

        // Convert SKImage to byte array
        using var data = image.Encode();
        var bytes = data.ToArray();
        
        // Convert to Avalonia Bitmap via stream
        using var stream = new MemoryStream(bytes);
        var avaloniaBitmap = new Bitmap(stream);

        // 3. Write to clipboard using the extension method
        await topLevel.Clipboard.SetBitmapAsync(avaloniaBitmap);
    }

    /// <summary>
    /// Sets text to the system clipboard.
    /// </summary>
    /// <param name="text">The text to set to the clipboard</param>
    public async Task SetTextAsync(string text)
    {
        var topLevel = GetTopLevel();
        if (topLevel?.Clipboard == null) return;
        
        await topLevel.Clipboard.SetTextAsync(text);
    }

    /// <summary>
    /// Shows a confirmation dialog with Yes/No buttons.
    /// </summary>
    /// <param name="message">The message to display</param>
    /// <param name="title">The title of the dialog</param>
    /// <returns>True if user clicked Yes, false otherwise</returns>
    public async Task<bool> ShowConfirmationAsync(string message, string title)
    {
        var mainWindow = GetMainWindow();
        if (mainWindow == null) return false;

        var dialog = new Window
        {
            Title = title,
            Width = 400,
            Height = 200,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            CanResize = false
        };

        var stackPanel = new StackPanel
        {
            Margin = new Thickness(20),
            Spacing = 20
        };

        var messageTextBlock = new TextBlock
        {
            Text = message,
            TextWrapping = Avalonia.Media.TextWrapping.Wrap,
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center
        };

        var buttonPanel = new StackPanel
        {
            Orientation = Avalonia.Layout.Orientation.Horizontal,
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
            Spacing = 10
        };

        var yesButton = new Button { Content = "Yes", Width = 80 };
        var noButton = new Button { Content = "No", Width = 80 };

        bool result = false;
        yesButton.Click += (s, e) => { result = true; dialog.Close(); };
        noButton.Click += (s, e) => { result = false; dialog.Close(); };

        buttonPanel.Children.Add(yesButton);
        buttonPanel.Children.Add(noButton);

        stackPanel.Children.Add(messageTextBlock);
        stackPanel.Children.Add(buttonPanel);

        dialog.Content = stackPanel;

        await dialog.ShowDialog(mainWindow);
        return result;
    }

    /// <summary>
    /// Shows an error dialog.
    /// </summary>
    /// <param name="message">The error message to display</param>
    /// <param name="title">The title of the dialog</param>
    public async Task ShowErrorAsync(string message, string title)
    {
        var mainWindow = GetMainWindow();
        if (mainWindow == null) return;

        var dialog = new Window
        {
            Title = title,
            Width = 400,
            SizeToContent = SizeToContent.WidthAndHeight,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            CanResize = false
        };

        var stackPanel = new StackPanel
        {
            Margin = new Thickness(20),
            Spacing = 20
        };

        var messageTextBlock = new TextBlock
        {
            Text = message,
            TextWrapping = Avalonia.Media.TextWrapping.Wrap,
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center
        };

        var okButton = new Button 
        { 
            Content = "OK", 
            Width = 80
        };

        okButton.Click += (s, e) => dialog.Close();

        stackPanel.Children.Add(messageTextBlock);
        stackPanel.Children.Add(okButton);

        dialog.Content = stackPanel;

        await dialog.ShowDialog(mainWindow);
    }

    /// <summary>
    /// Shows an open file dialog.
    /// </summary>
    /// <param name="title">The title of the dialog</param>
    /// <param name="filter">The file filter (e.g., "Image files|*.png;*.jpg")</param>
    /// <returns>The selected file path, or null if cancelled</returns>
    public async Task<string> ShowOpenFileDialogAsync(string title, string filter)
    {
        var mainWindow = GetMainWindow();
        if (mainWindow == null) return string.Empty;

        var storageProvider = mainWindow.StorageProvider;
        if (storageProvider == null) return string.Empty;

        var fileTypes = ParseFileFilter(filter);
        
        var options = new FilePickerOpenOptions
        {
            Title = title,
            AllowMultiple = false,
            FileTypeFilter = fileTypes
        };

        var result = await storageProvider.OpenFilePickerAsync(options);
        return result.Count > 0 ? result[0].Path.LocalPath : string.Empty;
    }

    /// <summary>
    /// Gets the main window of the application.
    /// </summary>
    /// <returns>The main window or null if not available</returns>
    private static Window? GetMainWindow()
    {
        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            return desktop.MainWindow;
        }
        return null;
    }

    /// <summary>
    /// Gets the top level control for clipboard access.
    /// </summary>
    /// <returns>The top level control or null if not available</returns>
    private static TopLevel? GetTopLevel()
    {
        return GetMainWindow();
    }

    /// <summary>
    /// Parses a file filter string into FilePickerFileType objects.
    /// </summary>
    /// <param name="filter">The filter string (e.g., "Image files|*.png;*.jpg")</param>
    /// <returns>Array of FilePickerFileType objects</returns>
    internal static FilePickerFileType[] ParseFileFilter(string? filter)
    {
        if (string.IsNullOrEmpty(filter))
            return new[] { FilePickerFileTypes.All };

        var parts = filter.Split('|');
        if (parts.Length < 2)
            return new[] { FilePickerFileTypes.All };

        var fileTypes = new List<FilePickerFileType>();
        
        // Process pairs of name|extensions
        for (int i = 0; i < parts.Length - 1; i += 2)
        {
            var name = parts[i];
            var extensionsPart = parts[i + 1];
            
            fileTypes.Add(new FilePickerFileType(name)
            {
                Patterns = extensionsPart.Split(';')
            });
        }

        return fileTypes.ToArray();
    }
}