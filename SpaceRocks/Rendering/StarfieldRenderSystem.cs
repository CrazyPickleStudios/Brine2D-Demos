// Tiles the background behind everything else. It draws straight to the renderer,
// because a render system doesn't need entities. RenderOrder places it first.

using SpaceRocks.Common;
using SpaceRocks.Services;

namespace SpaceRocks.Rendering;

public class StarfieldRenderSystem : RenderSystemBase
{
    private readonly GameAssets _assets;

    public StarfieldRenderSystem(GameAssets assets) => _assets = assets;

    public override int RenderOrder => SystemRenderOrder.Background;

    public override void Render(IEntityWorld world, IRenderer renderer, GameTime gameTime)
    {
        var tile = _assets.Background.Value;

        for (var y = 0; y < DesignResolution.Height; y += tile.Height)
        {
            for (var x = 0; x < DesignResolution.Width; x += tile.Width)
            {
                renderer.DrawTexture(tile, x, y);
            }
        }
    }
}
