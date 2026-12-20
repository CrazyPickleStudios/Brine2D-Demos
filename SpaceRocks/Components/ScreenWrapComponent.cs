namespace SpaceRocks.Components;

/// <summary>Leaving one side of the screen brings the entity back on the other.</summary>
public class ScreenWrapComponent : Component
{
    /// <summary>How far past the edge to go before wrapping, so sprites don't pop.</summary>
    public float Radius { get; set; }
}
