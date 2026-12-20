// Marks an entity as a boss's capture orb and carries what the orb needs to know:
// which boss fired it, where that boss was, and how long the orb has lived. It is
// a component because it is pure data. Movement, drawing and collisions are
// handled by other pieces that look for it.

namespace SpaceShooter.Capture
{
    public class CaptureOrbComponent : Component
    {
        public Entity? SourceBoss;
        public Vector2 SourceBossPositionAtFire;
        public float Age;
    }
}
