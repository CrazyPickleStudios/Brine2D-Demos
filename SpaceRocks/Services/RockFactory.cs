// Builds rocks. Everything that differs between the three sizes sits in one table,
// so balancing the game means editing numbers in one place.

using SpaceRocks.Common;
using SpaceRocks.Components;

namespace SpaceRocks.Services;

public class RockFactory
{
    private readonly record struct RockStats(float Radius, float MinSpeed, float MaxSpeed, int Points);

    private readonly GameSprites _sprites;
    private readonly PhysicsLayerRegistry _layers;

    public RockFactory(GameSprites sprites, PhysicsLayerRegistry layers)
    {
        _sprites = sprites;
        _layers = layers;
    }

    private static RockStats StatsFor(RockSize size) => size switch
    {
        RockSize.Large => new(Radius: 44f, MinSpeed: 40f, MaxSpeed: 90f, Points: 20),
        RockSize.Medium => new(Radius: 20f, MinSpeed: 80f, MaxSpeed: 140f, Points: 50),
        _ => new(Radius: 13f, MinSpeed: 120f, MaxSpeed: 200f, Points: 100),
    };

    public static int PointsFor(RockSize size) => StatsFor(size).Points;

    public void Spawn(IEntityWorld world, RockSize size, Vector2 position)
    {
        var stats = StatsFor(size);
        var heading = Random.Shared.NextSingle() * MathF.Tau;
        var speed = Range(stats.MinSpeed, stats.MaxSpeed);

        world.CreateEntity("Rock")
            .AddComponent<TransformComponent>(t => t.Position = position)
            .AddComponent<SpriteComponent>(s =>
            {
                s.SetRegion(_sprites.RandomRock(size));
                s.Layer = RenderLayers.Rocks;
            })
            .AddComponent<RockComponent>(r => r.Size = size)
            .AddComponent<ScreenWrapComponent>(w => w.Radius = stats.Radius)
            .AddComponent<PhysicsBodyComponent>(b =>
            {
                // Dynamic bodies are moved by Box2D: give them a velocity and forget them.
                b.BodyType = PhysicsBodyType.Dynamic;
                b.Shape = new CircleShape(stats.Radius);
                b.Restitution = 1f;
                b.SurfaceFriction = 0f;
                b.InitialLinearVelocity = new Vector2(MathF.Cos(heading), MathF.Sin(heading)) * speed;
                b.InitialAngularVelocity = Range(-1.5f, 1.5f);
                b.Layer = _layers.GetLayer(CollisionLayers.Rock);
                b.CollisionMask = _layers.GetMask(CollisionLayers.Ship, CollisionLayers.PlayerShot);
            });
    }

    private static float Range(float min, float max) => min + Random.Shared.NextSingle() * (max - min);
}
