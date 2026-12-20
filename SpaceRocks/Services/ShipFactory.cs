// Builds the player's ship. The engine flame and shield are child entities: they
// follow the ship's position and rotation without any code of their own.

using SpaceRocks.Behaviors;
using SpaceRocks.Common;
using SpaceRocks.Components;
using Brine2D.Rendering.TextureAtlas;

namespace SpaceRocks.Services;

public class ShipFactory
{
    private const float ShipScale = 0.6f;

    private readonly GameSprites _sprites;
    private readonly PhysicsLayerRegistry _layers;

    public ShipFactory(GameSprites sprites, PhysicsLayerRegistry layers)
    {
        _sprites = sprites;
        _layers = layers;
    }

    public ShipBehavior Spawn(IEntityWorld world, Vector2 position)
    {
        var ship = world.CreateEntity("Ship")
            .AddComponent<TransformComponent>(t => t.Position = position)
            .AddComponent<SpriteComponent>(s =>
            {
                s.SetRegion(_sprites.Ship);
                s.Scale = new Vector2(ShipScale);
                s.Layer = RenderLayers.Ship;
            })
            .AddComponent<ScreenWrapComponent>(w => w.Radius = ShipBehavior.Radius)
            .AddComponent<PhysicsBodyComponent>(b =>
            {
                b.BodyType = PhysicsBodyType.Dynamic;
                b.Shape = new CircleShape(ShipBehavior.Radius);
                b.Restitution = 0.6f;
                b.SurfaceFriction = 0f;
                b.Layer = _layers.GetLayer(CollisionLayers.Ship);
                b.CollisionMask = _layers.GetMask(
                    CollisionLayers.Rock, CollisionLayers.Saucer, CollisionLayers.SaucerShot);
            });

        var flame = CreatePart(world, ship, "Flame", new Vector2(0f, 34f), _sprites.Flame,
            scale: 1f, RenderLayers.Flame);
        var shield = CreatePart(world, ship, "Shield", Vector2.Zero, _sprites.Shield,
            scale: 0.5f, RenderLayers.Shield);

        ship.AddBehavior<ShipBehavior>(behavior =>
        {
            behavior.Flame = flame;
            behavior.Shield = shield;
        });

        return ship.GetRequiredBehavior<ShipBehavior>();
    }

    private static SpriteComponent CreatePart(
        IEntityWorld world, Entity parent, string name, Vector2 offset, AtlasRegion region, float scale, byte layer)
    {
        var part = world.CreateEntity(name)
            .AddComponent<TransformComponent>()
            .AddComponent<SpriteComponent>(s =>
            {
                s.SetRegion(region);
                s.Scale = new Vector2(scale);
                s.Layer = layer;
            });

        parent.AddChild(part);

        // Set after parenting: local values are relative to the parent.
        part.GetRequiredComponent<TransformComponent>().LocalPosition = offset;

        return part.GetRequiredComponent<SpriteComponent>();
    }
}
