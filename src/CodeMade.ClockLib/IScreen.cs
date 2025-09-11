namespace CodeMade.ClockLib;

// Core graphics abstractions
public record Size(int Width, int Height);
public record Point(int X, int Y);

public record Rectangle(int X, int Y, int Width, int Height)
{
    public Rectangle(Point location, Size size) : this(location.X, location.Y, size.Width, size.Height)
    {
    }
    
    public int Left => X;
    public int Top => Y;
    public int Right => X + Width;
    public int Bottom => Y + Height;

    public bool Contains(Rectangle other)
    {
        return Left <= other.Left &&
               Top <= other.Top &&
               Right >= other.Right &&
               Bottom >= other.Bottom;
    }

    public bool Contains(int x, int y)
    {
        return x >= Left && x <= Right && y >= Top && y <= Bottom;
    }

    public bool IntersectsWith(Rectangle other)
    {
        return Contains(other.Left, other.Top) ||
               Contains(other.Right, other.Top) ||
               Contains(other.Left, other.Bottom) ||
               Contains(other.Right, other.Bottom) ||
               other.Contains(Left, Top) ||
               other.Contains(Right, Top) ||
               other.Contains(Left, Bottom) ||
               other.Contains(Right, Bottom);
    }
}


// Screen management
public record Screen (Rectangle Bounds, float Scaling);

public interface IScreenProvider
{
    IEnumerable<Screen> AllScreens { get; }
}