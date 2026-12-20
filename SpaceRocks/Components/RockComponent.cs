// Components are plain data. Rules that act on them live in services and systems.

namespace SpaceRocks.Components;

public enum RockSize
{
    Small,
    Medium,
    Large
}

public class RockComponent : Component
{
    public RockSize Size { get; set; }

    /// <summary>Set on the first hit, so two shots landing together can't split a rock twice.</summary>
    public bool IsBroken { get; set; }
}
