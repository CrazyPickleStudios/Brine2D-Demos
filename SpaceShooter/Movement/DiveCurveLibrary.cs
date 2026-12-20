// A collection of dive shapes (swoop, S-curve, hook and side exit). Each one turns
// a start, an end and a depth into a list of Bezier PathSegments. It is a static
// helper because it is pure calculation with no entities involved.
// EnemyDiveBehavior picks a shape and hands it to a PathFollowComponent.

namespace SpaceShooter.Movement
{
    public static class DiveCurveLibrary
    {
        private static readonly Random Rng = new();

        public static List<PathSegment> GetRandomDive(Vector2 start, Vector2 end, float targetDepth) =>
            Rng.Next(4) switch
            {
                0 => Swoop(start, end, targetDepth),
                1 => SCurve(start, end, targetDepth),
                2 => Hook(start, end, targetDepth),
                _ => SideExit(start, end, targetDepth),
            };

        public static List<PathSegment> Swoop(Vector2 start, Vector2 end, float targetDepth)
        {
            float controlY = 2f * targetDepth - start.Y;
            float lateral = 80f * (Rng.Next(2) == 0 ? -1 : 1);
            return new List<PathSegment>
            {
                new() { Control = new Vector2(start.X + lateral, controlY), End = end }
            };
        }

        public static List<PathSegment> SCurve(Vector2 start, Vector2 end, float targetDepth)
        {
            var mid = new Vector2((start.X + end.X) / 2f + 120f, targetDepth * 0.6f);
            return new List<PathSegment>
            {
                new() { Control = new Vector2(start.X - 100f, 2f * mid.Y - start.Y), End = mid },
                new() { Control = new Vector2(end.X + 100f, 2f * targetDepth - mid.Y), End = end }
            };
        }

        public static List<PathSegment> Hook(Vector2 start, Vector2 end, float targetDepth)
        {
            var p1 = new Vector2(start.X - 150f, targetDepth * 0.5f);
            var p2 = new Vector2(start.X + 50f, targetDepth);
            return new List<PathSegment>
            {
                new() { Control = new Vector2(start.X - 200f, targetDepth * 0.3f), End = p1 },
                new() { Control = new Vector2(start.X - 50f, targetDepth * 0.9f), End = p2 },
                new() { Control = new Vector2(end.X + 100f, targetDepth * 1.05f), End = end }
            };
        }

        public static List<PathSegment> SideExit(Vector2 start, Vector2 end, float targetDepth)
        {
            bool exitRight = start.X > DesignResolution.Width / 2f;
            float exitX = exitRight ? DesignResolution.Width + 80f : -80f;

            var offscreenPoint = new Vector2(exitX, targetDepth * 0.5f);
            var reentryPoint = new Vector2(exitX, targetDepth * 1.1f);

            return new List<PathSegment>
            {
                new() { Control = new Vector2(start.X + (exitRight ? 60f : -60f), targetDepth * 0.2f), End = offscreenPoint },
                new() { Control = new Vector2(exitX, targetDepth), End = reentryPoint },
                new() { Control = new Vector2((reentryPoint.X + end.X) / 2f, targetDepth * 0.9f), End = end }
            };
        }
    }
}
