namespace CodeMade.ClockLib.Reactive;

public class SystemTimeProvider : ITimeProvider
{
    public Task Delay(TimeSpan delay, CancellationToken cancellationToken = default)
    {
        return Task.Delay(delay, cancellationToken);
    }
}