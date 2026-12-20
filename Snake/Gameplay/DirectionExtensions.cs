// Small helpers for Direction. Extension methods keep the enum itself plain while
// letting call sites read naturally: direction.Opposite(), direction.ToOffset().

namespace Snake.Gameplay;

public static class DirectionExtensions
{
    public static GridPoint ToOffset(this Direction direction) => direction switch
    {
        Direction.Up => new GridPoint(0, -1),
        Direction.Right => new GridPoint(1, 0),
        Direction.Down => new GridPoint(0, 1),
        Direction.Left => new GridPoint(-1, 0),
        _ => throw new ArgumentOutOfRangeException(nameof(direction))
    };

    public static Direction Opposite(this Direction direction) => (Direction)(((int)direction + 2) % 4);
}
