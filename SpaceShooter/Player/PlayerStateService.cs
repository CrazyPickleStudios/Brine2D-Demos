// Tracks the player's lives. It is a service because the HUD, the lifecycle
// service and the game-over check all need to agree on one value. It is registered
// as scoped, so it should start fresh for each new game.

namespace SpaceShooter.Player
{
    public class PlayerStateService
    {
        public int Lives { get; private set; } = 3;
        public bool IsGameOver => Lives <= 0;

        public void LoseLife()
        {
            if (Lives > 0)
            {
                Lives--;
            }
        }

        public void AddLife() => Lives++;
    }
}
