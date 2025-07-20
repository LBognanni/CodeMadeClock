namespace CodeMade.ClockLib.LocationMoving;

public interface ILocationFixer
{
    Point FixLocation(Point location, Size size);
}