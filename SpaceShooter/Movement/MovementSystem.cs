// Applies velocity to position for everything that has both a VelocityComponent and
// a TransformComponent. Bullets and capture orbs get all their movement from this
// system, so none of them needs movement code of its own.

namespace SpaceShooter.Movement
{
    public class MovementSystem : UpdateSystemBase
    {
        private CachedEntityQuery<VelocityComponent, TransformComponent>? _query;

        public override void OnStart(IEntityWorld world)
        {
            _query = world.CreateCachedQuery<VelocityComponent, TransformComponent>().Build();
        }

        public override void Update(IEntityWorld world, GameTime gameTime)
        {
            var dt = (float)gameTime.DeltaTime;
            _query!.ForEach((entity, velocity, transform) =>
            {
                transform.Position += velocity.Value * dt;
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
