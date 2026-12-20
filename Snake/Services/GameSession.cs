// The state of one play session: score, length of the run and how fast the snake
// moves. The scene reports events to it (an animal was eaten) and reads it to draw
// the HUD. It is registered as scoped in Program.cs, so every GameScene gets a fresh
// instance and a new game always starts from zero, while the high score comes from
// the singleton IHighScoreStore and survives between games.

namespace Snake.Services;

public class GameSession
{
    private const float StartingStepInterval = 0.16f;
    private const float StepIntervalDecrease = 0.003f;
    private const float MinimumStepInterval = 0.07f;
    private const int PointsPerFood = 10;

    private readonly IHighScoreStore _highScores;

    /// <summary>Starts a fresh session, loading the saved high score to beat.</summary>
    public GameSession(IHighScoreStore highScores)
    {
        _highScores = highScores;
        HighScore = highScores.Load();
    }

    /// <summary>Points scored so far this session.</summary>
    public int Score { get; private set; }

    /// <summary>The best score seen so far: the saved record, or this session's score if it is higher.</summary>
    public int HighScore { get; private set; }

    /// <summary>How many animals the snake has eaten this session.</summary>
    public int FoodEaten { get; private set; }

    /// <summary>Seconds between snake steps. It shrinks with every animal eaten, so the game speeds up.</summary>
    public float StepInterval => Math.Max(MinimumStepInterval, StartingStepInterval - (FoodEaten * StepIntervalDecrease));

    /// <summary>Adds the points for one eaten animal and speeds the game up.</summary>
    public void RecordFoodEaten()
    {
        FoodEaten++;
        Score += PointsPerFood;
        HighScore = Math.Max(HighScore, Score);
    }

    /// <summary>Saves the score if it beat the record. Returns true when it did.</summary>
    public bool SaveHighScore()
    {
        if (Score <= _highScores.Load())
        {
            return false;
        }

        _highScores.Save(Score);

        return true;
    }
}
