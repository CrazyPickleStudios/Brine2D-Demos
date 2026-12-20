// Marks an entity as a brick and holds its data. A component is plain data with no
// logic: the ball decides what a hit means, and GameScene counts the bricks that
// are left through a query on this type.

namespace BrickBreaker.Gameplay;

public class BrickComponent : Component
{
    public int Points { get; set; }
}
