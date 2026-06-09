using System.Text.Json;

namespace TheAdventure;

public sealed class ScoreManager : IDisposable
{
    private readonly string _filePath;
    private bool _disposed;

    public int HighScore { get; private set; }

    public ScoreManager()
    {
        string dir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Asteroids");
        Directory.CreateDirectory(dir);
        _filePath = Path.Combine(dir, "scores.json");
    }

    public async Task LoadAsync()
    {
        if (!File.Exists(_filePath)) return;
        try
        {
            string json = await File.ReadAllTextAsync(_filePath).ConfigureAwait(false);
            var data = JsonSerializer.Deserialize<ScoreData>(json);
            HighScore = data?.HighScore ?? 0;
        }
        catch (Exception)
        {
            HighScore = 0;
        }
    }

    public async Task SaveAsync(int score)
    {
        if (score <= HighScore) return;
        HighScore = score;
        var data = new ScoreData(score);
        string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(_filePath, json).ConfigureAwait(false);
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        GC.SuppressFinalize(this);
    }

    private sealed record ScoreData(int HighScore);
}
