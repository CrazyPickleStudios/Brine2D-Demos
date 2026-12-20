// Tracks the current wave number and whether the formation is ready. Many
// independent pieces read these (the dive behaviour, the breathing system and the
// ready check), so they live in a service. GameScene advances the wave.

namespace SpaceShooter.Enemies
{
    public class WaveDirectorService
    {
        public int WaveNumber { get; private set; } = 1;
        public bool FormationReady { get; set; }

        public void AdvanceWave()
        {
            WaveNumber++;
            FormationReady = false;
        }
    }
}
