// Ticks every weapon's cooldown and spawns a bullet when a fire was requested and
// the weapon is ready. Anything with a WeaponComponent and a TransformComponent
// can shoot, not only the player. BulletSpawnerService is supplied through the
// constructor by the DI container.

namespace SpaceShooter.Weapons;

public class WeaponSystem : UpdateSystemBase
{
    private CachedEntityQuery<WeaponComponent, TransformComponent>? _query;
    private readonly BulletSpawnerService _bullets;

    public WeaponSystem(BulletSpawnerService bullets)
    {
        _bullets = bullets;
    }

    public override void OnStart(IEntityWorld world)
    {
        _query = world.CreateCachedQuery<WeaponComponent, TransformComponent>().Build();
    }

    public override void Update(IEntityWorld world, GameTime gameTime)
    {
        var dt = (float)gameTime.DeltaTime;

        _query!.ForEach((entity, weapon, transform) =>
        {
            weapon.Cooldown -= dt;

            if (weapon.FireRequested && weapon.Cooldown <= 0f)
            {
                _bullets.Spawn(world, transform.Position);
                weapon.Cooldown = weapon.CooldownDuration;
            }

            weapon.FireRequested = false;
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
