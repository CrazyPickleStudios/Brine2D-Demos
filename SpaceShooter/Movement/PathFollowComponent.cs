// Describes a journey along a curve: where it starts, the Bezier segments to
// follow, how long it takes and how long to wait first. It does no moving itself.
// PathFollowSystem moves anything that has one and removes it when the journey is
// over, so other code can treat "has a PathFollowComponent" as "is still
// travelling". It drives the enemy fly-in, dives, capture and rescue.

namespace SpaceShooter.Movement
{
    public class PathFollowComponent : Component
    {
        public Vector2 Start;
        public List<PathSegment> Segments = new();
        public float Duration = 1.5f;
        public float Delay;
        public float Elapsed;
        public bool ApplyRotation = true; // enemies want this; capture doesn't
    }
}
