// The play session. The scene is the director: it decides when waves, saucers and
// respawns happen and keeps the HUD up to date. How the ship flies, what a hit
// means and how things move are left to behaviors, services and systems.

using SpaceRocks.Behaviors;
using SpaceRocks.Common;
using SpaceRocks.Components;
using SpaceRocks.Controls;
using SpaceRocks.Rendering;
using SpaceRocks.Services;
using SpaceRocks.Systems;
using SpaceRocks.UI;

namespace SpaceRocks.Scenes;

public class GameScene : Scene
{
    private const int FirstWaveRocks = 4;
    private const int MaxWaveRocks = 10;
    private const float WaveDelay = 2f;
    private const float RespawnDelay = 2f;
    private const float SafeSpawnDistance = 260f;
    private const float SaucerInterval = 18f;
    private const float GameOverInputDelay = 1.5f;
    private const int MaxLifeIcons = 8;

    private readonly ISceneManager _scenes;
    private readonly IAssetLoader _loader;
    private readonly GameAssets _assets;
    private readonly GameSprites _sprites;
    private readonly GameActions _actions;
    private readonly GameSession _session;
    private readonly HighScores _highScores;
    private readonly CombatService _combat;
    private readonly RockFactory _rocks;
    private readonly ShipFactory _ships;
    private readonly SaucerFactory _saucers;
    private readonly UICanvas _hud;

    private readonly List<UIImage> _lifeIcons = [];
    private UILabel _scoreLabel = null!;
    private UILabel _waveLabel = null!;
    private UILabel _bestLabel = null!;
    private UILabel _messageLabel = null!;

    private CachedEntityQuery<RockComponent>? _rockQuery;
    private ShipBehavior? _ship;
    private SaucerBehavior? _saucer;
    private float _waveTimer = 0.5f;
    private float _respawnTimer;
    private float _saucerTimer = SaucerInterval;
    private float _gameOverTime;
    private bool _leaving;

    public GameScene(
        ISceneManager scenes,
        IAssetLoader loader,
        GameAssets assets,
        GameSprites sprites,
        GameActions actions,
        GameSession session,
        HighScores highScores,
        CombatService combat,
        RockFactory rocks,
        ShipFactory ships,
        SaucerFactory saucers,
        UICanvas hud)
    {
        _scenes = scenes;
        _loader = loader;
        _assets = assets;
        _sprites = sprites;
        _actions = actions;
        _session = session;
        _highScores = highScores;
        _combat = combat;
        _rocks = rocks;
        _ships = ships;
        _saucers = saucers;
        _hud = hud;
    }

    // Load before OnEnter so that nothing is read from disk during play.
    protected override async Task OnLoadAsync(CancellationToken ct, IProgress<float>? progress = null)
    {
        await _loader.PreloadAsync(_assets, cancellationToken: ct);
        await _sprites.LoadAsync(ct);
    }

    protected override void OnEnter()
    {
        // Sprite, particle, physics and audio systems are added by the engine.
        World.AddSystem(new StarfieldRenderSystem(_assets));
        World.AddSystem<ScreenWrapSystem>();
        World.AddSystem<LifetimeSystem>();

        BuildHud();

        _rockQuery = World.CreateCachedQuery<RockComponent>().Build();
        _combat.ShipDestroyed += OnShipDestroyed;
        _session.ExtraLifeAwarded += OnExtraLife;

        SpawnShip();
    }

    protected override void OnUpdate(GameTime gameTime)
    {
        var dt = (float)gameTime.DeltaTime;

        _hud.Update(dt);
        UpdateHud();

        if (_leaving)
        {
            return;
        }

        if (_actions.Back.IsPressed(Input))
        {
            Leave<TitleScene>();
            return;
        }

        UpdateWaves(dt);
        UpdateSaucer(dt);

        if (_session.IsGameOver)
        {
            UpdateGameOver(dt);
        }
        else
        {
            UpdateRespawn(dt);
        }
    }

    protected override void OnExit()
    {
        _combat.ShipDestroyed -= OnShipDestroyed;
        _session.ExtraLifeAwarded -= OnExtraLife;
        _rockQuery?.Dispose();
        _highScores.Submit(_session.Score);
        StopLoopingSounds();
    }

    protected override Task OnUnloadAsync(CancellationToken ct)
    {
        _loader.Unload(_assets);
        return Task.CompletedTask;
    }

