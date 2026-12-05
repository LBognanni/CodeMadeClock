using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System;
using System.ComponentModel;
using System.Threading.Tasks;
using CodeMade.Clock.App.Platform;
using CodeMade.ClockLib;
using CodeMade.ClockLib.SkinPacks;
using CodeMade.Graphics.Timed;

namespace CodeMade.Clock.App;

public partial class MainWindow : Window
{
    private readonly MainWindowViewModel _model;
    private ClockTray? _tray;
    private IWindowLayerService? _layerService;
    private SettingsWindow? _settingsWindow;

    public MainWindow() : this(null)
    {
    }

    public MainWindow(string? skinFilePath)
    {
        InitializeComponent();

        _model = MainWindowViewModel.Create(PathsProviderFactory.Create(), new AvaloniaScreens(this.Screens), skinFilePath);
        DataContext = _model;
    }

    protected override void OnOpened(EventArgs e)
    {
        // Window Position is not bindable in XAML.
        // boo :(
        this.Position = _model.WindowPosition;
        this.PositionChanged += (_, p) => _model.WindowPosition = p.Point;
        _model.UpdateRenderScaling((float)this.RenderScaling);
        this.ScalingChanged += (_, _) => _model.UpdateRenderScaling((float)this.RenderScaling);
        this.PointerPressed += (_, args) =>
        {
            if (args.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
                BeginMoveDrag(args);
        };
        _layerService = WindowLayerServiceFactory.Create(this);
        _layerService.Apply(_model.Position);
        ShowTray();
        base.OnOpened(e);
    }

    protected override void OnClosed(EventArgs e)
    {
        _model.PropertyChanged -= OnModelPropertyChanged;
        _tray?.Dispose();
        _layerService?.Dispose();
        base.OnClosed(e);
    }

    private void ShowTray()
    {
        _tray = new ClockTray(new ClockTrayActions(
            BringBack,
            _model.SetPosition,
            _model.Bigger,
            _model.Smaller,
            ShowSettings,
            Close));
        _tray.Position = _model.Position;
        _model.PropertyChanged += OnModelPropertyChanged;

        if (Avalonia.Application.Current is { } application)
            _tray.Show(application, Icon);

        _ = HideFromTaskbarIfTrayIsVisible();
    }

    private async Task HideFromTaskbarIfTrayIsVisible()
    {
        if (_tray is not null && await _tray.IsVisibleAsync())
            ShowInTaskbar = false;
    }

    private void OnModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MainWindowViewModel.Position))
        {
            _tray!.Position = _model.Position;
            _layerService?.Apply(_model.Position);
        }
    }

    /// <summary>
    /// Brings the clock back after "Show desktop" or from behind other windows, then puts it back where it belongs
    /// </summary>
    private void BringBack() => _layerService?.BringBack();

    /// <summary>
    /// Handle the Exit context menu item click
    /// </summary>
    private void ExitMenuItem_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Close();
    }

    /// <summary>
    /// Handle the Settings context menu item click
    /// </summary>
    private void SettingsMenuItem_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        ShowSettings();
    }

    private void ShowSettings()
    {
        // The tray stays clickable while the dialog is open
        if (_settingsWindow is not null)
        {
            _settingsWindow.Activate();
            return;
        }

        _settingsWindow = new SettingsWindow(_model.Settings, _model.SkinPacks, _model);
        _settingsWindow.WindowStartupLocation = WindowStartupLocation.CenterScreen;
        _settingsWindow.Closed += (_, _) => _settingsWindow = null;
        _settingsWindow.ShowDialog(this);
    }
}