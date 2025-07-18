using NodaTime;

namespace CodeMade.Graphics.Timed;

public interface ITimer
{
    Instant GetTime();
}