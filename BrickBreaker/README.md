# Brick Breaker

A small Brine2D demo: clear the bricks with a bouncing ball, keep it in play with the paddle, and survive as many levels as you can. Art is from Kenney's *Puzzle Pack* and sounds from his *Impact Sounds* (both CC0, see the license files in `assets/`).

**Controls:** Left/Right or A/D (or the left stick) to move, Space (or gamepad A) to launch the ball, Esc to quit to the title.

## What it shows

| Brine2D feature | Where |
| --- | --- |
| App setup, DI registration, scene registration | `Program.cs` |
| Scenes, `OnEnter` / `OnUpdate` / `OnExit`, scene switching | `Scenes/` |
| Entities built from components | `Scenes/GameScene.cs` |
| Components as plain data | `Gameplay/BrickComponent.cs` |
| Behaviors as per-entity logic | `Gameplay/PaddleBehavior.cs`, `Gameplay/BallBehavior.cs` |
| Box2D physics: static, kinematic and dynamic bodies, collision events | `GameScene` + `BallBehavior` |
| Input actions | `Controls/GameActions.cs` |
| Scoped services for per-session state | `Services/GameSession.cs` |
| `UICanvas` HUD | `Scenes/` + `UI/UICanvasRenderSystem.cs` |
| Typed asset paths from `Brine2D.Build` | `Assets.Images.*` and `Assets.Audio.*` |
| Typed asset manifest, preload in `OnLoadAsync`, unload on exit | `Services/GameSounds.cs`, `GameScene` |
| Playing sound effects | `BallBehavior`, `GameScene` |

There are no custom systems: with only a handful of entity types, a behavior per entity is simpler than a system. See SpaceShooter for a larger game that does use systems, services and prefabs.

## Run

```
dotnet run --project BrickBreaker
```
