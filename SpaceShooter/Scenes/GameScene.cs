// The play session. It registers the systems, builds the HUD, spawns the formation
// each wave, and watches for game over, wave clear and the high score. This is
// where the components, systems, behaviours and services get wired together. The
// logic itself lives in those pieces, and the scene only coordinates them.

namespace SpaceShooter.Scenes;

public class GameScene : Scene
{
    private readonly PhysicsLayerRegistry _layers;
    private readonly BulletSpawnerService _bulletSpawner;
    private readonly ScoreService _score;
    private readonly PlayerStateService _playerState;
    private readonly PlayerLifecycleService _playerLifecycle;
    private readonly WaveDirectorService _waveDirector;
    private readonly ISceneManager _sceneManager;
    private readonly IHighScoreStore _highScoreStore;
    private readonly UICanvas _hud;

    private UILabel _scoreLabel = null!;
    private UILabel _livesLabel = null!;
    private UILabel _gameOverLabel = null!;
    private CachedEntityQuery<EnemyStateComponent>? _enemyQuery;
    private float _waveClearTimer = -1f;
    private bool _highScoreSaved;

    public GameScene(
        PhysicsLayerRegistry layers,
        BulletSpawnerService bulletSpawner,
        ScoreService score,
        PlayerStateService playerState,
        PlayerLifecycleService playerLifecycle,
        WaveDirectorService waveDirector,
        ISceneManager sceneManager,
        IHighScoreStore highScoreStore,
        UICanvas hud)
    {
        _layers = layers;
        _bulletSpawner = bulletSpawner;
        _score = score;
        _playerState = playerState;
        _playerLifecycle = playerLifecycle;
        _waveDirector = waveDirector;
        _sceneManager = sceneManager;
        _highScoreStore = highScoreStore;
        _hud = hud;
    }

    protected override void OnEnter()
    {
        _hud.ScreenSize = new Vector2(DesignResolution.Width, DesignResolution.Height);

        _scoreLabel = new UILabel("SCORE: 0")
        {
            Anchor = UIAnchor.TopLeft,
            AnchorOffset = new Vector2(16, 16),
            Color = Color.White
        };

        _livesLabel = new UILabel("LIVES: 3")
        {
            Anchor = UIAnchor.TopRight,
            AnchorOffset = new Vector2(-16, 16),
            Color = Color.White
        };

        _gameOverLabel = new UILabel("")
        {
            Anchor = UIAnchor.MiddleCenter,
            Color = Color.White
        };

        _hud.Add(_scoreLabel);
        _hud.Add(_livesLabel);
        _hud.Add(_gameOverLabel);
        World.AddSystem(new UICanvasRenderSystem(_hud));

        World.AddSystem<MovementSystem>();
        World.AddSystem<WeaponSystem>();
        World.AddSystem<BulletCleanupSystem>();
        World.AddSystem<ExplosionBurstSystem>();
        World.AddSystem<PathFollowSystem>();
        World.AddSystem<FormationBreathingSystem>();
        World.AddSystem<FormationReadyCheckSystem>();
        World.AddSystem<CaptureOrbRenderSystem>();
        World.AddSystem<CapturedShipIndicatorSystem>();

        _enemyQuery = World.CreateCachedQuery<EnemyStateComponent>().Build();
        _bulletSpawner.BossKilledWithCapture += _playerLifecycle.FreeCapturedShip;

        _playerLifecycle.Start(World);
        SpawnFormationGrid();
    }

