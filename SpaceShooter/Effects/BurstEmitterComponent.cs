// Flags a particle emitter as a one-shot explosion and records how long it has
// existed. It is a component so ExplosionBurstSystem can find every explosion and
// clean it up once its particles are gone.

namespace SpaceShooter.Effects
{
    public class BurstEmitterComponent : Component
    {
        public float Age;
        public const float MinAgeBeforeCheck = 0.1f;
    }
}
