// Score, lives and wave for one play-through. It is scoped, so every GameScene gets
// a fresh one and "restart" needs no reset code.

namespace SpaceRocks.Services;

public class GameSession
{
    private const int StartingLives = 3;
    private const int ExtraLifeEvery = 10_000;

    private int _nextExtraLife = ExtraLifeEvery;

    public int Score { get; private set; }
    public int Lives { get; private set; } = StartingLives;
    public int Wave { get; private set; }
    public bool IsGameOver => Lives <= 0;

    /// <summary>Raised when the score crosses an extra-life threshold.</summary>
    public event Action? ExtraLifeAwarded;

    public void AddScore(int points)
    {
        Score += points;

        if (Score >= _nextExtraLife)
        {
            _nextExtraLife += ExtraLifeEvery;
            Lives++;
            ExtraLifeAwarded?.Invoke();
        }
    }

    public void LoseLife() => Lives = Math.Max(0, Lives - 1);

    public void NextWave() => Wave++;
}