    protected override void OnUpdate(GameTime gameTime)
    {
        _hud.Update((float)gameTime.DeltaTime);
        _scoreLabel.Text = $"SCORE: {_score.CurrentScore}";
        _livesLabel.Text = $"LIVES: {_playerState.Lives}";

        _playerLifecycle.Update((float)gameTime.DeltaTime);

        if (_playerState.IsGameOver)
        {
            if (!_highScoreSaved)
            {
                if (_score.CurrentScore > _highScoreStore.Load())
                {
                    _highScoreStore.Save(_score.CurrentScore);
                }

                _highScoreSaved = true;
            }

            _gameOverLabel.Text = "GAME OVER - PRESS ANY KEY";
            if (Input.IsAnyKeyPressed() || Input.IsAnyGamepadButtonPressedOnAny(out _))
            {
                _sceneManager.LoadScene<TitleScene>();
            }

            return;
        }

        bool anyEnemiesLeft = false;
        _enemyQuery!.ForEach((entity, state) => anyEnemiesLeft = true);

        if (!anyEnemiesLeft && _waveClearTimer < 0f)
        {
            _waveClearTimer = 2f;
        }

        if (_waveClearTimer > 0f)
        {
            _waveClearTimer -= (float)gameTime.DeltaTime;
            if (_waveClearTimer <= 0f)
            {
                _waveDirector.AdvanceWave();
                SpawnFormationGrid();
                _waveClearTimer = -1f;
            }
        }
    }

    protected override void OnExit()
    {
        _bulletSpawner.BossKilledWithCapture -= _playerLifecycle.FreeCapturedShip;
    }

    private void SpawnFormationGrid()
    {
        const int columns = 8;
        const float spacingX = 72f;
        const float spacingY = 66f;
        const float startY = 60f;
        float startX = (DesignResolution.Width - (columns - 1) * spacingX) / 2f;

        float bossStartX = (DesignResolution.Width - 3 * (spacingX * 2)) / 2f;
        for (int col = 0; col < 4; col++)
        {
            var slot = new Vector2(bossStartX + col * spacingX * 2, startY);

            SpawnEnemy($"Boss_{col}", Assets.EnemyGreen2, slot,
                    delay: col * 0.1f, points: 150, divingPoints: 400)
                .AddComponent<BossHealthComponent>();
        }

        const float butterflyGroupDelay = 0.5f;
        for (int row = 0; row < 2; row++)
        {
            for (int col = 0; col < columns; col++)
            {
                var slot = new Vector2(startX + col * spacingX, startY + spacingY + row * spacingY);

                SpawnEnemy($"Butterfly_{row}_{col}", Assets.EnemyBlue2, slot,
                    delay: butterflyGroupDelay + row * 0.3f + col * 0.1f, points: 80, divingPoints: 160);
            }
        }

        const float beeGroupDelay = 1.1f;
        for (int row = 0; row < 2; row++)
        {
            for (int col = 0; col < columns; col++)
            {
                var slot = new Vector2(startX + col * spacingX, startY + 3 * spacingY + row * spacingY);

                SpawnEnemy($"Bee_{row}_{col}", Assets.EnemyRed2, slot,
                    delay: beeGroupDelay + row * 0.3f + col * 0.1f, points: 50, divingPoints: 100);
            }
        }
    }

    // Every enemy starts off screen and flies a curve into its formation slot.
    private Entity SpawnEnemy(string name, string texturePath, Vector2 slot, float delay, int points, int divingPoints)
    {
        var offScreen = new Vector2(-60, -60);

        return World.CreateEntity(name)
            .AddTag("Enemy")
            .AddComponent<TransformComponent>(t => t.Position = offScreen)
            .AddComponent<PathFollowComponent>(p =>
            {
                p.Start = offScreen;
                p.Segments = new List<PathSegment> { new() { Control = new Vector2(slot.X, -200), End = slot } };
                p.Duration = 1.2f;
                p.Delay = delay;
            })
            .AddComponent<SpriteComponent>(s =>
            {
                s.TexturePath = texturePath;
                s.Scale = new Vector2(ShipSizing.Scale, ShipSizing.Scale);
            })
            .AddComponent<ScoreValueComponent>(sv =>
            {
                sv.Points = points;
                sv.DivingPoints = divingPoints;
            })
            .AddComponent<EnemyStateComponent>()
            .AddComponent<FormationSlotComponent>(f => f.SlotPosition = slot)
            .AddBehavior<EnemyDiveBehavior>()
            .AddComponent<PhysicsBodyComponent>(b =>
            {
                b.BodyType = PhysicsBodyType.Kinematic;
                b.Shape = new BoxShape(104f * ShipSizing.Scale, 84f * ShipSizing.Scale);
                b.Layer = _layers.GetLayer("Enemy");
                b.CollisionMask = _layers.GetMask("PlayerBullet", "Player");
            });
    }
}
