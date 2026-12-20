// Every physics layer in one place. A body says what it *is* (Layer) and what it
// *interacts with* (CollisionMask). Both sides must agree before Box2D reports
// anything, which is how rocks drift through each other but not through the ship.

namespace SpaceRocks.Common;

public static class CollisionLayers
{
    public const string Ship = "Ship";
    public const string PlayerShot = "PlayerShot";
    public const string Rock = "Rock";
    public const string Saucer = "Saucer";
    public const string SaucerShot = "SaucerShot";

    public static void Register(PhysicsLayerRegistry layers)
    {
        layers.Register(Ship, 1);
        layers.Register(PlayerShot, 2);
        layers.Register(Rock, 3);
        layers.Register(Saucer, 4);
        layers.Register(SaucerShot, 5);
    }
}
