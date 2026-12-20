// Works out the point at time t along a quadratic Bezier curve. It is a static
// helper because it is just a formula, kept apart so PathFollowSystem stays
// readable and the maths is easy to find.

namespace SpaceShooter.Movement
{
    public static class QuadraticBezierCurve
    {
        public static Vector2 Evaluate(Vector2 p0, Vector2 p1, Vector2 p2, float t)
        {
            float u = 1f - t;
            return u * u * p0 + 2f * u * t * p1 + t * t * p2;
        }
    }
}
