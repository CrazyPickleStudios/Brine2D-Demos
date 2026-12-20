// What happened when the snake took a step. SnakeBoard.Step returns it and the scene
// reacts to it.

namespace Snake.Gameplay;

public enum StepOutcome
{
    /// <summary>The snake moved into an empty cell.</summary>
    Moved,

    /// <summary>The snake moved onto the food and grew by one.</summary>
    Ate,

    /// <summary>The snake hit a wall or itself.</summary>
    Died,

    /// <summary>The snake ate the last piece of food and filled the board.</summary>
    Won
}
