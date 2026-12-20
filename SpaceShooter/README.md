# Space Shooter

A Brine2D demo inspired by Galaga: enemy formations, diving attacks, two-hit bosses and capture orbs that can steal your ship. Art is from Kenney's *Space Shooter Remastered* (CC0, see the license file in `Assets/`). There is no audio yet.

**Controls:** Left/Right arrows (or the left stick) to move, Space (or gamepad A) to fire, any key or button to start, or to return to the title after a game over.

**Rules:** Bosses take two hits. If a capture orb catches you, you lose a life and the boss keeps your ship. Destroy that boss to get the ship back as an extra life.

## What it shows

| Brine2D feature | Where |
| --- | --- |
| App setup, DI lifetimes (singleton vs. scoped), physics layers | `Program.cs` |
| Scenes and scene switching | `Scenes/` |
| Systems and behaviors working together | `Scenes/GameScene.cs` |
| Curved flight paths | `Movement/` |
| Enemy AI and formation management | `Enemies/` |
| Entity prefabs | `Weapons/BulletSpawnerService.cs`, `Capture/CaptureOrbSpawnerService.cs` |
| Multi-frame state: capture, rescue and respawn | `Player/PlayerLifecycleService.cs` |
| Input actions | `Player/PlayerActions.cs` |
| Drawing without sprites | `Capture/CaptureOrbRenderSystem.cs` |
| Particle explosions | `Effects/` |
| Saved high score | `Scoring/` |

## Run

```
dotnet run --project SpaceShooter
```
