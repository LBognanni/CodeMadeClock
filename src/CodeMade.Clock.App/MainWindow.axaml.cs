using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Media.Imaging;
using System;
using System.IO;
using System.ComponentModel;
using CodeMade.ClockLib;
using CodeMade.ClockLib.SkinPacks;
using CodeMade.Graphics.Timed;

namespace CodeMade.Clock.App;

public partial class MainWindow : Window
{
    private readonly MainWindowViewModel _model;

    public MainWindow() : this(null)
    {
    }

    public MainWindow(string? skinFilePath)
    {
        InitializeComponent();
        ConfigureTransparentWindow();

        _model = MainWindowViewModel.Create(PathsProviderFactory.Create(), new AvaloniaScreens(this.Screens), skinFilePath);
        DataContext = _model;
    }

    protected override void OnOpened(EventArgs e)
    {
        // Window Position is not bindable in XAML.
        // boo :(
        this.Position = _model.WindowPosition;
        this.PositionChanged += (_, p) => _model.WindowPosition = p.Point;
        base.OnOpened(e);
    }


    private void ConfigureTransparentWindow()
    {
        // Set the window to be transparent
        Background = Brushes.Transparent;
        
        // Enable transparency
        TransparencyLevelHint = new[] { WindowTransparencyLevel.Transparent };
        
        // Remove window decorations (borderless)
        WindowDecorations = WindowDecorations.None;
        
        // Set window to not resize
        CanResize = false;
        
        // Optional: Allow dragging the window by clicking anywhere on it
        PointerPressed += (sender, e) =>
        {
            if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            {
                BeginMoveDrag(e);
            }
        };
    }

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
        var settingsWindow = new SettingsWindow(_model.Settings, _model.SkinPacks, _model);
        settingsWindow.WindowStartupLocation = WindowStartupLocation.CenterScreen;
        settingsWindow.ShowDialog(this);
    }
}