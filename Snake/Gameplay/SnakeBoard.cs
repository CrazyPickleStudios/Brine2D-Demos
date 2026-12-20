// The rules of Snake and nothing else: where the snake is, where the food is, and
// what happens when the snake takes a step. It has no knowledge of the engine, so
// it is plain C# that can be unit tested, and the scene is free to render it however
// it likes. GameScene asks it to Step() on a timer and reacts to the outcome.

namespace Snake.Gameplay;

public class SnakeBoard
{
    private const int StartingLength = 3;

    private readonly int _columns;
    private readonly int _rows;
    private readonly Random _random;

    // Head first. A List is fine here: the snake is never more than a few hundred
    // cells long, and inserting at the front is cheap at that size.
    private readonly List<GridPoint> _segments = [];

    /// <summary>Creates a board of the given size with a short snake in the middle and one piece of food.</summary>
    public SnakeBoard(int columns, int rows, Random random)
    {
        _columns = columns;
        _rows = rows;
        _random = random;

        var center = new GridPoint(columns / 2, rows / 2);
        var trailingOffset = Direction.Left.ToOffset();

        // The head sits at the center, with the rest of the body trailing off to its left.
        for (var i = 0; i < StartingLength; i++)
        {
            _segments.Add(new GridPoint(center.X + (trailingOffset.X * i), center.Y + (trailingOffset.Y * i)));
        }

        Food = RandomFreeCell() ?? throw new InvalidOperationException("The board is too small.");
    }

    /// <summary>Every cell the snake occupies, head first.</summary>
    public IReadOnlyList<GridPoint> Segments => _segments;

    /// <summary>The cell the snake's head is in.</summary>
    public GridPoint Head => _segments[0];

    /// <summary>The cell the current piece of food is in.</summary>
    public GridPoint Food { get; private set; }

    /// <summary>The direction the snake last moved in. It cannot reverse onto itself.</summary>
    public Direction Heading { get; private set; } = Direction.Right;

    /// <summary>
    /// Moves the snake one cell. A request to reverse onto itself is ignored, and the
    /// snake carries on in its current heading instead.
    /// </summary>
    public StepOutcome Step(Direction direction)
    {
        if (CanTurnTo(direction))
        {
            Heading = direction;
        }

        var next = Head + Heading.ToOffset();
        var willEat = next == Food;

        if (IsOutOfBounds(next) || HitsSnake(next, willEat))
        {
            return StepOutcome.Died;
        }

        _segments.Insert(0, next);

        if (!willEat)
        {
            _segments.RemoveAt(_segments.Count - 1);

            return StepOutcome.Moved;
        }

        var freeCell = RandomFreeCell();

        if (freeCell is null)
        {
            return StepOutcome.Won;
        }

        Food = freeCell.Value;

        return StepOutcome.Ate;
    }

    private bool CanTurnTo(Direction direction) => direction != Heading.Opposite();

    private bool IsOutOfBounds(GridPoint cell)
        => cell.X < 0 || cell.X >= _columns || cell.Y < 0 || cell.Y >= _rows;

    // When the snake isn't growing, its tail moves out of the way on this same step,
    // so the head may legally move into the cell the tail is leaving. Only the cells
    // that will still be occupied afterwards count as a collision.
    private bool HitsSnake(GridPoint cell, bool willEat)
    {
        var segmentsStillOccupied = willEat ? _segments.Count : _segments.Count - 1;

        for (var i = 0; i < segmentsStillOccupied; i++)
        {
            if (_segments[i] == cell)
            {
                return true;
            }
        }

        return false;
    }

    private GridPoint? RandomFreeCell()
    {
        var free = new List<GridPoint>();

        for (var y = 0; y < _rows; y++)
        {
            for (var x = 0; x < _columns; x++)
            {
                var cell = new GridPoint(x, y);

                if (!_segments.Contains(cell))
                {
                    free.Add(cell);
                }
            }
        }

        return free.Count == 0 ? null : free[_random.Next(free.Count)];
    }
}
