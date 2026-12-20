// Creates explosions. Several places need one (bullet hits, player death, rescue),
// so the recipe lives in a single service. It creates a particle burst entity with
// a BurstEmitterComponent, and ExplosionBurstSystem removes it when it ends.

namespace SpaceShooter.Effects
{
    public class ExplosionService
    {
        public void Spawn(IEntityWorld world, Vector2 position)
        {
            var entity = world.CreateEntity("Explosion");

            entity.AddComponent<TransformComponent>(t => t.Position = position);
            entity.AddComponent<BurstEmitterComponent>();

            entity.AddComponent<ParticleEmitterComponent>(emitter =>
            {
                emitter.IsBurst = true;
                emitter.BurstCount = 60;
                emitter.MaxParticles = 60;
                emitter.ParticleLifetime = 0.8f;
                emitter.LifetimeVariation = 0.3f;
                emitter.StartColor = new Color(255, 255, 200, 255);
                emitter.EndColor = new Color(255, 100, 0, 0);
                emitter.StartSize = 10f;
                emitter.EndSize = 0f;
                emitter.InitialVelocity = new Vector2(0, -150);
                emitter.VelocitySpread = 360f;
                emitter.Gravity = new Vector2(0, 300);
                emitter.BlendMode = BlendMode.Additive;
            });

            entity.GetComponent<ParticleEmitterComponent>()!.Play(); // required — bursts don't auto-fire
        }
    }
}