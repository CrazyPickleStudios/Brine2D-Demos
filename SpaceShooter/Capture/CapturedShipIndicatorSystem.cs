// Keeps each captured-ship indicator trailing just below its boss. It is a system
// because it is the same small rule applied to every matching entity each frame.
// The data it uses lives in CapturedShipIndicatorComponent.

namespace SpaceShooter.Capture
{
    public class CapturedShipIndicatorSystem : UpdateSystemBase
    {
        private CachedEntityQuery<CapturedShipIndicatorComponent, TransformComponent>? _query;

        public override void OnStart(IEntityWorld world)
        {
            _query = world.CreateCachedQuery<CapturedShipIndicatorComponent, TransformComponent>().Build();
        }

        public override void Update(IEntityWorld world, GameTime gameTime)
        {
            _query!.ForEach((entity, indicator, transform) =>
            {
                var bossTransform = indicator.OwnerBoss.GetComponent<TransformComponent>();
                if (bossTransform != null)
                {
                    transform.Position = bossTransform.Position + new Vector2(0, 50f); // trails slightly below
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
