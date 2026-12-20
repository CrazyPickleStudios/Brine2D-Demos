// Anything that can load and save the high score. Scenes and GameSession depend on
// this interface instead of on files, so Program.cs chooses the implementation
// (FileHighScoreStore) and a test or another platform could swap in a different one.

namespace Snake.Services;

public interface IHighScoreStore
{
    /// <summary>Returns the saved high score, or 0 if there is none.</summary>
    int Load();

    /// <summary>Saves a new high score, replacing the old one.</summary>
    void Save(int score);
}
