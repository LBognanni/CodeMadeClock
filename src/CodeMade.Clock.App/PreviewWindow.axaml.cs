using Avalonia.Controls;

namespace CodeMade.Clock.App;

public partial class PreviewWindow : Window
{
    private readonly string? _filePath;

    public PreviewWindow()
    {
        InitializeComponent();
    }

    public PreviewWindow(string filePath)
    {
        _filePath = filePath;
        InitializeComponent();
        LoadFile();
    }

    private void LoadFile()
    {
        if (string.IsNullOrEmpty(_filePath))
            return;

        // TODO: Implement file loading logic here
        // For now, just set the title to show the file path
        Title = $"Preview - {_filePath}";
    }
}