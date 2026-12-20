// The rules for "something got hit": scoring, splitting rocks, effects and sound.
// Physics callbacks only report who touched whom; what that means is decided here,
// so no entity needs to know how any other one reacts.

using SpaceRocks.Behaviors;
using SpaceRocks.Components;

namespace SpaceRocks.Services;

public class CombatService
{
    private const int SaucerPoints = 500;

    private readonly GameSession _session;
    private readonly GameAssets _assets;
    private readonly EffectsService _effects;
    private readonly RockFactory _rocks;
    private readonly IAudioPlayer _audio;

    /// <summary>Raised when the player's ship blows up.</summary>
    public event Action? ShipDestroyed;

    public CombatService(
        GameSession session,
        GameAssets assets,
        EffectsService effects,
        RockFactory rocks,
        IAudioPlayer audio)
    {
        _session = session;
        _assets = assets;
        _effects = effects;
        _rocks = rocks;
        _audio = audio;
    }

    /// <summary>A shot overlapped <paramref name="target"/>.</summary>
    public void ResolveShot(Entity shot, Entity target)
    {
        var data = shot.GetRequiredComponent<ShotComponent>();
        if (data.IsSpent)
        {
            return;
        }

        if (target.GetComponent<RockComponent>() is { IsBroken: false })
        {
            BreakRock(target, awardPoints: data.FromPlayer);
        }
        else if (data.FromPlayer && target.GetBehavior<SaucerBehavior>() is { IsDestroyed: false } saucer)
        {
            _session.AddScore(SaucerPoints);
            DestroySaucer(saucer);
        }
        else if (!data.FromPlayer && target.GetBehavior<ShipBehavior>() is { IsDestroyed: false } ship)
        {
            if (ship.IsShielded)
            {
                _audio.PlaySound(_assets.ShieldBump.Value, volume: 0.6f);
            }
            else
            {
                DestroyShip(ship);
            }
        }
        else
        {
            return; // The target was already destroyed: let the shot fly on.
        }

        data.IsSpent = true;
        shot.Destroy();
    }

    /// <summary>The ship's hull touched a rock or a saucer.</summary>
    public void ResolveRam(ShipBehavior ship, Entity other)
    {
        // A shielded ship just bounces off, which Box2D has already handled.
        if (ship.IsDestroyed || ship.IsShielded)
        {
            return;
        }

        if (other.GetComponent<RockComponent>() is { IsBroken: false })
        {
            BreakRock(other, awardPoints: true);
            DestroyShip(ship);
        }
        else if (other.GetBehavior<SaucerBehavior>() is { IsDestroyed: false } saucer)
        {
            DestroySaucer(saucer);
            DestroyShip(ship);
        }
    }

    private void BreakRock(Entity rock, bool awardPoints)
    {
        var data = rock.GetRequiredComponent<RockComponent>();
        var position = rock.GetRequiredComponent<TransformComponent>().Position;
        var world = rock.World!;

        data.IsBroken = true;
        if (awardPoints)
        {
            _session.AddScore(RockFactory.PointsFor(data.Size));
        }

        // Large splits into two medium, medium into two small, small just vanishes.
        if (data.Size != RockSize.Small)
        {
            _rocks.Spawn(world, data.Size - 1, position);
            _rocks.Spawn(world, data.Size - 1, position);
        }

        var sound = data.Size switch
        {
            RockSize.Large => _assets.RockBreakLarge,
            RockSize.Medium => _assets.RockBreakMedium,
            _ => _assets.RockBreakSmall,
        };
        // A little pitch variation stops rapid hits from sounding robotic.
        _audio.PlaySound(sound.Value, volume: 0.6f, pitch: 0.9f + Random.Shared.NextSingle() * 0.2f);
        _effects.Explode(world, position, new Color(230, 180, 120), particles: 14 + (int)data.Size * 12, speed: 140f);

        rock.Destroy();
    }

    private void DestroySaucer(SaucerBehavior saucer)
    {
        var entity = saucer.Entity;
        var position = entity.GetRequiredComponent<TransformComponent>().Position;

        saucer.IsDestroyed = true;
        _audio.PlaySound(_assets.SaucerExplode.Value, volume: 0.8f);
        _effects.Explode(entity.World!, position, new Color(255, 90, 90), particles: 60, speed: 220f);
        entity.Destroy();
    }

    private void DestroyShip(ShipBehavior ship)
    {
        var entity = ship.Entity;
        var position = entity.GetRequiredComponent<TransformComponent>().Position;

        ship.IsDestroyed = true;
        _audio.PlaySound(_assets.ShipExplode.Value);
        _effects.Explode(entity.World!, position, new Color(120, 200, 255), particles: 90, speed: 260f);
        entity.Destroy();

        _session.LoseLife();
        ShipDestroyed?.Invoke();
    }
}
