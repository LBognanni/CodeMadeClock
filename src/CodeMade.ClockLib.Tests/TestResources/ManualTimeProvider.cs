using CodeMade.ClockLib.Reactive;
using CodeMade.ClockLib.Reactive.Throttling;

namespace CodeMade.ClockLib.Tests.TestResources;

public class ManualTimeProvider : IDelayProvider, IDisposable
{
    private DateTimeOffset _currentTime = DateTimeOffset.Now;
    private readonly List<DelayOperation> _pendingDelays = new();
    private readonly object _lock = new object();
    private bool _disposed = false;

    private DateTimeOffset Now
    {
        get
        {
            lock (_lock)
            {
                return _currentTime;
            }
        }
    }

    public Task Delay(TimeSpan delay, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            var operation = new DelayOperation(_currentTime + delay, cancellationToken);
            _pendingDelays.Add(operation);
            return operation.Task;
        }
    }
    
    public void AdvanceTime(int milliseconds) => AdvanceTime(TimeSpan.FromMilliseconds(milliseconds));

    public void AdvanceTime(TimeSpan timeSpan)
    {
        lock (_lock)
        {
            _currentTime += timeSpan;
            
            // Complete any delays that should have finished
            var completedDelays = new List<DelayOperation>();
            foreach (var delay in _pendingDelays)
            {
                if (_currentTime >= delay.CompletionTime && !delay.IsCompleted)
                {
                    completedDelays.Add(delay);
                }
            }

            // Clear the synchronization context while completing delays: when one is set (NUnit 5 sets one
            // for every test), .NET queues ConfigureAwait(false) continuations to the thread pool instead
            // of running them inline, so code awaiting a delay would not have run when AdvanceTime returns.
            var synchronizationContext = SynchronizationContext.Current;
            SynchronizationContext.SetSynchronizationContext(null);
            try
            {
                foreach (var completed in completedDelays)
                {
                    _pendingDelays.Remove(completed);
                    completed.Complete();
                }
            }
            finally
            {
                SynchronizationContext.SetSynchronizationContext(synchronizationContext);
            }
        }
    }

    public void SetTime(DateTimeOffset time)
    {
        AdvanceTime(time - Now);
    }

    private class DelayOperation
    {
        private readonly TaskCompletionSource<bool> _taskCompletionSource = new();
        private readonly CancellationTokenRegistration _cancellationRegistration;

        public DelayOperation(DateTimeOffset completionTime, CancellationToken cancellationToken)
        {
            CompletionTime = completionTime;
            
            if (cancellationToken.CanBeCanceled)
            {
                _cancellationRegistration = cancellationToken.Register(() =>
                {
                    _taskCompletionSource.TrySetCanceled(cancellationToken);
                });
            }
        }

        public DateTimeOffset CompletionTime { get; }
        public Task Task => _taskCompletionSource.Task;
        public bool IsCompleted => _taskCompletionSource.Task.IsCompleted;

        public void Complete()
        {
            _cancellationRegistration.Dispose();
            _taskCompletionSource.TrySetResult(true);
        }
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            lock (_lock)
            {
                foreach (var delay in _pendingDelays.ToArray())
                {
                    delay.Complete();
                }
                _disposed = true;
            }
        }        
    }
}