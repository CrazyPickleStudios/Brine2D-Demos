// Holds an enemy's current EnemyState. It lives on the entity as a component,
// instead of inside one class, because several pieces of code need it: the dive
// behaviour changes it, and the systems, the bullet code and the scene read it.

namespace SpaceShooter.Enemies
{
    public class EnemyStateComponent : Component
    {
        public EnemyState State = EnemyState.Entering;
    }
}
