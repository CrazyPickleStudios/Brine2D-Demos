// Sprite draw order, lowest first. Naming the layers beats scattering magic numbers.

namespace SpaceRocks.Common;

public static class RenderLayers
{
    public const byte Shots = 1;
    public const byte Rocks = 2;
    public const byte Saucer = 3;
    public const byte Flame = 4;
    public const byte Ship = 5;
    public const byte Shield = 6;
}
