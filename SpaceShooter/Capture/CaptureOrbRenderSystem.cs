// Draws the capture orbs as pulsing circles. The orb has no sprite, so it is drawn
// in code, which is the job of a render system: these run in the render phase
// instead of the update phase. It draws every entity that has a CaptureOrbComponent
// and a TransformComponent.

namespace SpaceShooter.Capture;

public class CaptureOrbRenderSystem : RenderSystemBase
{
    public override int RenderOrder => SystemRenderOrder.Sprites;
    private CachedEntityQuery<CaptureOrbComponent, TransformComponent>? _query;

    public override void OnStart(IEntityWorld world)
    {
        _query = world.CreateCachedQuery<CaptureOrbComponent, TransformComponent>().Build();
    }

    public override void Render(IEntityWorld world, IRenderer renderer, GameTime gameTime)
    {
        _query!.ForEach((entity, orb, transform) =>
        {
            orb.Age += (float)gameTime.DeltaTime;
            float pulse = MathF.Sin(orb.Age * 6f) * 6f; // gentle breathing effect on the radius

            renderer.DrawCircleFilled(transform.Position, 30f + pulse, new Color(200, 100, 255, 50));
            renderer.DrawCircleOutline(transform.Position, 30f + pulse, new Color(220, 150, 255, 200), 3f);
            renderer.DrawCircleOutline(transform.Position, 18f + pulse * 0.6f, new Color(255, 220, 255, 220), 2f);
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
