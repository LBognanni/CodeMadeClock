namespace CodeMade.ClockLib.Reactive;

public interface IUIDispatcher
{
    Task InvokeAsync(Action action);
    Task InvokeAsync(Func<Task> asyncAction);
    bool CheckAccess();
}