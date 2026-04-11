using System.Diagnostics;
using CodeMade.ClockLib;

namespace CodeMade.Clock.App;

public class UpdateAlertViewModel
{
    public string Message { get; }
    public string ButtonText { get; }

    public UpdateAlertViewModel(string message, string buttonText)
    {
        Message = message;
        ButtonText = buttonText;
    }

    public void Download()
    {
        try
        {
            Process.Start(new ProcessStartInfo($"https://github.com/{Constants.GitHubUser}/{Constants.GitHubRepo}/releases/latest") { UseShellExecute = true });
        }
        catch { }
    }
}
