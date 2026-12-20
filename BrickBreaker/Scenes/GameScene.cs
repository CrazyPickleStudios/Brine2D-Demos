// The play session. It builds the play field (walls, paddle, ball and bricks),
// keeps the HUD up to date, and decides what happens when the ball is lost or the
// last brick breaks. The moment-to-moment logic lives in PaddleBehavior and
// BallBehavior, and the scene only coordinates them.

using BrickBreaker.Common;
using BrickBreaker.Controls;
using BrickBreaker.Gameplay;
using BrickBreaker.Services;
using BrickBreaker.UI;

namespace BrickBreaker.Scenes;

public class GameScene : Scene
{
    private const int BrickColumns = 20;
    private const float BrickWidth = 64f;
    private const float BrickHeight = 32f;
    private const float BrickTop = 100f;
    private const float PaddleY = 660f;
    private const float WallThickness = 20f;

    // One entry per row, top to bottom: higher rows are worth more.
    private static readonly (string Texture, int Points)[] BrickRows =
    [
        (Assets.Images.ElementRedRectangle, 50),
        (Assets.Images.ElementPurpleRectangle, 40),
        (Assets.Images.ElementBlueRectangle, 30),
        (Assets.Images.ElementGreenRectangle, 20),
        (Assets.Images.ElementYellowRectangle, 10),
    ];

    private readonly GameSession _session;
    private readonly GameActions _actions;
    private readonly GameSounds _sounds;
    private readonly IAssetLoader _assets;
    private readonly ISceneManager _sceneManager;
    private readonly UICanvas _hud;

    private UILabel _scoreLabel = null!;
    private UILabel _livesLabel = null!;
    private UILabel _levelLabel = null!;
    private UILabel _messageLabel = null!;
    private CachedEntityQuery<BrickComponent>? _brickQuery;
    private BallBehavior _ball = null!;

    public GameScene(
        GameSession session,
        GameActions actions,
        GameSounds sounds,
        IAssetLoader assets,
        ISceneManager sceneManager,
        UICanvas hud)
    {
        _session = session;
        _actions = actions;
        _sounds = sounds;
        _assets = assets;
        _sceneManager = sceneManager;
        _hud = hud;
    }

    // Load everything the scene needs before OnEnter runs, so the first bounce never stutters.
    protected override async Task OnLoadAsync(CancellationToken ct, IProgress<float>? progress = null)
    {
        await _assets.PreloadAsync(_sounds, cancellationToken: ct);
    }

    protected override void OnEnter()
    {
        BuildHud();
        CreateWalls();
        var paddle = CreatePaddle();
        _ball = CreateBall(paddle);
        SpawnBricks();

        _brickQuery = World.CreateCachedQuery<BrickComponent>().Build();
        _ball.Lost += OnBallLost;
    }

    protected override void OnUpdate(GameTime gameTime)
    {
        _hud.Update((float)gameTime.DeltaTime);
        _scoreLabel.Text = $"SCORE: {_session.Score}";
        _livesLabel.Text = $"LIVES: {_session.Lives}";
        _levelLabel.Text = $"LEVEL: {_session.Level}";

        if (Input.IsKeyPressed(Key.Escape))
        {
            _sceneManager.LoadScene<TitleScene>();
            return;
        }

        if (_session.IsGameOver)
        {
            _messageLabel.Text = "GAME OVER - PRESS ANY KEY";
            if (Input.IsAnyKeyPressed() || Input.IsAnyGamepadButtonPressedOnAny(out _))
            {
                _sceneManager.LoadScene<TitleScene>();
            }

            return;
        }

        if (!_ball.IsLaunched)
        {
            _messageLabel.Text = "PRESS SPACE TO LAUNCH";
            if (_actions.Launch.IsPressed(Input))
            {
                _ball.Launch();
            }
        }
        else
        {
            _messageLabel.Text = "";
        }

        if (AllBricksBroken())
        {
            _session.NextLevel();
            Audio.PlaySound(_sounds.LevelClear.Value);
            _ball.Reset();
            SpawnBricks();
        }
    }

    private void OnBallLost()
    {
        _session.LoseLife();
        Audio.PlaySound((_session.IsGameOver ? _sounds.GameOver : _sounds.LifeLost).Value);
    }

    private bool AllBricksBroken()
    {
        var anyLeft = false;
        _brickQuery!.ForEach((entity, brick) => anyLeft = true);
        return !anyLeft;
    }

