// The best score since the game was launched. It is a singleton because it has to
// outlive individual scenes.

namespace SpaceRocks.Services;

public class HighScores
{
    public int Best { get; private set; }

    public void Submit(int score) => Best = Math.Max(Best, score);
}
