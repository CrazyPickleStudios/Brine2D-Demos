// Where an entity sits on the grid. A component is plain data with no logic: game
// code says which cell an entity is in, and GridPositionSystem turns that into
// pixels. Nothing else needs to know the cell size.

namespace Snake.Gameplay;

public class GridPositionComponent : Component
{
    /// <summary>The grid cell the entity sits in.</summary>
    public GridPoint Cell { get; set; }
}
