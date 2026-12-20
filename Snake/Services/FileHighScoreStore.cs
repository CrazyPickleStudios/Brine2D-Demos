// The real, disk-backed IHighScoreStore. It keeps the high score as JSON in the
// user's AppData folder. It is registered as a singleton because the score has to
// outlive any single play session, and a damaged or unwritable file is treated as
// "no score" so it can never crash the game.

using System.Text.Json;

namespace Snake.Services;

public class FileHighScoreStore : IHighScoreStore
{
    private readonly string _path = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Brine2D-Snake", "highscore.json");

    /// <inheritdoc />
    public int Load()
    {
        try
        {
            return File.Exists(_path)
                ? JsonSerializer.Deserialize<HighScoreData>(File.ReadAllText(_path))?.HighScore ?? 0
                : 0;
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
        {
            return 0;
        }
    }

    /// <inheritdoc />
    public void Save(int score)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
            File.WriteAllText(_path, JsonSerializer.Serialize(new HighScoreData { HighScore = score }));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Losing a high score is better than crashing on game over.
        }
    }

    // The shape of the JSON file. A class of its own so the format can grow later.
    private class HighScoreData
    {
        public int HighScore { get; set; }
    }
}
