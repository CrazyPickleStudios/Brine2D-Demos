# Snake

A small Brine2D demo: steer the snake around the grid, eat the animals, and don't hit a wall or yourself. The snake speeds up with every animal eaten, and your best score is saved between runs. Art is from Kenney's *Animal Pack Remastered* and *Puzzle Pack*, and sounds from his *Interface Sounds* and *Digital Audio* (all CC0, see the license files in `assets/`).

**Controls:** Arrow keys, WASD or the d-pad to steer, P (or Start) to pause, Esc to go back to the title.

## What it shows

| Brine2D feature | Where |
| --- | --- |
| App setup, DI registration, scene registration | `Program.cs` |
| Scenes, `OnLoadAsync` / `OnEnter` / `OnUpdate`, scene switching | `Scenes/` |
| Game logic kept separate from the engine (plain C#, unit testable) | `Gameplay/SnakeBoard.cs` |
| Components as plain data | `Gameplay/GridPositionComponent.cs` |
| A system that applies a rule to every matching entity | `Gameplay/GridPositionSystem.cs` |
| A render system that draws a backdrop with no entities | `Gameplay/BoardRenderSystem.cs` |
| Input actions with several bindings per action | `Controls/GameActions.cs` |
| Input buffering so quick turns are never dropped | `GameScene.QueueTurn` |
| Fixed-step game logic driven by an accumulated timer | `GameScene.Advance` |
| Recycling entities instead of shifting or reallocating them | `GameScene.MoveBody` |
| Scoped services for per-session state | `Services/GameSession.cs` |
| An interface-backed singleton for persistence | `Services/IHighScoreStore.cs`, `Services/FileHighScoreStore.cs` |
| `UICanvas` HUD | `Scenes/` + `UI/UICanvasRenderSystem.cs` |
| Typed asset paths from `Brine2D.Build` | `Assets.Images.*` and `Assets.Audio.*` |
| Typed asset manifest, preload in `OnLoadAsync`, unload on exit | `Services/GameSounds.cs`, `GameScene` |

The design splits three ways: `SnakeBoard` owns the rules, the entities and `GridPositionSystem` own the picture, and `GameScene` coordinates between them. There is no physics, since a grid game has nothing for it to do.

## Run

```
dotnet run --project Snake
```
