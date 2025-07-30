namespace CodeMade.ClockLib.Reactive.Throttling;

public interface ITimeProvider
{
    Task Delay(TimeSpan delay, CancellationToken cancellationToken = default);
    DateTimeOffset Now { get; }
}