// Builds a capture orb with the right physics layers. It is a service because the
// setup needs the PhysicsLayerRegistry and is kept in one place for callers to
// share. EnemyDiveBehavior calls it.

namespace SpaceShooter.Capture
{
    public class CaptureOrbSpawnerService
    {
        private readonly PhysicsLayerRegistry _layers;

        private readonly EntityPrefab _orbPrefab = new EntityPrefab("CaptureOrb")
            .AddTag("EnemyBullet")
            .AddComponent<TransformComponent>()
            .AddComponent<VelocityComponent>(v => v.Value = new Vector2(0, 250f))
            .AddComponent<CaptureOrbComponent>();

        public CaptureOrbSpawnerService(PhysicsLayerRegistry layers)
        {
            _layers = layers;
        }

        public void Spawn(IEntityWorld world, Vector2 position, Entity sourceBoss)
        {
            var orb = _orbPrefab.Instantiate(world, position: position);
            var bossPos = sourceBoss.GetComponent<TransformComponent>()?.Position ?? position;
            orb.AddComponent<CaptureOrbComponent>(t =>
            {
                t.SourceBoss = sourceBoss;
                t.SourceBossPositionAtFire = bossPos;
            });
            orb.AddComponent<PhysicsBodyComponent>(b =>
            {
                b.BodyType = PhysicsBodyType.Kinematic;
                b.Shape = new CircleShape(24f); // matches the outer ring's rough footprint
                b.IsTrigger = true;
                b.Layer = _layers.GetLayer("EnemyBullet");
                b.CollisionMask = _layers.GetMask("Player");
            });
        }
    }
}
