// Every sound effect the game plays, declared once as a typed manifest. The scene
// preloads the whole manifest in OnLoadAsync, so nothing hitches mid-game, and
// unloads it again when the scene goes away. It is registered as scoped in
// Program.cs, so the scene and anything else that plays sounds share one instance.

namespace Snake.Services;

public class GameSounds : AssetManifest
{
    /// <summary>Played when the snake eats an animal.</summary>
    public readonly AssetRef<ISoundEffect> Eat = Sound(Assets.Audio.Pluck001);

    /// <summary>Played, quietly, each time the snake changes direction.</summary>
    public readonly AssetRef<ISoundEffect> Turn = Sound(Assets.Audio.Tick001);

    /// <summary>Played when the game is paused or resumed.</summary>
    public readonly AssetRef<ISoundEffect> Pause = Sound(Assets.Audio.Toggle001);

    /// <summary>Played when the game ends without a new record.</summary>
    public readonly AssetRef<ISoundEffect> Die = Sound(Assets.Audio.LowDown);

    /// <summary>Played for a new high score, or when the board is filled.</summary>
    public readonly AssetRef<ISoundEffect> NewRecord = Sound(Assets.Audio.PowerUp5);
}
