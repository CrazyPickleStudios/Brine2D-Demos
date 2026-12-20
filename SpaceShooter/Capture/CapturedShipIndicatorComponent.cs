// Marks the small ghost ship that trails a boss after it has captured the player,
// and remembers which boss owns it. It is a component so CapturedShipIndicatorSystem
// can find every indicator and keep it attached to its boss.

namespace SpaceShooter.Capture
{
    public class CapturedShipIndicatorComponent : Component
    {
        public Entity OwnerBoss = null!;
    }
}
