namespace CodeMade.ClockLib.Reactive.Throttling;

public interface IThrottleService : IDisposable
{
    // Original methods (background thread execution)
    void Throttle(string key, TimeSpan delay, Action action);
    void ThrottleAsync(string key, TimeSpan delay, Func<Task> asyncAction);
    
    // UI-safe methods (marshal to UI thread)
    void ThrottleOnUIThread(string key, TimeSpan delay, Action action);
    void ThrottleAsyncOnUIThread(string key, TimeSpan delay, Func<Task> asyncAction);
}