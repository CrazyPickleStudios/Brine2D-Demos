namespace SpaceRocks.Components;

public class ShotComponent : Component
{
    public bool FromPlayer { get; set; }

    /// <summary>A shot can only ever hit one thing.</summary>
    public bool IsSpent { get; set; }
}
