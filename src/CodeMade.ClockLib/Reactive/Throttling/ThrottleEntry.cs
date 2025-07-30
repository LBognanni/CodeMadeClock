namespace CodeMade.ClockLib.Reactive.Throttling;

public class ThrottleEntry
{
    private CancellationTokenSource? _cancellationTokenSource;
    private readonly object _lock = new object();

    public CancellationToken GetCancellationToken()
    {
        lock (_lock)
        {
            Cancel(); // Cancel any existing operation
            _cancellationTokenSource = new CancellationTokenSource();
            return _cancellationTokenSource.Token;
        }
    }

    public void Cancel()
    {
        lock (_lock)
        {
            _cancellationTokenSource?.Cancel();
            _cancellationTokenSource?.Dispose();
            _cancellationTokenSource = null;
        }
    }

    public void Dispose()
    {
        Cancel();
    }
}