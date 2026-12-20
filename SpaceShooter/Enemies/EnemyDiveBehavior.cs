// Decides what one enemy does: when to start a dive, when to fire, and when it is
// back in formation. It is a behaviour because each enemy makes these decisions
// for itself and keeps its own timers, which is per-entity logic. It leans on the
// shared services (FormationManagerService for the dive cap, WaveDirectorService
// for difficulty, and the bullet and orb spawners), and leaves the actual movement
// to PathFollowSystem by adding a PathFollowComponent.

namespace SpaceShooter.Enemies;

public class EnemyDiveBehavior : Behavior
{
    private static readonly Random Rng = new();
    private readonly FormationManagerService _formationManager;
    private readonly WaveDirectorService _waveDirector;
    private readonly EnemyBulletSpawnerService _enemyBulletSpawner;
    private readonly CaptureOrbSpawnerService _captureOrbSpawner;
    private EnemyStateComponent _state = null!;
    private FormationSlotComponent _slot = null!;
    private float _diveCheckCooldown;

    private float _diveElapsed;
    private bool _hasFiredThisDive;
    private const float FireDelayIntoDive = 0.8f;

    public EnemyDiveBehavior(
        FormationManagerService formationManager,
        WaveDirectorService waveDirector,
        EnemyBulletSpawnerService enemyBulletSpawner,
        CaptureOrbSpawnerService captureOrbSpawner)
    {
        _formationManager = formationManager;
        _waveDirector = waveDirector;
        _enemyBulletSpawner = enemyBulletSpawner;
        _captureOrbSpawner = captureOrbSpawner;
    }

    protected override void OnAdded()
    {
        _state = Entity.GetRequiredComponent<EnemyStateComponent>();
        _slot = Entity.GetRequiredComponent<FormationSlotComponent>();
    }

    public override void Update(GameTime gameTime)
    {
        if (_state.State == EnemyState.Entering)
        {
            if (Entity.GetComponent<PathFollowComponent>() == null)
            {
                _state.State = EnemyState.Formation;
                Entity.GetRequiredComponent<TransformComponent>().Rotation = 0f;
            }
            return;
        }

        if (_state.State == EnemyState.Diving)
        {
            _diveElapsed += (float)gameTime.DeltaTime;
            if (!_hasFiredThisDive && _diveElapsed >= FireDelayIntoDive)
            {
                _hasFiredThisDive = true;
                var bossHealth = Entity.GetComponent<BossHealthComponent>();
                if (bossHealth != null && Rng.NextDouble() < 0.5)
                {
                    _captureOrbSpawner.Spawn(Entity.World!, Entity.GetRequiredComponent<TransformComponent>().Position, Entity);
                }
                else
                {
                    _enemyBulletSpawner.Spawn(Entity.World!, Entity.GetRequiredComponent<TransformComponent>().Position);
                }
            }

            if (Entity.GetComponent<PathFollowComponent>() == null)
            {
                _formationManager.NotifyDiveComplete();
                _state.State = EnemyState.Formation;
                Entity.GetRequiredComponent<TransformComponent>().Rotation = 0f;
            }
            return;
        }

        if (!_waveDirector.FormationReady)
        {
            return;
        }

        _diveCheckCooldown -= (float)gameTime.DeltaTime;
        if (_diveCheckCooldown > 0f)
        {
            return;
        }

        _diveCheckCooldown = 0.5f;

        int remaining = Entity.World!.Query().WithTag("Enemy").Execute().Count();
        float populationFactor = remaining > 0 ? 36f / remaining : 1f;
        double diveChance = Math.Min(0.02 * _waveDirector.WaveNumber * populationFactor, 0.5);

        if (Rng.NextDouble() < diveChance && TryStartDive(0f))
        {
            if (Rng.NextDouble() < 0.35)
            {
                var neighbors = Entity.World!.Query()
                    .WithTag("Enemy")
                    .WithinRadius(_slot.SlotPosition, 100f)
                    .With<EnemyStateComponent>(s => s.State == EnemyState.Formation)
                    .Execute()
                    .Where(e => e != Entity)
                    .Take(2)
                    .ToList();

                float stagger = 0.15f;
                foreach (var neighbor in neighbors)
                {
                    neighbor.GetBehavior<EnemyDiveBehavior>()?.TryStartDive(stagger);
                    stagger += 0.15f;
                }
            }
        }
    }

    public bool TryStartDive(float delay)
    {
        if (_state.State != EnemyState.Formation)
        {
            return false;
        }

        if (!_formationManager.TryRequestDive())
        {
            return false;
        }

        _state.State = EnemyState.Diving;
        _diveElapsed = 0f;
        _hasFiredThisDive = false;

        var pos = Entity.GetRequiredComponent<TransformComponent>().Position;
        const float diveTargetDepth = 800f;
        const float duration = 3.5f;

        var breathing = Entity.World!.GetSystem<FormationBreathingSystem>();
        float predictedOffsetX = breathing?.GetPredictedOffsetX(delay + duration) ?? 0f;
        var landingSpot = new Vector2(_slot.SlotPosition.X + predictedOffsetX, _slot.SlotPosition.Y);

        Entity.AddComponent<PathFollowComponent>(p =>
        {
            p.Start = pos;
            p.Segments = DiveCurveLibrary.GetRandomDive(pos, landingSpot, diveTargetDepth);
            p.Duration = duration;
            p.Delay = delay;
        });

        return true;
    }

    protected override void OnDestroyed()
    {
        if (_state.State == EnemyState.Diving)
        {
            _formationManager.NotifyDiveComplete();
        }
    }
}
