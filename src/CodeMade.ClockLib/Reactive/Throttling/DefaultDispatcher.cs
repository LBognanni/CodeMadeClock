namespace CodeMade.ClockLib.Reactive.Throttling;

public class DefaultDispatcher : IDispatcher
{
    public Task InvokeAsync(Action action)
    {
        action();
        return Task.CompletedTask;
    }

    public Task InvokeAsync(Func<Task> asyncAction)
    {
        return asyncAction();
    }

    public bool CheckAccess() => true;
}