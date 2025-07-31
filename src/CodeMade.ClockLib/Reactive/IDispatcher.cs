namespace CodeMade.ClockLib.Reactive;

public interface IDispatcher
{
    Task InvokeAsync(Action action);
    Task InvokeAsync(Func<Task> asyncAction);
}