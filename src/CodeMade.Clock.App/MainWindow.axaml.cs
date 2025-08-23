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

    public MainWindow()
    {
        InitializeComponent();
        ConfigureTransparentWindow();
        InitializeContextMenu();

        _model = MainWindowViewModel.Create(new LinuxPathsProvider(), new AvaloniaScreens(this.Screens));
        DataContext = _model;
        
        // Window Position is not bindable in XAML.
        // boo :(
    }

    protected override void OnOpened(EventArgs e)
    {
        this.Position = _model.WindowPosition;
        this.PositionChanged += (_, p) => _model.WindowPosition = p.Point;
        base.OnOpened(e);
    }

    private void InitializeContextMenu()
    {
        // Set initial state of context menu items
        var topMostMenuItem = this.FindControl<MenuItem>("TopMostMenuItem");
        if (topMostMenuItem != null)
        {
            topMostMenuItem.Header = Topmost ? "✓ Always on Top" : "Always on Top";
        }
    }

    private void ConfigureTransparentWindow()
    {
        // Set the window to be transparent
        Background = Brushes.Transparent;
        
        // Enable transparency
        TransparencyLevelHint = new[] { WindowTransparencyLevel.Transparent };
        
        // Remove window decorations (borderless)
        SystemDecorations = SystemDecorations.None;
        
        // Set window to not resize
        CanResize = false;
        
        // Center the window on screen
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        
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
}