// Short-lived visual effects. Several things explode, so the particle recipe lives
// here once. Each explosion is its own entity that removes itself when finished.

namespace SpaceRocks.Services;

public class EffectsService
{
    public void Explode(IEntityWorld world, Vector2 position, Color color, int particles, float speed)
    {
        var entity = world.CreateEntity("Explosion")
            .AddComponent<TransformComponent>(t => t.Position = position)
            .AddComponent<ParticleEmitterComponent>(emitter =>
            {
                emitter.IsBurst = true;
                emitter.BurstCount = particles;
                emitter.MaxParticles = particles;
                emitter.ParticleLifetime = 0.7f;
                emitter.LifetimeVariation = 0.4f;
                emitter.StartColor = color;
                emitter.EndColor = new Color(color.R, color.G, color.B, 0);
                emitter.StartSize = 7f;
                emitter.EndSize = 0f;
                emitter.InitialVelocity = new Vector2(0f, -speed);
                emitter.VelocitySpread = 360f;
                emitter.SpeedVariation = 0.8f;
                emitter.Gravity = Vector2.Zero;
                emitter.BlendMode = BlendMode.Additive;
            });

        var burst = entity.GetRequiredComponent<ParticleEmitterComponent>();
        burst.OnEmitterFinished = entity.Destroy;
        burst.Play();
    }
}
