// The fixed 1280x720 screen (Brine2D's default window size) the game is laid out for. The window is letterboxed to
// fit it, so this is the one source of truth for window setup, UI layout, walls
// and brick placement. 1280 is exactly twenty 64px bricks wide.

namespace BrickBreaker.Common;

public static class DesignResolution
{
    public const int Width = 1280;
    public const int Height = 720;
}
