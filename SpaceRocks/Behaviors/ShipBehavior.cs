// Flies the player's ship. A behavior (rather than a system) suits logic that
// belongs to exactly one entity. Its dependencies arrive through the constructor,
// just like any other class resolved by DI.

using SpaceRocks.Controls;
using SpaceRocks.Services;

namespace SpaceRocks.Behaviors;

public class ShipBehavior : Behavior
{
    public const float Radius = 22f;

    private const float TurnSpeed = 4.2f;          // radians per second
    private const float Acceleration = 420f;       // pixels per second, per second
    private const float Drag = 0.6f;               // fraction of speed bled off per second
    private const float MaxSpeed = 450f;
    private const float FireInterval = 0.2f;
    private const float ShotSpeed = 750f;
    private const float ShieldDuration = 3f;

    private readonly GameActions _actions;
    private readonly GameAssets _assets;
    private readonly ShotFactory _shots;
    private readonly CombatService _combat;

    private TransformComponent _transform = null!;
    private PhysicsBodyComponent _body = null!;
    private float _fireCooldown;
    private float _shieldTime = ShieldDuration;
    private nint _thrustTrack;

    public SpriteComponent Flame { get; set; } = null!;
    public SpriteComponent Shield { get; set; } = null!;

    /// <summary>A freshly spawned ship is protected for a few seconds.</summary>
    public bool IsShielded => _shieldTime > 0f;

    public bool IsDestroyed { get; set; }

    public ShipBehavior(GameActions actions, GameAssets assets, ShotFactory shots, CombatService combat)
    {
        _actions = actions;
        _assets = assets;
        _shots = shots;
        _combat = combat;
    }

    /// <summary>The direction the nose points. Rotation 0 is straight up.</summary>
    private Vector2 Forward => new(MathF.Sin(_transform.Rotation), -MathF.Cos(_transform.Rotation));

    protected override void OnAdded()
    {
        _transform = Entity.GetRequiredComponent<TransformComponent>();
        _body = Entity.GetRequiredComponent<PhysicsBodyComponent>();

        // Stay is needed as well as Enter: a rock may already be touching the ship
        // at the moment the shield runs out.
        _body.OnCollisionEnter += (other, _) => OnBumped(other.Entity, isNewContact: true);
        _body.OnCollisionStay += (other, _) => OnBumped(other.Entity, isNewContact: false);

        Flame.IsEnabled = false;
        Audio.PlaySound(_assets.ShieldUp.Value, volume: 0.5f);
    }

    // Per-frame work: timers, shooting and visuals.
    public override void Update(GameTime gameTime)
    {
        var dt = (float)gameTime.DeltaTime;
        _fireCooldown -= dt;
        _shieldTime -= dt;

        if (_actions.Fire.IsDown(Input) && _fireCooldown <= 0f)
        {
            Fire();
        }

        var thrusting = _actions.Thrust.IsDown(Input);
        Flame.IsEnabled = thrusting;
        Flame.Scale = new Vector2(1f, 0.8f + Random.Shared.NextSingle() * 0.4f);
        SetThrustSound(thrusting);

        // Blink during the last second to warn that the shield is running out.
        Shield.IsEnabled = IsShielded && (_shieldTime > 1f || (int)(_shieldTime * 10f) % 2 == 0);
    }

    // Anything that changes physics state belongs in the fixed update.
    public override void FixedUpdate(GameTime fixedTime)
    {
        var dt = (float)fixedTime.DeltaTime;

        _body.AngularVelocity = _actions.Turn.ReadValue(Input) * TurnSpeed;

        // Start from the current velocity so that bounces off rocks are kept.
        var velocity = _body.LinearVelocity;
        if (_actions.Thrust.IsDown(Input))
        {
            velocity += Forward * Acceleration * dt;
        }

        velocity *= 1f - Drag * dt;

        if (velocity.Length() > MaxSpeed)
        {
            velocity = Vector2.Normalize(velocity) * MaxSpeed;
        }

        _body.LinearVelocity = velocity;
    }

    /// <summary>Starts or stops the looping engine sound. Safe to call at any time.</summary>
    public void SetThrustSound(bool on)
    {
        if (on && _thrustTrack == 0)
        {
            _thrustTrack = Audio.PlaySound(_assets.ThrustLoop.Value, volume: 0.35f, loops: -1);
        }
        else if (!on && _thrustTrack != 0)
        {
            Audio.StopTrack(_thrustTrack);
            _thrustTrack = 0;
        }
    }

    // Looping sounds outlive their entity unless stopped explicitly.
    protected override void OnDestroyed() => SetThrustSound(false);

    private void Fire()
    {
        _fireCooldown = FireInterval;
        _shots.Fire(Entity.World!, _transform.Position + Forward * Radius, Forward, ShotSpeed, fromPlayer: true);
        Audio.PlaySound(_assets.PlayerFire.Value, volume: 0.4f);
    }

    private void OnBumped(Entity? other, bool isNewContact)
    {
        if (other == null || IsDestroyed)
        {
            return;
        }

        if (IsShielded && isNewContact)
        {
            Audio.PlaySound(_assets.ShieldBump.Value, volume: 0.6f);
        }

        _combat.ResolveRam(this, other);
    }
}
