using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using CodeMade.ClockLib;
using CodeMade.ClockLib.Reactive;
using CodeMade.ClockLib.SkinPacks;
using CodeMade.Graphics.Timed;
using System;
using System.IO;

namespace CodeMade.Clock.App;

public partial class PreviewWindow : Window
{
    private readonly string? _filePath;
    private PreviewWindowViewModel? _viewModel;

    public PreviewWindow()
    {
        InitializeComponent();
        InitializeViewModel();
    }

    protected override void OnOpened(EventArgs e)
    {
        if (_viewModel != null)
            _viewModel.Scaling = (float)RenderScaling;
        ScalingChanged += (_, _) =>
        {
            if (_viewModel != null)
                _viewModel.Scaling = (float)RenderScaling;
        };
        base.OnOpened(e);
    }

    public PreviewWindow(string filePath)
    {
        _filePath = filePath;
        InitializeComponent();
        InitializeViewModel();
        LoadFile();
        // Size the preview from the panel that holds it, not from the image (whose size follows the preview)
        PreviewPanel.SizeChanged += (_, _) => _viewModel?.UpdatePreviewSize(PreviewPanel.Bounds.Width, PreviewPanel.Bounds.Height);
    }

    private void InitializeViewModel()
    {
        try
        {
            var timeProvider = new SystemTimeProvider();
            var dialogService = new AvaloniaService();
            
            // Pass the file itself, so the view model selects it, rather than just its directory
            var initialPath = !string.IsNullOrEmpty(_filePath) && File.Exists(_filePath)
                ? _filePath
                : GetInitialDirectory();
            _viewModel = new PreviewWindowViewModel(timeProvider, dialogService, initialPath);
            DataContext = _viewModel;
        }
        catch (Exception ex)
        {
            // If we can't load the view model, show an error
            Title = $"Preview - Error: {ex.Message}";
        }
    }

    private string GetInitialDirectory()
    {
        if (!string.IsNullOrEmpty(_filePath))
        {
            if (File.Exists(_filePath))
            {
                return Path.GetDirectoryName(_filePath)!;
            }
            else if (Directory.Exists(_filePath))
            {
                return _filePath;
            }
        }

        // Fallback to current directory or common clock locations
        var pathsProvider = PathsProviderFactory.Create();
        var fallbackPath = Path.Combine(pathsProvider.GetCurrentPath(), "clocks");
        
        return Directory.Exists(fallbackPath) ? fallbackPath : pathsProvider.GetCurrentPath();
    }

    private void LoadFile()
    {
        if (string.IsNullOrEmpty(_filePath))
            return;

        Title = $"Preview - {_filePath}";
    }

    private async void BrowseButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_viewModel != null)
        {
            await _viewModel.BrowseForFolderAsync();
        }
    }

    private void SavePreviewButton_Click(object? sender, RoutedEventArgs e)
    {
        _viewModel?.SavePreview();
    }

    private async void CopyImageButton_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            if (_viewModel?.GetPreviewPng() is not { } png || Clipboard is not { } clipboard)
                return;

            using var stream = new MemoryStream(png);
            using var bitmap = new Bitmap(stream);
            await clipboard.SetBitmapAsync(bitmap);
        }
        catch (Exception ex)
        {
            Title = $"Preview - Error copying image: {ex.Message}";
        }
    }

    private void PreviewPanel_PointerPressed(object? sender, PointerPressedEventArgs e)
    {
        _viewModel?.RefreshPreview();
    }

    protected override void OnClosed(EventArgs e)
    {
        _viewModel?.Dispose();
        base.OnClosed(e);
    }
}