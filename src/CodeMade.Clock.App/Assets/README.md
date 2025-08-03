# How to Add Your Own PNG Image

## Quick Start

1. Save your PNG image (with transparency) to the `Assets` folder
2. In `MainWindow.axaml`, uncomment the Image control and update the source:

```xml
<Image x:Name="MainImage" 
       Source="avares://CodeMade.Clock.App/Assets/your-image.png"
       Stretch="None"
       HorizontalAlignment="Center"
       VerticalAlignment="Center" />
```

3. Build and run the application

## Example: Adding a Clock Face

If you have a transparent clock face PNG:

1. Save it as `Assets/clock-face.png`
2. Update the Image source: `Source="avares://CodeMade.Clock.App/Assets/clock-face.png"`
3. The window will automatically size to your image and show transparency

## Tips

- Use PNG format for best transparency support
- The image should have an alpha channel for transparency
- The window will resize to match your image dimensions
- Keep images reasonably sized (under 1000x1000 pixels) for best performance
