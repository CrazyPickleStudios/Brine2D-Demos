// The enemy saucer: it crosses the screen, changing course now and then, and takes
// inaccurate pot-shots at the player.

using SpaceRocks.Common;
using SpaceRocks.Services;

namespace SpaceRocks.Behaviors;

public class SaucerBehavior : Behavior
{
    public const float Radius = 28f;

    private const float Speed = 130f;
    private const float CourseChangeInterval = 1.2f;
    private const float FireInterval = 1.5f;
    private const float ShotSpeed = 380f;
    private const float AimError = 0.3f;           // radians either side

    private readonly GameAssets _assets;
    private readonly ShotFactory _shots;

    private TransformComponent _transform = null!;
    private PhysicsBodyComponent _body = null!;
    private float _courseTimer;
    private float _fireTimer = FireInterval;
    private float _verticalSpeed;
    private nint _humTrack;

    /// <summary>+1 flies right, -1 flies left.</summary>
    public float Direction { get; set; } = 1f;

    /// <summary>Where to aim, or null when there is nothing to shoot at.</summary>
    public Func<Vector2?> Target { get; set; } = () => null;

    public bool IsDestroyed { get; set; }

    public SaucerBehavior(GameAssets assets, ShotFactory shots)
    {
        _assets = assets;
        _shots = shots;
    }

    protected override void OnAdded()
    {
        _transform = Entity.GetRequiredComponent<TransformComponent>();
        _body = Entity.GetRequiredComponent<PhysicsBodyComponent>();
        _humTrack = Audio.PlaySound(_assets.SaucerHumLoop.Value, volume: 0.3f, loops: -1);
    }

    public override void Update(GameTime gameTime)
    {
        _fireTimer -= (float)gameTime.DeltaTime;
        if (_fireTimer <= 0f && Target() is { } target)
        {
            FireAt(target);
        }

        // Gone off the far side: remove it quietly.
        var x = _transform.Position.X;
        if ((Direction > 0f && x > DesignResolution.Width + Radius) || (Direction < 0f && x < -Radius))
        {
            IsDestroyed = true;
            Entity.Destroy();
        }
    }

    public override void FixedUpdate(GameTime fixedTime)
    {
        _courseTimer -= (float)fixedTime.DeltaTime;
        if (_courseTimer <= 0f)
        {
            _courseTimer = CourseChangeInterval;
            _verticalSpeed = (Random.Shared.Next(3) - 1) * Speed * 0.6f;
        }

        // Turn back before drifting off the top or bottom.
        var y = _transform.Position.Y;
        if ((y < Radius * 2f && _verticalSpeed < 0f) ||
            (y > DesignResolution.Height - Radius * 2f && _verticalSpeed > 0f))
        {
            _verticalSpeed = -_verticalSpeed;
        }

        _body.LinearVelocity = new Vector2(Direction * Speed, _verticalSpeed);
        _body.AngularVelocity = 2f;
    }

    public void StopHum()
    {
        if (_humTrack == 0)
        {
            return;
        }

        Audio.StopTrack(_humTrack);
        _humTrack = 0;
    }

    protected override void OnDestroyed() => StopHum();

    private void FireAt(Vector2 target)
    {
        _fireTimer = FireInterval;

        var toTarget = target - _transform.Position;
        var angle = MathF.Atan2(toTarget.Y, toTarget.X) + (Random.Shared.NextSingle() * 2f - 1f) * AimError;
        var direction = new Vector2(MathF.Cos(angle), MathF.Sin(angle));

        _shots.Fire(Entity.World!, _transform.Position + direction * Radius, direction, ShotSpeed, fromPlayer: false);
        Audio.PlaySound(_assets.SaucerFire.Value, volume: 0.4f);
    }
}
