// The fixed screen size the game is laid out for. Window setup, UI layout, spawning
// and screen wrapping all read it from here.

namespace SpaceRocks.Common;

public static class DesignResolution
{
    public const int Width = 1280;
    public const int Height = 720;

    public static Vector2 Size => new(Width, Height);
    public static Vector2 Center => Size / 2f;
}
