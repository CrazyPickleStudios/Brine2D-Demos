// Draws the checkerboard the snake moves on. It has no entity query: the board is a
// backdrop, not a thing in the world, so it draws directly in the Background phase
// and the sprites render on top of it.

using Snake.Common;

namespace Snake.Gameplay;

public class BoardRenderSystem : RenderSystemBase
{
    private static readonly Color LightCell = new(52, 74, 58);
    private static readonly Color DarkCell = new(44, 64, 50);

    public override int RenderOrder => SystemRenderOrder.Background;

    public override void Render(IEntityWorld world, IRenderer renderer, GameTime gameTime)
    {
        for (var y = 0; y < BoardLayout.Rows; y++)
        {
            for (var x = 0; x < BoardLayout.Columns; x++)
            {
                renderer.DrawRectangleFilled(
                    x * BoardLayout.CellSize,
                    BoardLayout.Top + y * BoardLayout.CellSize,
                    BoardLayout.CellSize,
                    BoardLayout.CellSize,
                    (x + y) % 2 == 0 ? LightCell : DarkCell);
            }
        }
    }
}
