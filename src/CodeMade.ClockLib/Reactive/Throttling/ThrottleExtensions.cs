using System.Runtime.CompilerServices;

namespace CodeMade.ClockLib.Reactive.Throttling;

public static class ThrottleExtensions
{
    public static Action WithThrottling(this Action action, TimeSpan throttleTime, IThrottleService? throttleService = null)
    {
        var key = GenerateKey(action);
        var service = throttleService ?? ThrottleServiceProvider.Instance;
        
        return () => service.Throttle(key, throttleTime, action);
    }

    public static Action WithThrottling(this Func<Task> action, TimeSpan throttleTime, IThrottleService? throttleService = null)
    {
        var key = GenerateKey(action);
        var service = throttleService ?? ThrottleServiceProvider.Instance;
        
        return () => service.ThrottleAsync(key, throttleTime, action);
    }

    public static Action WithUIThrottling(this Action action, TimeSpan throttleTime, IThrottleService? throttleService = null)
    {
        var key = GenerateKey(action);
        var service = throttleService ?? ThrottleServiceProvider.Instance;

        return () => service.ThrottleOnUIThread(key, throttleTime, action);
    }

    public static Action WithUIThrottling(this Func<Task> asyncAction, TimeSpan throttleTime, IThrottleService? throttleService = null)
    {
        var key = GenerateKey(asyncAction);
        var service = throttleService ?? ThrottleServiceProvider.Instance;
        
        return () => service.ThrottleAsyncOnUIThread(key, throttleTime, asyncAction);
    }

    private static string GenerateKey(Delegate action)
    {
        var type = action.Method.DeclaringType?.Name ?? "Unknown";
        var method = action.Method.Name;
        var hash = action.GetHashCode();
        
        return $"{type}_{method}_{hash}";
    }
}