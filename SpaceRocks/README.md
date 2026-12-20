# Space Rocks

A small Brine2D demo in the classic rock-shooter style: rotate, thrust and blast your way through waves of drifting rocks while a saucer takes pot-shots at you. Art is from Kenney's *Space Shooter Remastered* and sounds from his *Sci-Fi Sounds* (both CC0, see the license files in `assets/`).

**Controls:** Left/Right or A/D (or the left stick) to turn, Up or W (gamepad A) to thrust, Space (gamepad X) to fire, Enter (Start) to begin or restart, Esc (Back) to return to the title, or to quit from it.

**Rules:** Large rocks split into medium ones, then small ones. Smaller rocks are worth more. A new ship is shielded for three seconds and bounces off rocks. You get an extra life every 10,000 points.

## What it shows

| Brine2D feature | Where |
| --- | --- |
| App setup, DI lifetimes (singleton vs. scoped) | `Program.cs` |
| Scenes, `OnLoadAsync` / `OnEnter` / `OnExit` / `OnUnloadAsync` | `Scenes/` |
| Components as plain data | `Components/` |
| Systems: one rule for many entities, cached queries | `Systems/` |
| Behaviors: logic for one entity, with constructor injection | `Behaviors/` |
| Factories that build entities, services that hold the rules | `Services/` |
| Parent and child entities | `Services/ShipFactory.cs` |
| Box2D: dynamic bodies, triggers, layers and masks, teleporting | `Services/`, `Common/CollisionLayers.cs`, `Systems/ScreenWrapSystem.cs` |
| Particle bursts that clean themselves up | `Services/EffectsService.cs` |
| Custom render system | `Rendering/StarfieldRenderSystem.cs` |
| Input actions and gamepad rumble | `Controls/GameActions.cs`, `GameScene` |
| Typed asset manifest and generated `Assets.*` paths | `Services/GameAssets.cs` |
| Texture atlas built at load time | `Services/GameSprites.cs` |
| Fade transitions between scenes | `Scenes/` |
| One-shot and looping sound effects | `CombatService`, `ShipBehavior`, `SaucerBehavior` |
| `UICanvas` labels and images | `Scenes/`, `UI/UICanvasRenderSystem.cs` |

## Rules of thumb used here

- **Physics state changes go in `FixedUpdate`;** timers, input presses and visuals go in `Update`.
- **A dynamic body belongs to Box2D.** Set its velocity, and use `Teleport` to move it.
- **Collision callbacks only report.** `CombatService` decides what a hit means.
- **Stop looping sounds yourself.** They keep playing after their entity is destroyed.

## Run

```
dotnet run --project SpaceRocks
```
