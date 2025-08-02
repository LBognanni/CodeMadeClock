# Transparent Window Avalonia App

This Avalonia application creates a borderless, transparent window that displays PNG images with full transparency support.

## Features

- **Borderless Window**: No title bar or window decorations
- **Full Transparency**: The window background is transparent, showing only the PNG image content
- **Draggable**: Click and drag anywhere on the window to move it
- **Image Support**: Load PNG images with transparency from assets or file system

## Usage

### Adding Images

1. Place your PNG images in the `Assets` folder
2. Images will be embedded as resources in the application
3. Reference them in XAML using: `avares://clockvalonia/Assets/yourimage.png`

### Loading Images Programmatically

```csharp
// Load from assets
mainWindow.LoadImage("avares://clockvalonia/Assets/clock.png");

// Load from file system
mainWindow.LoadImage("/path/to/your/image.png");
```

### Window Properties

- `SystemDecorations="None"` - Removes window border and title bar
- `Background="Transparent"` - Makes window background transparent
- `TransparencyLevelHint="Transparent"` - Enables window transparency
- `CanResize="False"` - Prevents window resizing
- `WindowStartupLocation="CenterScreen"` - Centers window on screen

## Implementation Details

The transparency is achieved through:

1. **Window Configuration**: Setting appropriate transparency properties
2. **Background Brushes**: Using transparent backgrounds throughout the UI hierarchy
3. **Image Handling**: PNG images with alpha channels are rendered with full transparency support

## Building and Running

```bash
cd src/app
dotnet build
dotnet run
```

## Notes

- The window will show a placeholder circular design if no image is loaded
- To use a custom PNG image, uncomment the Image control in MainWindow.axaml and add your PNG to the Assets folder
- The window automatically resizes to match the loaded image dimensions
