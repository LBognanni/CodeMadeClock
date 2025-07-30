using CodeMade.ClockLib.Reactive.Throttling;

namespace CodeMade.ClockLib.Tests.TestResources;

public class TestThrottleService : IThrottleService
{
    private readonly ManualTimeProvider _timeProvider;
    private readonly ThrottleService _innerService;

    public TestThrottleService(IDispatcher? uiDispatcher = null)
    {
        _timeProvider = new ManualTimeProvider();
        _innerService = new ThrottleService(uiDispatcher ?? new DefaultDispatcher(), _timeProvider);
    }

    // Expose time control for tests
    public void AdvanceTime(TimeSpan timeSpan) => _timeProvider.AdvanceTime(timeSpan);
    public void SetTime(DateTimeOffset time) => _timeProvider.SetTime(time);
    public DateTimeOffset CurrentTime => _timeProvider.Now;

    // Delegate all throttle operations to inner service
    public void Throttle(string key, TimeSpan delay, Action action) => 
        _innerService.Throttle(key, delay, action);

    public void ThrottleAsync(string key, TimeSpan delay, Func<Task> asyncAction) => 
        _innerService.ThrottleAsync(key, delay, asyncAction);

    public void ThrottleOnUIThread(string key, TimeSpan delay, Action action) => 
        _innerService.ThrottleOnUIThread(key, delay, action);

    public void ThrottleAsyncOnUIThread(string key, TimeSpan delay, Func<Task> asyncAction) => 
        _innerService.ThrottleAsyncOnUIThread(key, delay, asyncAction);
    
    public void Dispose() => _innerService.Dispose();
}