namespace CodeMade.Graphics;

/// <summary>
/// Represents a point with X and Y coordinates.
/// </summary>
/// <example>
/// {
///     "X": 20,
///     "Y": 33.5
/// }
/// </example>
public class Vertex
{
    /// <summary>
    /// X Coordinate.
    /// </summary>
    public double X { get; set; }

    /// <summary>
    /// Y Coordinate.
    /// </summary>
    public double Y { get; set; }

    /// <summary>
    /// Initializes a new instance of the Vertex class with coordinates (0, 0).
    /// </summary>
    public Vertex()
    {
        X = 0;
        Y = 0;
    }

    /// <summary>
    /// Initializes a new instance of the Vertex class with the specified coordinates.
    /// </summary>
    /// <param name="x">The X coordinate.</param>
    /// <param name="y">The Y coordinate.</param>
    public Vertex(double x, double y)
    {
        X = x;
        Y = y;
    }

    /// <summary>
    /// Returns a string representation of the vertex.
    /// </summary>
    /// <returns>A string in the format "X: {X}, Y: {Y}".</returns>
    public override string ToString()
    {
        return $"X: {X}, Y: {Y}";
    }

    /// <summary>
    /// Determines whether the specified object is equal to the current vertex.
    /// </summary>
    /// <param name="obj">The object to compare with the current vertex.</param>
    /// <returns>true if the specified object is equal to the current vertex; otherwise, false.</returns>
    public override bool Equals(object? obj)
    {
        if (obj is Vertex other)
        {
            return Math.Abs(X - other.X) < double.Epsilon && Math.Abs(Y - other.Y) < double.Epsilon;
        }
        return false;
    }

    /// <summary>
    /// Returns a hash code for the current vertex.
    /// </summary>
    /// <returns>A hash code for the current vertex.</returns>
    public override int GetHashCode()
    {
        return HashCode.Combine(X, Y);
    }
}