    private void BuildHud()
    {
        _hud.ScreenSize = new Vector2(DesignResolution.Width, DesignResolution.Height);

        _scoreLabel = new UILabel("SCORE: 0")
        {
            Anchor = UIAnchor.TopLeft,
            AnchorOffset = new Vector2(16, 16),
            Color = Color.White
        };
        _levelLabel = new UILabel("LEVEL: 1")
        {
            Anchor = UIAnchor.TopCenter,
            AnchorOffset = new Vector2(0, 16),
            Color = Color.White
        };
        _livesLabel = new UILabel("LIVES: 3")
        {
            Anchor = UIAnchor.TopRight,
            AnchorOffset = new Vector2(-16, 16),
            Color = Color.White
        };
        _messageLabel = new UILabel("")
        {
            Anchor = UIAnchor.MiddleCenter,
            AnchorOffset = new Vector2(0, 120),
            Color = Color.White
        };

        _hud.Add(_scoreLabel);
        _hud.Add(_levelLabel);
        _hud.Add(_livesLabel);
        _hud.Add(_messageLabel);
        World.AddSystem(new UICanvasRenderSystem(_hud));
    }

    // Three static boxes just outside the screen: left, right and top. The bottom is
    // deliberately open, because the ball falling out of it is how you lose a life.
    private void CreateWalls()
    {
        const float width = DesignResolution.Width;
        const float height = DesignResolution.Height;

        CreateWall("Wall_Left", new Vector2(-WallThickness / 2f, height / 2f), WallThickness, height);
        CreateWall("Wall_Right", new Vector2(width + WallThickness / 2f, height / 2f), WallThickness, height);
        CreateWall("Wall_Top", new Vector2(width / 2f, -WallThickness / 2f), width + WallThickness * 2f, WallThickness);
    }

    private void CreateWall(string name, Vector2 position, float width, float height)
    {
        World.CreateEntity(name)
            .AddTag("Wall")
            .AddComponent<TransformComponent>(t => t.Position = position)
            .AddComponent<PhysicsBodyComponent>(b =>
            {
                b.BodyType = PhysicsBodyType.Static;
                b.Shape = new BoxShape(width, height);
            });
    }

    // Kinematic: it isn't pushed around by the ball, but the physics system still
    // follows it as PaddleBehavior moves its transform.
    private Entity CreatePaddle()
    {
        return World.CreateEntity("Paddle")
            .AddTag("Paddle")
            .AddComponent<TransformComponent>(t => t.Position = new Vector2(DesignResolution.Width / 2f, PaddleY))
            .AddComponent<SpriteComponent>(s => s.TexturePath = Assets.Images.PaddleBlu)
            .AddComponent<PhysicsBodyComponent>(b =>
            {
                b.BodyType = PhysicsBodyType.Kinematic;
                b.Shape = new BoxShape(PaddleBehavior.Width, PaddleBehavior.Height);
            })
            .AddBehavior<PaddleBehavior>();
    }

    // A perfectly bouncy, frictionless circle that never spins, so every collision
    // is a clean reflection. It starts resting on top of the paddle, and BallBehavior
    // keeps it there until it is launched.
    private BallBehavior CreateBall(Entity paddle)
    {
        var entity = World.CreateEntity("Ball")
            .AddTag("Ball")
            .AddComponent<TransformComponent>(t => t.Position = new Vector2(
                DesignResolution.Width / 2f, PaddleY - PaddleBehavior.Height / 2f - BallBehavior.Radius))
            .AddComponent<SpriteComponent>(s => s.TexturePath = Assets.Images.BallBlue)
            .AddComponent<PhysicsBodyComponent>(b =>
            {
                b.BodyType = PhysicsBodyType.Dynamic;
                b.Shape = new CircleShape(BallBehavior.Radius);
                b.Restitution = 1f;
                b.SurfaceFriction = 0f;
                b.FixedRotation = true;
            })
            .AddBehavior<BallBehavior>(ball => ball.Paddle = paddle);

        return entity.GetRequiredBehavior<BallBehavior>();
    }

    private void SpawnBricks()
    {
        var startX = (DesignResolution.Width - BrickColumns * BrickWidth) / 2f + BrickWidth / 2f;

        for (var row = 0; row < BrickRows.Length; row++)
        {
            var (texture, points) = BrickRows[row];

            for (var col = 0; col < BrickColumns; col++)
            {
                var position = new Vector2(startX + col * BrickWidth, BrickTop + row * BrickHeight);

                World.CreateEntity($"Brick_{row}_{col}")
                    .AddTag("Brick")
                    .AddComponent<TransformComponent>(t => t.Position = position)
                    .AddComponent<SpriteComponent>(s => s.TexturePath = texture)
                    .AddComponent<BrickComponent>(b => b.Points = points)
                    .AddComponent<PhysicsBodyComponent>(b =>
                    {
                        b.BodyType = PhysicsBodyType.Static;
                        b.Shape = new BoxShape(BrickWidth, BrickHeight);
                    });
            }
        }
    }

    protected override void OnExit()
    {
        _ball.Lost -= OnBallLost;
        _brickQuery?.Dispose();
    }

    protected override Task OnUnloadAsync(CancellationToken ct)
    {
        _assets.Unload(_sounds);
        return Task.CompletedTask;
    }
}
