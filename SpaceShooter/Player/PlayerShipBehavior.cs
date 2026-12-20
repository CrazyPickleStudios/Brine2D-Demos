// Controls the player's ship: moves it from input, keeps it on screen and asks the
// weapon to fire. It is a behaviour, not a system, because the logic belongs to
// exactly one entity. Behaviours are per-entity scripts with their own Update,
// while systems process everything that matches a query. The ship stands still
// while it has a PathFollowComponent, which happens during a capture.

namespace SpaceShooter.Player;

public class PlayerShipBehavior : Behavior
{
    private const float Speed = 200f;
    private const float ShipHalfWidth = 99f * ShipSizing.Scale / 2f;
    private readonly PlayerActions _actions;
    private TransformComponent _transform = null!;

    public PlayerShipBehavior(PlayerActions actions)
    {
        _actions = actions;
    }

    protected override void OnAdded()
    {
        _transform = Entity.GetRequiredComponent<TransformComponent>();
    }

    public override void Update(GameTime gameTime)
    {
        if (Entity.GetComponent<PathFollowComponent>() != null)
        {
            return;
        }

        var dt = (float)gameTime.DeltaTime;
        var x = _actions.MoveX.ReadValue(Input);
        var pos = _transform.Position;
        pos.X += x * Speed * dt;
        pos.X = Math.Clamp(pos.X, ShipHalfWidth, DesignResolution.Width - ShipHalfWidth);
        _transform.Position = pos;

        if (_actions.Fire.IsPressed(Input))
        {
            Entity.GetRequiredComponent<WeaponComponent>().FireRequested = true;
        }
    }
}
