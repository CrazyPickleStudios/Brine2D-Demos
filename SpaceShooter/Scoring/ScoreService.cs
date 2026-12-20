// Keeps the current score. Bullets add to it, and the HUD and high-score check
// read it, so it is a service with one shared instance.

namespace SpaceShooter.Scoring;

public class ScoreService
{
    public int CurrentScore { get; private set; }

    public void AddPoints(int points)
    {
        CurrentScore += points;
    }
}
