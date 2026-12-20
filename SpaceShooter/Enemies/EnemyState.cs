// The phases an enemy moves through: Entering (flying in), Formation (sitting in
// the grid), Diving (attacking) and Settling (returning). It is an enum because an
// enemy is always in exactly one phase, and sharing one definition keeps the
// behaviours and systems in agreement. It is stored on enemies through
// EnemyStateComponent.

namespace SpaceShooter.Enemies
{
    public enum EnemyState { Entering, Formation, Diving, Settling }
}
