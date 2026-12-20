// The sprite scale shared by the player and every enemy. Their physics boxes are
// derived from it, so changing it here rescales all ships consistently.

namespace SpaceShooter.Common
{
    public static class ShipSizing
    {
        public const float Scale = 0.5f;
    }
}
