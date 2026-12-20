// Cleans up finished explosions. It ages each explosion and destroys the entity
// once its particles are gone, so they never pile up. It is a system because the
// rule applies to every explosion, not any one in particular.

namespace SpaceShooter.Effects
{
    public class ExplosionBurstSystem : UpdateSystemBase
    {
        private CachedEntityQuery<ParticleEmitterComponent, BurstEmitterComponent>? _query;

        public override void OnStart(IEntityWorld world)
        {
            _query = world.CreateCachedQuery<ParticleEmitterComponent, BurstEmitterComponent>().Build();
        }

        public override void Update(IEntityWorld world, GameTime gameTime)
        {
            var dt = (float)gameTime.DeltaTime;
            _query!.ForEach((entity, emitter, burst) =>
            {
                burst.Age += dt;
                if (burst.Age > BurstEmitterComponent.MinAgeBeforeCheck && emitter.ParticleCount == 0)
                {
                    entity.Destroy();
                }
            });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _query?.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
