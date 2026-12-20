// The scale shared by both kinds of bullet. The sprite and the physics box have to
// match, and both spawners use this, so the value lives in one place.

namespace SpaceShooter.Weapons
{
    public static class BulletSizing
    {
        public const float Scale = 0.4f;
    }
}
