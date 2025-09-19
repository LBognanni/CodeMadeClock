using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace CodeMade.Graphics;

/// <summary>
/// A generic shape composed of a series of points.
/// </summary>
/// <example>
/// {
///     "$type": "Shape",
///     "Color": "#8bf",
///     "Path": "-1.75,6.5 -1.75,-20.5 1.75,-20.5 1.75,6.5"
/// }
/// </example>
public class Shape : IShape
{
    /// <summary>
    /// Fill color or gradient.
    /// </summary>
    /// <see cref="Colors"/>
    public string Color { get; set; } = "black";

    /// <summary>
    /// A string value containing all the x and y positions for each point separated by space or comma.
    /// Example: "0,1 1,1 1,0 0,0" will be a rectangle 1 point in size.
    /// </summary>
    public string? Path { get; set; } = string.Empty;

    /// <summary>
    /// Initializes a new instance of the Shape class.
    /// </summary>
    public Shape()
    {
    }

    /// <summary>
    /// Initializes a new instance of the Shape class with the specified path.
    /// </summary>
    /// <param name="path">A string containing all the x and y positions for each point.</param>
    public Shape(string path)
    {
        Path = path;
    }

    /// <summary>
    /// Initializes a new instance of the Shape class with the specified path and color.
    /// </summary>
    /// <param name="path">A string containing all the x and y positions for each point.</param>
    /// <param name="color">Fill color or gradient.</param>
    public Shape(string path, string color)
    {
        Path = path;
        Color = color;
    }

    /// <summary>
    /// Draws the shape on the specified canvas.
    /// </summary>
    /// <param name="canvas">The canvas to draw on.</param>
    public void Draw(SKCanvas canvas)
    {
        if (string.IsNullOrWhiteSpace(Path))
            return;

        var vertices = ParsePath(Path);
        if (vertices.Count < 3)
            return; // Need at least 3 points to draw a shape

        using var path = new SKPath();
        var firstVertex = vertices[0];
        path.MoveTo((float)firstVertex.X, (float)firstVertex.Y);

        for (int i = 1; i < vertices.Count; i++)
        {
            var vertex = vertices[i];
            path.LineTo((float)vertex.X, (float)vertex.Y);
        }

        path.Close(); // Close the path to form a complete shape

        var bounds = path.Bounds;
        using var paint = Colors.ParseColor(Color, bounds);
        paint.Style = SKPaintStyle.Fill;
        paint.IsAntialias = true;

        canvas.DrawPath(path, paint);
    }

    /// <summary>
    /// Gets the bounding rectangle of the shape.
    /// </summary>
    public SKRect Bounds
    {
        get
        {
            if (string.IsNullOrWhiteSpace(Path))
                return SKRect.Empty;

            var vertices = ParsePath(Path);
            if (vertices.Count == 0)
                return SKRect.Empty;

            var minX = vertices.Min(v => v.X);
            var maxX = vertices.Max(v => v.X);
            var minY = vertices.Min(v => v.Y);
            var maxY = vertices.Max(v => v.Y);

            return new SKRect((float)minX, (float)minY, (float)maxX, (float)maxY);
        }
    }

    /// <summary>
    /// Parses a path string into a list of vertices.
    /// </summary>
    /// <param name="pathString">The path string to parse.</param>
    /// <returns>A list of vertices representing the path.</returns>
    private static List<Vertex> ParsePath(string pathString)
    {
        var vertices = new List<Vertex>();

        if (string.IsNullOrWhiteSpace(pathString))
            return vertices;

        try
        {
            // Split by spaces to get coordinate pairs
            var coordinatePairs = pathString.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var pair in coordinatePairs)
            {
                if (string.IsNullOrWhiteSpace(pair))
                    continue;

                // Split by comma to get x and y coordinates
                var coordinates = pair.Split(',');
                if (coordinates.Length == 2)
                {
                    if (double.TryParse(coordinates[0].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var x) &&
                        double.TryParse(coordinates[1].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var y))
                    {
                        vertices.Add(new Vertex(x, y));
                    }
                }
            }
        }
        catch
        {
            // If parsing fails, return empty list
            vertices.Clear();
        }

        return vertices;
    }
}
