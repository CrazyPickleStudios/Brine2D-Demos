// A thin adapter that draws a UICanvas during the UI render phase of a scene's
// world. It has no entity query. It exists so menus and the HUD are drawn in the
// right order, on top of the sprites. TitleScene and GameScene both use it.

namespace BrickBreaker.UI;

public class UICanvasRenderSystem : RenderSystemBase
{
    private readonly UICanvas _canvas;

    public UICanvasRenderSystem(UICanvas canvas) => _canvas = canvas;

    public override int RenderOrder => SystemRenderOrder.UI;

    public override void Render(IEntityWorld world, IRenderer renderer, GameTime gameTime)
        => _canvas.Render(renderer);
}
