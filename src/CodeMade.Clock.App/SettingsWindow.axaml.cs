using Avalonia.Controls;
using Avalonia.Interactivity;
using CodeMade.ClockLib;
using CodeMade.ClockLib.AutoStart;
using CodeMade.ClockLib.Reactive;
using CodeMade.ClockLib.SkinPacks;
using CodeMade.Graphics.Timed;
using System;

namespace CodeMade.Clock.App;

public partial class SettingsWindow : Window
{
    private SettingsViewModel? _viewModel;
    private MainWindowViewModel? _mainWindowViewModel;

    public SettingsWindow()
    {
        InitializeComponent();
    }

    protected override void OnOpened(EventArgs e)
    {
        _viewModel?.UpdateRenderScaling((float)this.RenderScaling);
        this.ScalingChanged += (_, _) => _viewModel?.UpdateRenderScaling((float)this.RenderScaling);
        base.OnOpened(e);
    }

    public SettingsWindow(ISettings settings, SkinPackCollection skinPacks, MainWindowViewModel? mainWindowViewModel = null)
    {
        InitializeComponent();
        _mainWindowViewModel = mainWindowViewModel;
        InitializeViewModel(settings, skinPacks);
    }

    private void InitializeViewModel(ISettings settings, SkinPackCollection skinPacks)
    {
        try
        {
            var dialogService = new AvaloniaService();
            var timeProvider = new SystemTimeProvider();
            
            _viewModel = new SettingsViewModel(settings, skinPacks, dialogService, timeProvider, AutoStartServiceFactory.Create());
            DataContext = _viewModel;
        }
        catch (Exception ex)
        {
            Title = $"Settings - Error: {ex.Message}";
        }
    }

    private async void AddSkinPackButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_viewModel != null)
        {
            await _viewModel.AddSkinPackAsync();
        }
    }

    private void DownloadButton_Click(object? sender, RoutedEventArgs e)
    {
        _viewModel?.OpenDownloadPage();
    }

    private void SaveButton_Click(object? sender, RoutedEventArgs e)
    {
        _viewModel?.SaveChanges();
        _mainWindowViewModel?.UpdateSkinFromSettings();
        Close();
    }

    private void CancelButton_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }

    protected override void OnClosed(EventArgs e)
    {
        _viewModel?.Dispose();
        base.OnClosed(e);
    }
}
