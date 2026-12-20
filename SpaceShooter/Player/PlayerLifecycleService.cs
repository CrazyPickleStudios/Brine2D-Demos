// Looks after the player's ship from spawn to death: dying, being captured,
// respawning and being rescued. It is a service and not a system because it
// follows one ship through a sequence of timers and state changes over many
// frames, instead of applying one rule to every entity with a component.
// GameScene starts it once and calls Update each frame.

namespace SpaceShooter.Player;

// A scoped service, not a System: it owns the state of one ship across several
// frames (dying, captured, respawning, rescued) rather than processing every
// entity that has a given component. GameScene creates it once per play session.
public class PlayerLifecycleService
{
    private readonly PhysicsLayerRegistry _layers;
    private readonly PlayerStateService _playerState;
    private readonly ExplosionService _explosions;

    private IEntityWorld _world = null!;
    private bool _isDying;
    private bool _isCapturing;
    private float _invincibilityTimer;
    private float _flickerTimer;
    private float _respawnTimer = -1f;
    private Entity? _playerEntity;
    private PhysicsBodyComponent? _playerBody;
    private SpriteComponent? _playerSprite;
    private Entity? _rescuedShipEntity;

    public PlayerLifecycleService(
        PhysicsLayerRegistry layers,
        PlayerStateService playerState,
        ExplosionService explosions)
    {
        _layers = layers;
        _playerState = playerState;
        _explosions = explosions;
    }

    public void Start(IEntityWorld world)
    {
        _world = world;
        SpawnPlayer();
    }

    public void Update(float deltaTime)
    {
        UpdateInvincibility(deltaTime);

        if (_playerState.IsGameOver)
        {
            return;
        }

        UpdateRespawn(deltaTime);
        UpdateCapture();
        UpdateRescue();
    }

    private void UpdateInvincibility(float deltaTime)
    {
        if (_invincibilityTimer > 0f)
        {
            _invincibilityTimer -= deltaTime;
            _flickerTimer += deltaTime;

            if (_playerSprite != null)
            {
                _playerSprite.Tint = (_flickerTimer % 0.2f < 0.1f) ? Color.White : new Color(255, 255, 255, 80);
            }

            if (_invincibilityTimer <= 0f && _playerBody != null)
            {
                _playerBody.CollisionMask = _layers.GetMask("Enemy", "EnemyBullet");
                if (_playerSprite != null)
                {
                    _playerSprite.Tint = Color.White;
                }
            }
        }
    }

    private void UpdateRespawn(float deltaTime)
    {
        if (_respawnTimer > 0f)
        {
            _respawnTimer -= deltaTime;
            if (_respawnTimer <= 0f)
            {
                SpawnPlayer();
            }
        }
    }

    private void UpdateCapture()
    {
        if (_isCapturing && _playerEntity != null && _playerEntity.GetComponent<PathFollowComponent>() == null)
        {
            _isCapturing = false;
            _playerEntity.Destroy();
            _playerState.LoseLife();
            if (!_playerState.IsGameOver)
            {
                _respawnTimer = 1.5f;
            }
        }
    }

    private void UpdateRescue()
    {
        if (_rescuedShipEntity != null && _rescuedShipEntity.GetComponent<PathFollowComponent>() == null)
        {
            var pos = _rescuedShipEntity.GetRequiredComponent<TransformComponent>().Position;
            _explosions.Spawn(_world, pos);
            _rescuedShipEntity.Destroy();
            _rescuedShipEntity = null;
            _playerState.AddLife();
        }
    }

