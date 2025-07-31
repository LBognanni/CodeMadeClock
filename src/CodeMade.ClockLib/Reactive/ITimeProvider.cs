namespace CodeMade.ClockLib.Reactive;

public interface ITimeProvider
{
    Task Delay(TimeSpan delay, CancellationToken cancellationToken = default);
}