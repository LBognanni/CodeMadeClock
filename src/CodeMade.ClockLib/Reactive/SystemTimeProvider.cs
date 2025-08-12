using CodeMade.Graphics.Timed;
using NodaTime;

namespace CodeMade.ClockLib.Reactive;

public class SystemTimeProvider : ITimeProvider, IDelayProvider
{
    public Instant GetTime() => SystemClock.Instance.GetCurrentInstant();

    public Task Delay(TimeSpan delay, CancellationToken cancellationToken = default) => Task.Delay(delay, cancellationToken);
}