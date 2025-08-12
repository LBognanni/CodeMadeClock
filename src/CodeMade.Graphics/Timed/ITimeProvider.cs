using NodaTime;

namespace CodeMade.Graphics.Timed;

public interface ITimeProvider
{
    Instant GetTime();
}