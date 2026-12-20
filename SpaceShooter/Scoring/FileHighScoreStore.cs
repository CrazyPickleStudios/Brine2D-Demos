// The real, disk-backed IHighScoreStore. It keeps the high score as JSON in the
// user's AppData folder. It is registered as a singleton because the score has to
// outlive any single play session, and a damaged file is treated as "no score" so
// it can never crash the game.

using System.Text.Json;

namespace SpaceShooter.Scoring
{
    public class FileHighScoreStore : IHighScoreStore
    {
        private readonly string _path;

        public FileHighScoreStore()
        {
            var dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SpaceShooter");
            Directory.CreateDirectory(dir);
            _path = Path.Combine(dir, "highscore.json");
        }

        public int Load()
        {
            if (!File.Exists(_path))
            {
                return 0;
            }

            try
            {
                var json = File.ReadAllText(_path);
                return JsonSerializer.Deserialize<HighScoreData>(json)?.HighScore ?? 0;
            }
            catch
            {
                return 0; // corrupted or unreadable file — fail safe rather than crash the game
            }
        }

        public void Save(int score) =>
            File.WriteAllText(_path, JsonSerializer.Serialize(new HighScoreData { HighScore = score }));

        private class HighScoreData
        {
            public int HighScore { get; set; }
        }
    }
}
