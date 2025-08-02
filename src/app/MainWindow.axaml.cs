using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Media.Imaging;
using System;
using System.IO;

namespace clockvalonia;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ConfigureTransparentWindow();
        InitializeContextMenu();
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
    /// Load a PNG image from the Assets folder or from a file path
    /// </summary>
    /// <param name="imagePath">Path to the image file or asset URI</param>
    public void LoadImage(string imagePath)
    {
        try
        {
            // Create an Image control if it doesn't exist
            var imageControl = this.FindControl<Image>("MainImage");
            if (imageControl == null)
            {
                imageControl = new Image
                {
                    Name = "MainImage",
                    Stretch = Avalonia.Media.Stretch.None,
                    HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                    VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center
                };
                
                var grid = this.FindControl<Grid>("RootGrid") ?? this.Content as Grid;
                grid?.Children.Add(imageControl);
            }

            // Load the image
            if (imagePath.StartsWith("avares://"))
            {
                // Load from embedded resource
                imageControl.Source = new Bitmap(AssetLoader.Open(new Uri(imagePath)));
            }
            else if (File.Exists(imagePath))
            {
                // Load from file system
                imageControl.Source = new Bitmap(imagePath);
            }
            
            // Resize window to fit image
            if (imageControl.Source is Bitmap bitmap)
            {
                Width = bitmap.PixelSize.Width;
                Height = bitmap.PixelSize.Height;
            }
        }
        catch (Exception ex)
        {
            // Handle loading errors gracefully
            Console.WriteLine($"Error loading image: {ex.Message}");
        }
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
            menuItem.Header = Topmost ? "✓ Always on Top" : "Always on Top";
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