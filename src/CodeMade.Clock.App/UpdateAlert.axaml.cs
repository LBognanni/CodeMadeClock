using Avalonia.Controls;

namespace CodeMade.Clock.App;

public partial class UpdateAlert : Window
{
    public UpdateAlert()
    {
        InitializeComponent();
    }

    public UpdateAlert(string title, string message, string buttonText)
    {
        InitializeComponent();
        Title = title;
        DataContext = new UpdateAlertViewModel(message, buttonText);
    }

    private void DownloadButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        ((UpdateAlertViewModel)DataContext!).Download();
        Close();
    }

    private void CloseButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Close();
    }
}
