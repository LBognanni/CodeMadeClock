using Avalonia.Controls;
using Avalonia.Interactivity;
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
        this.PositionChanged += (_, p) => _viewModel?.UpdateScaling(p.Point);
        base.OnOpened(e);
    }

    public PreviewWindow(string filePath)
    {
        _filePath = filePath;
        InitializeComponent();
        InitializeViewModel();
        LoadFile();
        PreviewImage.SizeChanged += (_, _) => _viewModel?.UpdatePreviewSize((int)PreviewImage.Bounds.Width, (int)PreviewImage.Bounds.Height);
    }

    private void InitializeViewModel()
    {
        try
        {
            var timeProvider = new SystemTimeProvider();
            var dialogService = new AvaloniaService();
            var avaScreens = new AvaloniaScreens(Screens);
            
            var initialDirectory = GetInitialDirectory();
            _viewModel = new PreviewWindowViewModel(timeProvider, dialogService, initialDirectory, avaScreens);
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
        
        // TODO: Load specific file if provided
        // For now, the ViewModel will load available skins
    }

    private async void BrowseButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_viewModel != null)
        {
            await _viewModel.BrowseForFolderAsync();
        }
    }

    protected override void OnClosed(EventArgs e)
    {
        _viewModel?.Dispose();
        base.OnClosed(e);
    }
}