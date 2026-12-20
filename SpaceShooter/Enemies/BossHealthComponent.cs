// Marks an enemy as a boss and tracks how many hits it can still take. It is a
// component because it is plain data that only some enemies have, and its mere
// presence is how other code recognises a boss. It also remembers the captured
// player ship the boss is carrying, if any. There is no logic here.
// Used by BulletSpawnerService, PlayerLifecycleService and GameScene.

namespace SpaceShooter.Enemies
{
    public class BossHealthComponent : Component
    {
        public int HitsRemaining = 2;
        public Entity? CapturedShipIndicator;
    }
}
