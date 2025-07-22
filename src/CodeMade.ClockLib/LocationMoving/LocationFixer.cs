namespace CodeMade.ClockLib.LocationMoving;

public class LocationFixer : ILocationFixer
{
    private readonly IScreens _target;

    public LocationFixer(IScreens target)
    {
        _target = target;
    }

    public Point FixLocation(Point location, Size size)
    {
        var clockRect = new Rectangle(location, size);
        var clockPt = FindCenter(clockRect);
        var intersects = new List<Rectangle>();

        foreach (var screen in _target.Screens)
        {
            if (screen.Contains(clockRect))
            {
                return location;
            }
            else if (screen.IntersectsWith(clockRect))
            {
                intersects.Add(screen);
            }
        }

        return intersects.Count switch
        {
            0 => MoveToClosestScreen(location, clockPt, size),
            1 => MoveToScreen(location, intersects[0], size),
            _ => location
        };

    }

    private Point MoveToClosestScreen(Point location, Point clockPt, Size size)
    {
        var screens = _target.Screens.Select(s => (Screen: s, Distance: FindDistanceSquared(s, clockPt)));
        var closestScreen = screens.OrderBy(s => s.Distance).FirstOrDefault();
        if (closestScreen.Screen == default)
        {
            return location; // No screens available, return original location
        }
        return MoveToScreen(location, closestScreen.Screen, size);
    }

    private Point MoveToScreen(Point location, Rectangle screen, Size size)
    {
        if (location.X < screen.Left)
        {
            location = location with { X = screen.Left };
        }
        else if (location.X + size.Width > screen.Right)
        {
            location = location with { X = screen.Right - size.Width };
        }

        if (location.Y < screen.Top)
        {
            location = location with { Y = screen.Top };
        }
        else if (location.Y + size.Height > screen.Bottom)
        {
            location = location with { Y = screen.Bottom - size.Height };
        }

        return location;
    }

    private Point FindCenter(Rectangle bounds)
    {
        return new Point(bounds.Left + (bounds.Width / 2), bounds.Top + (bounds.Height / 2));
    }

    private decimal FindDistanceSquared(Rectangle bounds, Point pt)
    {
        var pt2 = FindCenter(bounds);
        return (pt.X - pt2.X) * (pt.X - pt2.X) + (pt.Y - pt2.Y) * (pt.Y - pt2.Y);
    }
}