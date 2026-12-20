// A system applies one rule to every entity that has the right components: here,
// anything with a ScreenWrapComponent wraps around the screen. Ships, rocks and
// shots all get it without knowing about each other.
//
// Box2D owns the position of a dynamic body, so it must be moved with Teleport.
// Writing to TransformComponent.Position would be overwritten on the next step.

using SpaceRocks.Common;
using SpaceRocks.Components;

namespace SpaceRocks.Systems;

public class ScreenWrapSystem : FixedUpdateSystemBase
{
    private CachedEntityQuery<ScreenWrapComponent, TransformComponent, PhysicsBodyComponent>? _query;

    public override int FixedUpdateOrder => SystemFixedUpdateOrder.PostPhysics;

    public override void OnStart(IEntityWorld world)
    {
        // Cached queries are built once and kept up to date by the world.
        _query = world.CreateCachedQuery<ScreenWrapComponent, TransformComponent, PhysicsBodyComponent>().Build();
    }

    public override void FixedUpdate(IEntityWorld world, GameTime fixedTime)
    {
        foreach (var (_, wrap, transform, body) in _query!)
        {
            var position = transform.Position;
            var wrapped = new Vector2(
                Wrap(position.X, DesignResolution.Width, wrap.Radius),
                Wrap(position.Y, DesignResolution.Height, wrap.Radius));

            if (wrapped != position)
            {
                body.Teleport(wrapped);
            }
        }
    }

    private static float Wrap(float value, float size, float margin)
    {
        if (value < -margin)
        {
            return size + margin;
        }

        if (value > size + margin)
        {
            return -margin;
        }

        return value;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _query?.Dispose();
        }
    }
}
