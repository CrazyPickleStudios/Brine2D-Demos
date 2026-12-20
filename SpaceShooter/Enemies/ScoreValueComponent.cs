// How many points an enemy is worth, in formation and while diving. It is a
// component so GameScene can set the values per enemy type when it spawns them,
// and the bullet code can award points without knowing which enemy it hit.

namespace SpaceShooter.Enemies;

public class ScoreValueComponent : Component
{
    public int Points { get; set; }
    public int DivingPoints { get; set; }
}
