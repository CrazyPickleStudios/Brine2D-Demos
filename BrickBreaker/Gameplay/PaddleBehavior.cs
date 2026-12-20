// Moves the paddle from input and keeps it on screen. It is a behavior, not a
// system, because the logic belongs to exactly one entity. The paddle's physics
// body is kinematic, so moving its TransformComponent is enough: the physics system
// pushes the new position into Box2D on the next fixed step.

using BrickBreaker.Common;
using BrickBreaker.Controls;

namespace BrickBreaker.Gameplay;

public class PaddleBehavior : Behavior
{
    public const float Width = 104f;
    public const float Height = 24f;
    public const float MaxSpeed = 520f;

    private readonly GameActions _actions;
    private TransformComponent _transform = null!;

    /// <summary>Horizontal velocity in pixels per second, so the ball can pick up the paddle's motion.</summary>
    public float Velocity { get; private set; }

    public PaddleBehavior(GameActions actions)
    {
        _actions = actions;
    }

    protected override void OnAdded()
    {
        _transform = Entity.GetRequiredComponent<TransformComponent>();
    }

    public override void Update(GameTime gameTime)
    {
        var dt = (float)gameTime.DeltaTime;
        var position = _transform.Position;

        position.X += _actions.MoveX.ReadValue(Input) * MaxSpeed * dt;
        position.X = Math.Clamp(position.X, Width / 2f, DesignResolution.Width - Width / 2f);

        Velocity = dt > 0f ? (position.X - _transform.Position.X) / dt : 0f;
        _transform.Position = position;
    }
}
