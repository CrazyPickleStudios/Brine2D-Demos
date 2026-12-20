// Destroys bullets once they leave the screen. It is a system because the rule
// applies to every bullet, every frame, and a system can run one rule over
// everything that matches a query without adding anything to each bullet. It finds
// bullets by tag ("Bullet" and "EnemyBullet").

namespace SpaceShooter.Weapons;

public class BulletCleanupSystem : UpdateSystemBase
{
    private CachedEntityQuery<TransformComponent>? _playerBulletQuery;
    private CachedEntityQuery<TransformComponent>? _enemyBulletQuery;

    public override void OnStart(IEntityWorld world)
    {
        _playerBulletQuery = world.CreateCachedQuery<TransformComponent>().WithTag("Bullet").Build();
        _enemyBulletQuery = world.CreateCachedQuery<TransformComponent>().WithTag("EnemyBullet").Build();
    }

    public override void Update(IEntityWorld world, GameTime gameTime)
    {
        _playerBulletQuery!.ForEach((entity, transform) => { if (transform.Position.Y < -16f) { entity.Destroy(); } });
        _enemyBulletQuery!.ForEach((entity, transform) => { if (transform.Position.Y > DesignResolution.Height + 16f) { entity.Destroy(); } });
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { _playerBulletQuery?.Dispose(); _enemyBulletQuery?.Dispose(); }
        base.Dispose(disposing);
    }
}
