// The enemy counterpart of BulletSpawnerService. It builds an enemy bullet from a
// prefab and sets its physics layers, so that setup lives in one place.
// EnemyDiveBehavior calls it.

namespace SpaceShooter.Weapons
{
    public class EnemyBulletSpawnerService
    {
        private readonly PhysicsLayerRegistry _layers;

        private readonly EntityPrefab _bulletPrefab = new EntityPrefab("EnemyBullet")
            .AddTag("EnemyBullet")
            .AddComponent<TransformComponent>(t => t.Rotation = MathF.PI)
            .AddComponent<VelocityComponent>(v => v.Value = new Vector2(0, 300f))
            .AddComponent<SpriteComponent>(s =>
            {
                s.TexturePath = Assets.LaserRed01;
                s.Scale = new Vector2(BulletSizing.Scale, BulletSizing.Scale);
            });

        public EnemyBulletSpawnerService(PhysicsLayerRegistry layers)
        {
            _layers = layers;
        }

        public void Spawn(IEntityWorld world, Vector2 position)
        {
            var bullet = _bulletPrefab.Instantiate(world, position: position);

            bullet.AddComponent<PhysicsBodyComponent>(b =>
            {
                b.BodyType = PhysicsBodyType.Kinematic;
                b.Shape = new BoxShape(9f * BulletSizing.Scale, 54f * BulletSizing.Scale);
                b.IsTrigger = true;
                b.Layer = _layers.GetLayer("EnemyBullet");
                b.CollisionMask = _layers.GetMask("Player");
            });
        }
    }
}
