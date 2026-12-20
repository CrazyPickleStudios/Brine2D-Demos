// Builds the enemy saucer, which enters from one side and leaves by the other.

using SpaceRocks.Behaviors;
using SpaceRocks.Common;

namespace SpaceRocks.Services;

public class SaucerFactory
{
    private readonly GameSprites _sprites;
    private readonly PhysicsLayerRegistry _layers;

    public SaucerFactory(GameSprites sprites, PhysicsLayerRegistry layers)
    {
        _sprites = sprites;
        _layers = layers;
    }

    /// <param name="target">Returns where to aim, or null when there is no ship.</param>
    public SaucerBehavior Spawn(IEntityWorld world, Func<Vector2?> target)
    {
        var direction = Random.Shared.Next(2) == 0 ? 1f : -1f;
        var position = new Vector2(
            direction > 0f ? -SaucerBehavior.Radius : DesignResolution.Width + SaucerBehavior.Radius,
            100f + Random.Shared.NextSingle() * (DesignResolution.Height - 200f));

        var saucer = world.CreateEntity("Saucer")
            .AddComponent<TransformComponent>(t => t.Position = position)
            .AddComponent<SpriteComponent>(s =>
            {
                s.SetRegion(_sprites.Saucer);
                s.Scale = new Vector2(0.65f);
                s.Layer = RenderLayers.Saucer;
            })
            .AddComponent<PhysicsBodyComponent>(b =>
            {
                b.BodyType = PhysicsBodyType.Dynamic;
                b.Shape = new CircleShape(SaucerBehavior.Radius);
                b.Layer = _layers.GetLayer(CollisionLayers.Saucer);
                b.CollisionMask = _layers.GetMask(CollisionLayers.Ship, CollisionLayers.PlayerShot);
            })
            .AddBehavior<SaucerBehavior>(behavior =>
            {
                behavior.Direction = direction;
                behavior.Target = target;
            });

        return saucer.GetRequiredBehavior<SaucerBehavior>();
    }
}
