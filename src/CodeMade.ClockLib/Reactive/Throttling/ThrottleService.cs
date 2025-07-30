using System.Collections.Concurrent;

namespace CodeMade.ClockLib.Reactive.Throttling;

public class ThrottleService : IThrottleService
{
    private readonly ConcurrentDictionary<string, ThrottleEntry> _throttleEntries = new();
    private readonly IDispatcher _uiDispatcher;
    private readonly ITimeProvider _timeProvider;
    private readonly object _disposeLock = new object();
    private volatile bool _disposed = false;

    public ThrottleService(IDispatcher? uiDispatcher = null, ITimeProvider? timeProvider = null)
    {
        _uiDispatcher = uiDispatcher ?? new AvaloniaDispatcher();
        _timeProvider = timeProvider ?? new SystemTimeProvider();
    }

    public void Throttle(string key, TimeSpan delay, Action action)
    {
        ThrowIfDisposed();
        if (action == null) throw new ArgumentNullException(nameof(action));
        if (delay < TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(delay));

        var entry = GetOrCreateEntry(key);
        var cancellationToken = entry.GetCancellationToken();

        _ = ExecuteThrottledAction(delay, () => action(), false, cancellationToken, 
            () => _throttleEntries.TryRemove(key, out _));
    }

    public void ThrottleOnUIThread(string key, TimeSpan delay, Action action)
    {
        ThrowIfDisposed();
        if (action == null) throw new ArgumentNullException(nameof(action));
        if (delay < TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(delay));

        var entry = GetOrCreateEntry(key);
        var cancellationToken = entry.GetCancellationToken();

        _ = ExecuteThrottledAction(delay, () => action(), true, cancellationToken, 
            () => _throttleEntries.TryRemove(key, out _));
    }

    public void ThrottleAsync(string key, TimeSpan delay, Func<Task> asyncAction)
    {
        ThrowIfDisposed();
        if (asyncAction == null) throw new ArgumentNullException(nameof(asyncAction));
        if (delay < TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(delay));

        var entry = GetOrCreateEntry(key);
        var cancellationToken = entry.GetCancellationToken();

        _ = ExecuteThrottledAsyncAction(delay, asyncAction, false, cancellationToken, 
            () => _throttleEntries.TryRemove(key, out _));
    }

    public void ThrottleAsyncOnUIThread(string key, TimeSpan delay, Func<Task> asyncAction)
    {
        ThrowIfDisposed();
        if (asyncAction == null) throw new ArgumentNullException(nameof(asyncAction));
        if (delay < TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(delay));

        var entry = GetOrCreateEntry(key);
        var cancellationToken = entry.GetCancellationToken();

        _ = ExecuteThrottledAsyncAction(delay, asyncAction, true, cancellationToken, 
            () => _throttleEntries.TryRemove(key, out _));
    }
    
    private async Task ExecuteThrottledAction(TimeSpan delay, Action action, bool executeOnMainThread, 
        CancellationToken cancellationToken, Action cleanup)
    {
        try
        {
            await _timeProvider.Delay(delay, cancellationToken).ConfigureAwait(false);
            
            if (!cancellationToken.IsCancellationRequested)
            {
                if (executeOnMainThread)
                {
                    await _uiDispatcher.InvokeAsync(action).ConfigureAwait(false);
                }
                else
                {
                    action();
                }
            }
        }
        catch (OperationCanceledException)
        {
            // Expected when throttle is cancelled
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Throttled action failed: {ex.Message}");
        }
        finally
        {
            cleanup();
        }
    }

    private async Task ExecuteThrottledAsyncAction(TimeSpan delay, Func<Task> asyncAction, bool executeOnMainThread, 
        CancellationToken cancellationToken, Action cleanup)
    {
        try
        {
            await _timeProvider.Delay(delay, cancellationToken).ConfigureAwait(false);
            
            if (!cancellationToken.IsCancellationRequested)
            {
                if (executeOnMainThread)
                {
                    await _uiDispatcher.InvokeAsync(asyncAction).ConfigureAwait(false);
                }
                else
                {
                    await asyncAction().ConfigureAwait(false);
                }
            }
        }
        catch (OperationCanceledException)
        {
            // Expected when throttle is cancelled
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Throttled async action failed: {ex.Message}");
        }
        finally
        {
            cleanup();
        }
    }

    private ThrottleEntry GetOrCreateEntry(string key)
    {
        return _throttleEntries.AddOrUpdate(key,
            k => new ThrottleEntry(),
            (k, existing) => existing); // Reuse existing entry, cancellation happens in GetCancellationToken
    }

    public void Dispose()
    {
        if (_disposed) return;

        lock (_disposeLock)
        {
            if (_disposed) return;
            _disposed = true;

            foreach (var entry in _throttleEntries.Values)
            {
                entry.Dispose();
            }
            
            _throttleEntries.Clear();
        }
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(ThrottleService));
    }
}