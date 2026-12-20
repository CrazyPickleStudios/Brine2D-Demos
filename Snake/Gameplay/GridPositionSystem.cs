// Keeps every entity's TransformComponent in step with its GridPositionComponent.
// It is a system because the rule applies to every gridded entity (head, body and
// food), so none of them needs movement code. Game logic only ever sets cells.

using Snake.Common;

namespace Snake.Gameplay;

public class GridPositionSystem : UpdateSystemBase
{
    private CachedEntityQuery<GridPositionComponent, TransformComponent>? _query;

    public override void OnStart(IEntityWorld world)
    {
        _query = world.CreateCachedQuery<GridPositionComponent, TransformComponent>().Build();
    }

    public override void Update(IEntityWorld world, GameTime gameTime)
    {
        _query!.ForEach((entity, grid, transform) =>
        {
            transform.Position = BoardLayout.CellCenter(grid.Cell.X, grid.Cell.Y);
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
