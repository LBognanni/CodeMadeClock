using Avalonia.Threading;

namespace CodeMade.ClockLib.Reactive.Throttling;

public class AvaloniaDispatcher : IDispatcher
{
    public async Task InvokeAsync(Action action)
    {
        if (Dispatcher.UIThread.CheckAccess())
        {
            action();
        }
        else
        {
            await Dispatcher.UIThread.InvokeAsync(action);
        }
    }

    public async Task InvokeAsync(Func<Task> asyncAction)
    {
        if (Dispatcher.UIThread.CheckAccess())
        {
            await asyncAction();
        }
        else
        {
            await Dispatcher.UIThread.InvokeAsync(asyncAction);
        }
    }

    public bool CheckAccess() => Dispatcher.UIThread.CheckAccess();
}