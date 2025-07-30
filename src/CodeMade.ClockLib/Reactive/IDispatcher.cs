namespace CodeMade.ClockLib.Reactive.Throttling;

public interface IDispatcher
{
    Task InvokeAsync(Action action);
    Task InvokeAsync(Func<Task> asyncAction);
}