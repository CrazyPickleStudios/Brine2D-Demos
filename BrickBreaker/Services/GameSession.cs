// The state of one play session: score, lives and level. Behaviors report events to
// it (a brick broke, the ball was lost) and the scene reads it to draw the HUD. It
// is registered as scoped in Program.cs, so every GameScene gets a fresh instance
// and a new game always starts from zero.

namespace BrickBreaker.Services;

public class GameSession
{
    private const int StartingLives = 3;
    private const float BaseBallSpeed = 380f;
    private const float SpeedPerLevel = 40f;

    public int Score { get; private set; }
    public int Lives { get; private set; } = StartingLives;
    public int Level { get; private set; } = 1;
    public bool IsGameOver => Lives <= 0;

    /// <summary>Pixels per second. Each level is a little faster than the last.</summary>
    public float BallSpeed => BaseBallSpeed + (Level - 1) * SpeedPerLevel;

    public void AddScore(int points) => Score += points;

    public void LoseLife() => Lives = Math.Max(0, Lives - 1);

    public void NextLevel() => Level++;
}
