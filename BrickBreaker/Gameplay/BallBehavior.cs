// Controls the ball. Box2D does the bouncing (the ball has restitution 1 and no
// friction), so this behavior only handles what physics can't know about:
//   - sitting on the paddle until it is launched,
//   - holding a constant speed, since the physics engine alone would let it drift,
//   - angling the bounce off the paddle based on where it hit,
//   - breaking bricks and scoring,
//   - noticing that it fell off the bottom of the screen.

using BrickBreaker.Common;
using BrickBreaker.Services;

namespace BrickBreaker.Gameplay;

public class BallBehavior : Behavior
{
    public const float Radius = 11f;

    private const float MaxBounceAngle = MathF.PI / 3f;   // 60 degrees from vertical
    private const float MinVerticalShare = 0.25f;         // stops near-horizontal loops
    private const float PaddleInfluence = 0.5f;       // how much the paddle's motion steers the ball

    private readonly GameSession _session;
    private readonly GameSounds _sounds;
    private TransformComponent _transform = null!;
    private PhysicsBodyComponent _body = null!;

    /// <summary>The paddle the ball rides on before it is launched.</summary>
    public Entity Paddle { get; set; } = null!;

    public bool IsLaunched { get; private set; }

    /// <summary>Raised when the ball falls below the bottom of the screen.</summary>
    public event Action? Lost;

    public BallBehavior(GameSession session, GameSounds sounds)
    {
        _session = session;
        _sounds = sounds;
    }

    protected override void OnAdded()
    {
        _transform = Entity.GetRequiredComponent<TransformComponent>();
        _body = Entity.GetRequiredComponent<PhysicsBodyComponent>();
        _body.OnCollisionEnter += (other, _) => OnHit(other.Entity);
    }

    public void Launch()
    {
        if (IsLaunched)
        {
            return;
        }

        // A little random spread so every serve isn't identical.
        var angle = (Random.Shared.NextSingle() - 0.5f) * MathF.PI / 6f;
        _body.LinearVelocity = new Vector2(MathF.Sin(angle), -MathF.Cos(angle)) * _session.BallSpeed;
        IsLaunched = true;
        Audio.PlaySound(_sounds.Launch.Value, volume: 0.6f);
    }

    /// <summary>Puts the ball back on the paddle, ready to serve again.</summary>
    public void Reset()
    {
        IsLaunched = false;
        _body.LinearVelocity = Vector2.Zero;
        FollowPaddle();
    }

    public override void Update(GameTime gameTime)
    {
        if (!IsLaunched)
        {
            FollowPaddle();
        }
        else if (_transform.Position.Y > DesignResolution.Height + Radius)
        {
            Reset();
            Lost?.Invoke();
        }
    }

    // Physics runs in the fixed update, so the speed correction does too.
    public override void FixedUpdate(GameTime fixedTime)
    {
        if (!IsLaunched)
        {
            return;
        }

        var velocity = _body.LinearVelocity;
        if (velocity.LengthSquared() < 1f)
        {
            return;
        }

        var direction = Vector2.Normalize(velocity);

        // Keep the ball from bouncing between the side walls forever.
        if (MathF.Abs(direction.Y) < MinVerticalShare)
        {
            direction.Y = MinVerticalShare * (direction.Y < 0f ? -1f : 1f);
            direction = Vector2.Normalize(direction);
        }

        _body.LinearVelocity = direction * _session.BallSpeed;
    }

    private void FollowPaddle()
    {
        var paddle = Paddle.GetRequiredComponent<TransformComponent>().Position;
        _body.Teleport(new Vector2(paddle.X, paddle.Y - PaddleBehavior.Height / 2f - Radius));
    }

    private void OnHit(Entity? other)
    {
        if (other == null)
        {
            return;
        }

        var brick = other.GetComponent<BrickComponent>();
        if (brick != null)
        {
            _session.AddScore(brick.Points);
            // A little pitch variation keeps rapid-fire brick breaks from sounding robotic.
            Audio.PlaySound(_sounds.BrickBreak.Value, volume: 0.7f, pitch: 0.9f + Random.Shared.NextSingle() * 0.3f);
            other.Destroy();
            return;
        }

        if (other == Paddle)
        {
            // Two things steer the ball: where it lands on the paddle (the edge sends it
            // out at a steep angle, the middle sends it straight up) and which way the
            // paddle is moving when it hits, so sweeping the paddle "carries" the ball.
            var paddleTransform = Paddle.GetRequiredComponent<TransformComponent>();
            var offset = (_transform.Position.X - paddleTransform.Position.X) / (PaddleBehavior.Width / 2f);
            var paddleSpeed = Paddle.GetRequiredBehavior<PaddleBehavior>().Velocity / PaddleBehavior.MaxSpeed;

            var maxX = MathF.Sin(MaxBounceAngle);
            var x = Math.Clamp(Math.Clamp(offset, -1f, 1f) * maxX + paddleSpeed * PaddleInfluence, -maxX, maxX);
            var direction = new Vector2(x, -MathF.Sqrt(1f - x * x));

            _body.LinearVelocity = direction * _session.BallSpeed;
            Audio.PlaySound(_sounds.PaddleHit.Value, volume: 0.8f);
        }
        else if (other.HasTag("Wall"))
        {
            Audio.PlaySound(_sounds.WallHit.Value, volume: 0.5f);
        }
    }
}
