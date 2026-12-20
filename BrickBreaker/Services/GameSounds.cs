// Every sound effect the game plays, declared once as a typed manifest. The scene
// preloads the whole manifest in OnLoadAsync, so nothing hitches mid-game, and
// unloads it again when the scene goes away. It is registered as scoped in
// Program.cs, so the scene and the behaviors that play sounds share one instance.

namespace BrickBreaker.Services;

public class GameSounds : AssetManifest
{
    public readonly AssetRef<ISoundEffect> PaddleHit = Sound(Assets.Audio.ImpactPlankMedium000);
    public readonly AssetRef<ISoundEffect> WallHit = Sound(Assets.Audio.ImpactGenericLight000);
    public readonly AssetRef<ISoundEffect> BrickBreak = Sound(Assets.Audio.ImpactGlassLight000);
    public readonly AssetRef<ISoundEffect> Launch = Sound(Assets.Audio.ImpactPlateLight000);
    public readonly AssetRef<ISoundEffect> LifeLost = Sound(Assets.Audio.ImpactSoftHeavy000);
    public readonly AssetRef<ISoundEffect> LevelClear = Sound(Assets.Audio.ImpactBellHeavy000);
    public readonly AssetRef<ISoundEffect> GameOver = Sound(Assets.Audio.ImpactMetalHeavy000);
}
