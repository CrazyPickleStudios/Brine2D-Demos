// The fixed 1280x720 screen (Brine2D's default window size) the game is laid out for,
// and where the grid sits on it. The window is letterboxed to fit, so this is the one
// source of truth for window setup, UI layout and converting grid cells to pixels.
// The 32x16 grid of 40px cells fills the bottom 1280x640 and leaves an 80px strip at
// the top for the HUD.

namespace Snake.Common;

public static class BoardLayout
{
    /// <summary>Width of the design resolution, in pixels.</summary>
    public const int Width = 1280;

    /// <summary>Height of the design resolution, in pixels.</summary>
    public const int Height = 720;

    /// <summary>Width and height of one grid cell, in pixels.</summary>
    public const int CellSize = 40;

    /// <summary>Number of cells across the grid.</summary>
    public const int Columns = 32;

    /// <summary>Number of cells down the grid.</summary>
    public const int Rows = 16;

    /// <summary>Top edge of the grid in pixels. Everything above it is HUD.</summary>
    public const int Top = Height - (Rows * CellSize);

    /// <summary>The pixel position of the center of a grid cell.</summary>
    public static Vector2 CellCenter(int x, int y)
        => new((x + 0.5f) * CellSize, Top + ((y + 0.5f) * CellSize));
}
