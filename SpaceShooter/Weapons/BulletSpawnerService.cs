// Spawns the player's bullets and decides what happens when one hits something.
// It is a service because this logic is shared and isn't tied to one entity or
// query: WeaponSystem calls it, and GameScene listens to its BossKilledWithCapture
// event. It is registered as scoped, so everything in the same scope shares one
// instance. The bullet is described once as an EntityPrefab and instantiated per
// shot.

namespace SpaceShooter.Weapons;

public class BulletSpawnerService
{
    private readonly PhysicsLayerRegistry _layers;
    private readonly ScoreService _score;

    public event Action<Entity>? BossKilledWithCapture;

    private readonly EntityPrefab _bulletPrefab = new EntityPrefab("Bullet")
        .AddTag("Bullet")
        .AddComponent<TransformComponent>()
        .AddComponent<VelocityComponent>(v => v.Value = new Vector2(0, -400f))
        .AddComponent<SpriteComponent>(s =>
        {
            s.TexturePath = Assets.LaserBlue01;
            s.Scale = new Vector2(BulletSizing.Scale, BulletSizing.Scale);
        });

    public BulletSpawnerService(PhysicsLayerRegistry layers, ScoreService score)
    {
        _layers = layers;
        _score = score;
    }

    public void Spawn(IEntityWorld world, Vector2 position)
    {
        var bullet = _bulletPrefab.Instantiate(world, position: position);

        bullet.AddComponent<PhysicsBodyComponent>(b =>
        {
            b.BodyType = PhysicsBodyType.Kinematic;
            b.Shape = new BoxShape(9f * BulletSizing.Scale, 54f * BulletSizing.Scale);
            b.IsTrigger = true;
            b.Layer = _layers.GetLayer("PlayerBullet");
            b.CollisionMask = _layers.GetMask("Enemy");
        });

        bullet.GetRequiredComponent<PhysicsBodyComponent>().OnTriggerEnter += other =>
        {
            if (other.Entity != null)
            {
                var bossHealth = other.Entity.GetComponent<BossHealthComponent>();
                if (bossHealth != null && bossHealth.HitsRemaining > 1)
                {
                    bossHealth.HitsRemaining--;
                    var sprite = other.Entity.GetComponent<SpriteComponent>();
                    if (sprite != null)
                    {
                        sprite.Tint = new Color(150, 255, 150);
                    }

                    bullet.Destroy();
                    return;
                }

                var scoreValue = other.Entity.GetComponent<ScoreValueComponent>();
                var state = other.Entity.GetComponent<EnemyStateComponent>();
                if (scoreValue != null)
                {
                    var points = (state?.State == EnemyState.Diving) ? scoreValue.DivingPoints : scoreValue.Points;
                    _score.AddPoints(points);
                }

                if (bossHealth?.CapturedShipIndicator != null)
                {
                    BossKilledWithCapture?.Invoke(other.Entity);
                }

                other.Entity.Destroy();
            }
            bullet.Destroy();
        };
    }
}
