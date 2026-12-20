// One piece of a path: a Bezier control point and an end point. It is a small
// struct because it is only a value with no identity. A PathFollowComponent holds
// a list of them.

namespace SpaceShooter.Movement
{
    public struct PathSegment
    {
        public Vector2 Control;
        public Vector2 End;
    }
}
