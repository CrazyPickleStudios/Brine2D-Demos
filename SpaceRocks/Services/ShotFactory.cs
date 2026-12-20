// Fires lasers for both sides. A shot is a trigger (sensor): it detects overlaps
// but never pushes anything, and hands each one to CombatService.

using SpaceRocks.Common;
using SpaceRocks.Components;

namespace SpaceRocks.Services;

public class ShotFactory
{
    private const float Radius = 5f;

    private readonly GameSprites _sprites;
    private readonly CombatService _combat;
    private readonly PhysicsLayerRegistry _layers;

    public ShotFactory(GameSprites sprites, CombatService combat, PhysicsLayerRegistry layers)
    {
        _sprites = sprites;
        _combat = combat;
        _layers = layers;
    }

    /// <param name="direction">Unit vector the shot travels along.</param>
    public void Fire(IEntityWorld world, Vector2 position, Vector2 direction, float speed, bool fromPlayer)
    {
        var shot = world.CreateEntity(fromPlayer ? "PlayerShot" : "SaucerShot")
            .AddComponent<TransformComponent>(t =>
            {
                t.Position = position;
                // The laser art points up, so rotate "up" onto the travel direction.
                t.Rotation = MathF.Atan2(direction.X, -direction.Y);
            })
            .AddComponent<SpriteComponent>(s =>
            {
                s.SetRegion(fromPlayer ? _sprites.PlayerShot : _sprites.SaucerShot);
                s.Scale = new Vector2(0.55f);
                s.Layer = RenderLayers.Shots;
            })
            .AddComponent<ShotComponent>(s => s.FromPlayer = fromPlayer)
            .AddComponent<LifetimeComponent>(l => l.SecondsLeft = fromPlayer ? 0.8f : 1.4f)
            .AddComponent<ScreenWrapComponent>(w => w.Radius = Radius)
            .AddComponent<PhysicsBodyComponent>(b =>
            {
                b.BodyType = PhysicsBodyType.Dynamic;
                b.Shape = new CircleShape(Radius);
                b.IsTrigger = true;
                b.FixedRotation = true;
                b.InitialLinearVelocity = direction * speed;
                b.Layer = _layers.GetLayer(fromPlayer ? CollisionLayers.PlayerShot : CollisionLayers.SaucerShot);
                b.CollisionMask = fromPlayer
                    ? _layers.GetMask(CollisionLayers.Rock, CollisionLayers.Saucer)
                    : _layers.GetMask(CollisionLayers.Ship);
            });

        shot.GetRequiredComponent<PhysicsBodyComponent>().OnTriggerEnter += other =>
        {
            if (other.Entity != null)
            {
                _combat.ResolveShot(shot, other.Entity);
            }
        };
    }
}
