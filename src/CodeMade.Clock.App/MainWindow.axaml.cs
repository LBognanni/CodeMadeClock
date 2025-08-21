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
    public MainWindow()
    {
        InitializeComponent();
        ConfigureTransparentWindow();
        InitializeContextMenu();

        var model = MainWindowViewModel.Create(new LinuxPathsProvider(), new AvaloniaScreens(this.Screens));
        DataContext = model;
        
        // Window Position is not bindable in XAML.
        // boo :(
        this.Position = model.WindowPosition;
        this.PositionChanged += (_, p) => model.WindowPosition = p.Point;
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
    /// Handle the Always on Top context menu item click
    /// </summary>
    private void TopMostMenuItem_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Topmost = !Topmost;
        
        // Update the menu item text to reflect current state
        if (sender is MenuItem menuItem)
        {
            menuItem.IsChecked = Topmost;
        }
    }

    /// <summary>
    /// Handle the Exit context menu item click
    /// </summary>
    private void ExitMenuItem_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Close();
    }
}