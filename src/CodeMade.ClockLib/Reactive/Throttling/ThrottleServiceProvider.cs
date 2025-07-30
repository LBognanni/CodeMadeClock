namespace CodeMade.ClockLib.Reactive.Throttling;

public static class ThrottleServiceProvider
{
    private static IThrottleService _instance = new ThrottleService(new AvaloniaDispatcher());
    
    public static IThrottleService Instance => _instance;
    
    public static void SetInstance(IThrottleService service)
    {
        var old = _instance;
        _instance = service;
        old?.Dispose();
    }
    
    public static void Reset()
    {
        SetInstance(new ThrottleService(new AvaloniaDispatcher()));
    }
}