namespace SpaceRocks.Components;

/// <summary>Destroys the entity after a while. See <c>LifetimeSystem</c>.</summary>
public class LifetimeComponent : Component
{
    public float SecondsLeft { get; set; }
}
