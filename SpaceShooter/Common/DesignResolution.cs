// The fixed 672x864 screen the game is laid out for. The window is letterboxed to
// fit it, so this is the one source of truth for window setup, UI layout, bounds
// checks and the dive paths.

namespace SpaceShooter.Common;

public static class DesignResolution
{
    public const int Width = 672;
    public const int Height = 864;
}
