// Moves anything that has a PathFollowComponent along its Bezier path, turns the
// sprite to face the direction of travel, and removes the component when the path
// ends. The component says what the journey is, and this system does the moving,
// so any entity can follow a path just by being given one.

namespace SpaceShooter.Movement
{
    public class PathFollowSystem : UpdateSystemBase
    {
        private CachedEntityQuery<PathFollowComponent, TransformComponent>? _query;

        public override void OnStart(IEntityWorld world)
        {
            _query = world.CreateCachedQuery<PathFollowComponent, TransformComponent>().Build();
        }

        public override void Update(IEntityWorld world, GameTime gameTime)
        {
            var dt = (float)gameTime.DeltaTime;
            _query!.ForEach((entity, path, transform) =>
            {
                if (path.Delay > 0f) { path.Delay -= dt; return; }

                var previousPosition = transform.Position;

                path.Elapsed += dt;
                float t = Math.Clamp(path.Elapsed / path.Duration, 0f, 1f);

                int segmentCount = path.Segments.Count;
                float segmentT = t * segmentCount;
                int segmentIndex = Math.Min((int)segmentT, segmentCount - 1);
                float localT = segmentT - segmentIndex;

                Vector2 segStart = segmentIndex == 0 ? path.Start : path.Segments[segmentIndex - 1].End;
                var seg = path.Segments[segmentIndex];
                transform.Position = QuadraticBezierCurve.Evaluate(segStart, seg.Control, seg.End, localT);

                var delta = transform.Position - previousPosition;
                if (path.ApplyRotation && delta.LengthSquared() > 0.01f)
                {
                    // atan2 measures from +X; Kenney's ship art points "up" (-Y) by default,
                    // so +90° (PI/2) aligns the sprite's nose with the actual travel direction.
                    transform.Rotation = MathF.Atan2(delta.Y, delta.X) + MathF.PI / 2f;
                }

                if (t >= 1f)
                {
                    entity.RemoveComponent<PathFollowComponent>();
                }
            });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _query?.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
