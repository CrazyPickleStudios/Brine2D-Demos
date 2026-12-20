// The shooting state of an entity: a fire request flag, a cooldown and how long
// the cooldown lasts. Input code sets FireRequested and WeaponSystem decides when
// a bullet really spawns. Keeping this as a component means any entity could be
// given a gun, not just the player.

namespace SpaceShooter.Weapons;
public class WeaponComponent : Component
{
    public bool FireRequested { get; set; }
    public float Cooldown { get; set; }
    public float CooldownDuration { get; set; } = 0.25f;
}
