// Anything that can load and save the high score. Scenes depend on this interface
// instead of on files, so Program.cs chooses the implementation (FileHighScoreStore)
// and a test or another platform could swap in a different one without touching
// any scene.

namespace SpaceShooter.Scoring
{
    public interface IHighScoreStore
    {
        int Load();
        void Save(int score);
    }
}
