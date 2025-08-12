namespace CodeMade.ClockLib.Reactive;

public interface IDelayProvider
{
    Task Delay(TimeSpan delay, CancellationToken cancellationToken = default);
}