    private void SpawnPlayer()
    {
        _isDying = false;
        _isCapturing = false;
        _invincibilityTimer = 2f;

        var player = _world.CreateEntity("Player")
            .AddComponent<TransformComponent>(t => t.Position = new Vector2(336, 780))
            .AddComponent<SpriteComponent>(s =>
            {
                s.TexturePath = Assets.PlayerShip1Blue;
                s.Scale = new Vector2(ShipSizing.Scale, ShipSizing.Scale);
            })
            .AddComponent<WeaponComponent>()
            .AddBehavior<PlayerShipBehavior>()
            .AddComponent<PhysicsBodyComponent>(b =>
            {
                b.BodyType = PhysicsBodyType.Kinematic;
                b.Shape = new BoxShape(99f * ShipSizing.Scale, 75f * ShipSizing.Scale);
                b.IsTrigger = true;
                b.Layer = _layers.GetLayer("Player");
                b.CollisionMask = 0;
            });

        _playerEntity = player;
        _playerBody = player.GetRequiredComponent<PhysicsBodyComponent>();
        _playerSprite = player.GetRequiredComponent<SpriteComponent>();

        player.GetRequiredComponent<PhysicsBodyComponent>().OnTriggerEnter += other =>
        {
            var captureOrb = other.Entity?.GetComponent<CaptureOrbComponent>();
            var bossHealth = other.Entity?.GetComponent<BossHealthComponent>();

            if (bossHealth?.CapturedShipIndicator != null && other.Entity != null)
            {
                FreeCapturedShip(other.Entity);
            }

            other.Entity?.Destroy();

            if (_isDying)
            {
                return;
            }

            if (captureOrb != null)
            {
                StartCapture(captureOrb);
                return;
            }

            _isDying = true;
            var pos = player.GetRequiredComponent<TransformComponent>().Position;
            _explosions.Spawn(_world, pos);
            player.Destroy();
            _playerState.LoseLife();
            if (!_playerState.IsGameOver)
            {
                _respawnTimer = 1.5f;
            }
        };
    }

    private void StartCapture(CaptureOrbComponent orbInfo)
    {
        if (_playerEntity == null)
        {
            return;
        }

        _isCapturing = true;
        _isDying = true;
        if (_playerBody != null)
        {
            _playerBody.CollisionMask = 0;
        }

        var pos = _playerEntity.GetRequiredComponent<TransformComponent>().Position;
        var bossPos = orbInfo.SourceBoss?.GetComponent<TransformComponent>()?.Position
                      ?? orbInfo.SourceBossPositionAtFire;

        _playerEntity.AddComponent<PathFollowComponent>(p =>
        {
            p.Start = pos;
            p.Segments = new List<PathSegment> { new() { Control = (pos + bossPos) / 2f, End = bossPos } };
            p.Duration = 0.6f;
            p.ApplyRotation = false;
        });

        if (orbInfo.SourceBoss != null)
        {
            SpawnCapturedIndicator(orbInfo.SourceBoss);
        }
    }

    private void SpawnCapturedIndicator(Entity boss)
    {
        var bossPos = boss.GetComponent<TransformComponent>()?.Position ?? Vector2.Zero;
        var indicator = _world.CreateEntity("CapturedShipIndicator")
            .AddComponent<TransformComponent>(t => t.Position = bossPos + new Vector2(0, 50f))
            .AddComponent<SpriteComponent>(s =>
            {
                s.TexturePath = Assets.PlayerShip1Blue;
                s.Scale = new Vector2(ShipSizing.Scale * 0.8f, ShipSizing.Scale * 0.8f);
                s.Tint = new Color(255, 255, 255, 180);
            })
            .AddComponent<CapturedShipIndicatorComponent>(c => c.OwnerBoss = boss);

        var bossHealth = boss.GetComponent<BossHealthComponent>();
        if (bossHealth != null)
        {
            bossHealth.CapturedShipIndicator = indicator;
        }
    }

    public void FreeCapturedShip(Entity boss)
    {
        var bossHealth = boss.GetComponent<BossHealthComponent>();
        var indicator = bossHealth?.CapturedShipIndicator;
        if (indicator == null || _playerEntity == null)
        {
            return;
        }

        var indicatorPos = indicator.GetComponent<TransformComponent>()?.Position ?? Vector2.Zero;
        var playerPos = _playerEntity.GetRequiredComponent<TransformComponent>().Position;

        indicator.AddComponent<PathFollowComponent>(p =>
        {
            p.Start = indicatorPos;
            p.Segments = new List<PathSegment> { new() { Control = (indicatorPos + playerPos) / 2f, End = playerPos } };
            p.Duration = 0.8f;
            p.ApplyRotation = false;
        });

        _rescuedShipEntity = indicator;
    }
}
