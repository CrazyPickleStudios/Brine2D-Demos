// Counts down every LifetimeComponent and destroys the entity when it runs out.

using SpaceRocks.Components;

namespace SpaceRocks.Systems;

public class LifetimeSystem : UpdateSystemBase
{
    private CachedEntityQuery<LifetimeComponent>? _query;

    public override void OnStart(IEntityWorld world)
    {
        _query = world.CreateCachedQuery<LifetimeComponent>().Build();
    }

    public override void Update(IEntityWorld world, GameTime gameTime)
    {
        var dt = (float)gameTime.DeltaTime;

        _query!.ForEach((entity, lifetime) =>
        {
            lifetime.SecondsLeft -= dt;
            if (lifetime.SecondsLeft <= 0f)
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
    }
}
