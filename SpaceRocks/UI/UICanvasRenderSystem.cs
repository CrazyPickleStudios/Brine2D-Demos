// Draws a UICanvas during the UI phase of the world's render, on top of sprites
// and particles.

namespace SpaceRocks.UI;

public class UICanvasRenderSystem : RenderSystemBase
{
    private readonly UICanvas _canvas;

    public UICanvasRenderSystem(UICanvas canvas) => _canvas = canvas;

    public override int RenderOrder => SystemRenderOrder.UI;

    public override void Render(IEntityWorld world, IRenderer renderer, GameTime gameTime)
        => _canvas.Render(renderer);
}
