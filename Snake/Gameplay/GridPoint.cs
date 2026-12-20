// A cell on the grid. It is an immutable value type, so it can be compared and used
// as a dictionary or set key without surprises, and copying one never aliases state.

namespace Snake.Gameplay;

/// <summary>A cell on the grid. X counts columns from the left and Y counts rows from the top.</summary>
public readonly record struct GridPoint(int X, int Y)
{
    /// <summary>Adds two points, which is how a direction offset moves a cell.</summary>
    public static GridPoint operator +(GridPoint a, GridPoint b) => new(a.X + b.X, a.Y + b.Y);
}