    private void UpdateWaves(float dt)
    {
        if (_rockQuery!.Count() > 0)
        {
            return;
        }

        _waveTimer -= dt;
        if (_waveTimer > 0f)
        {
            return;
        }

        _waveTimer = WaveDelay;
        _session.NextWave();
        Audio.PlaySound(_assets.WaveStart.Value, volume: 0.6f);

        var count = Math.Min(FirstWaveRocks + _session.Wave - 1, MaxWaveRocks);
        for (var i = 0; i < count; i++)
        {
            _rocks.Spawn(World, RockSize.Large, RandomEdgePosition());
        }
    }

    private void UpdateRespawn(float dt)
    {
        if (_ship != null)
        {
            return;
        }

        _respawnTimer -= dt;
        if (_respawnTimer <= 0f)
        {
            SpawnShip();
        }
    }

    private void UpdateSaucer(float dt)
    {
        if (_saucer is { IsDestroyed: false })
        {
            return;
        }

        _saucerTimer -= dt;
        if (_saucerTimer > 0f)
        {
            return;
        }

        _saucerTimer = SaucerInterval;
        _saucer = _saucers.Spawn(World, ShipPosition);
    }

    private void UpdateGameOver(float dt)
    {
        _gameOverTime += dt;

        // A short pause stops an impatient key press from skipping the screen.
        if (_gameOverTime > GameOverInputDelay && _actions.Confirm.IsPressed(Input))
        {
            Leave<GameScene>();
        }
    }

    private void Leave<TScene>() where TScene : Scene
    {
        _leaving = true;
        StopLoopingSounds();
        _scenes.LoadScene<TScene>(new FadeTransition(0.5f));
    }

    private void SpawnShip() => _ship = _ships.Spawn(World, DesignResolution.Center);

    private Vector2? ShipPosition()
        => _ship?.Entity.GetRequiredComponent<TransformComponent>().Position;

    private void OnShipDestroyed()
    {
        _ship = null;
        _respawnTimer = RespawnDelay;
        Input.RumbleGamepad(0.7f, 0.7f, TimeSpan.FromMilliseconds(300));

        if (_session.IsGameOver)
        {
            _highScores.Submit(_session.Score);
        }
    }

    private void OnExtraLife() => Audio.PlaySound(_assets.ExtraLife.Value);

    private void StopLoopingSounds()
    {
        _ship?.SetThrustSound(false);
        if (_saucer is { IsDestroyed: false })
        {
            _saucer.StopHum();
        }
    }

    // Waves start at the screen edges, away from the ship.
    private Vector2 RandomEdgePosition()
    {
        var ship = ShipPosition() ?? DesignResolution.Center;
        Vector2 position;

        do
        {
            position = Random.Shared.Next(2) == 0
                ? new Vector2(Random.Shared.Next(DesignResolution.Width), 0f)
                : new Vector2(0f, Random.Shared.Next(DesignResolution.Height));
        }
        while (Vector2.Distance(position, ship) < SafeSpawnDistance);

        return position;
    }

    private void BuildHud()
    {
        _hud.ScreenSize = DesignResolution.Size;

        _scoreLabel = AddLabel(UIAnchor.TopLeft, new Vector2(16f, 16f));
        _waveLabel = AddLabel(UIAnchor.TopCenter, new Vector2(0f, 16f));
        _bestLabel = AddLabel(UIAnchor.TopRight, new Vector2(-16f, 16f));
        _messageLabel = AddLabel(UIAnchor.MiddleCenter, new Vector2(0f, -80f));

        var icon = _sprites.LifeIcon;
        for (var i = 0; i < MaxLifeIcons; i++)
        {
            var image = new UIImage(icon.AtlasTexture, Vector2.Zero, new Vector2(icon.OriginalWidth, icon.OriginalHeight))
            {
                SourceRect = icon.SourceRect,
                Anchor = UIAnchor.TopLeft,
                AnchorOffset = new Vector2(16f + i * (icon.OriginalWidth + 6f), 46f)
            };
            _lifeIcons.Add(image);
            _hud.Add(image);
        }

        World.AddSystem(new UICanvasRenderSystem(_hud));
    }

    private UILabel AddLabel(UIAnchor anchor, Vector2 offset)
    {
        var label = new UILabel("") { Anchor = anchor, AnchorOffset = offset, Color = Color.White };
        _hud.Add(label);
        return label;
    }

    private void UpdateHud()
    {
        _scoreLabel.Text = $"SCORE: {_session.Score}";
        _waveLabel.Text = $"WAVE: {_session.Wave}";
        _bestLabel.Text = $"BEST: {Math.Max(_highScores.Best, _session.Score)}";
        _messageLabel.Text = _session.IsGameOver
            ? "GAME OVER  -  ENTER TO PLAY AGAIN, ESC FOR TITLE"
            : "";

        for (var i = 0; i < _lifeIcons.Count; i++)
        {
            _lifeIcons[i].Visible = i < _session.Lives;
        }
    }
}
