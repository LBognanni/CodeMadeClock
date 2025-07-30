namespace CodeMade.ClockLib.Reactive.Throttling;

public class SystemTimeProvider : ITimeProvider
{
    public Task Delay(TimeSpan delay, CancellationToken cancellationToken = default)
    {
        return Task.Delay(delay, cancellationToken);
    }

    public DateTimeOffset Now => DateTimeOffset.Now;
}