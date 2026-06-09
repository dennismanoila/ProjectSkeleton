namespace TheAdventure;

public sealed class Game
{
    private GameState _state = GameState.Menu;
    private readonly GameRenderer _renderer;
    private readonly ScoreManager _scores;
    private readonly Random _rng = new();

    private Ship? _ship;
    private readonly List<Bullet>   _bullets   = [];
    private readonly List<Asteroid> _asteroids = [];

    private int    _score;
    private int    _lives;
    private int    _waveNumber;
    private double _invincibility;

    private readonly ParticleSystem _particles = new();
    private float _flashTimer;
    private bool  _flashGameOver;
    private const float FlashDuration = 0.20f;

    private const int   StartingLives  = 3;
    private const float BulletRadius   = 3f;
    private const float ShipHitRadius  = 11f;
    private const double InvincibleTime = 2.0;

    // Starfield
    private readonly float[] _starX;
    private readonly float[] _starY;
    private readonly byte[]  _starB;
    private readonly bool[]  _starV;
    private const int StarCount = 85;

    public Game(GameRenderer renderer, ScoreManager scores)
    {
        _renderer = renderer;
        _scores   = scores;

        _starX = new float[StarCount];
        _starY = new float[StarCount];
        _starB = new byte [StarCount];
        _starV = new bool [StarCount];
        for (int i = 0; i < StarCount; i++)
        {
            _starX[i] = _rng.NextSingle() * renderer.Width;
            _starY[i] = _rng.NextSingle() * renderer.Height;
            _starB[i] = (byte)(40 + _rng.Next(70));
            _starV[i] = _rng.Next(2) == 0;
        }

        _renderer.SetWindowTitle($"Asteroids — Best: {_scores.HighScore} — Press Enter to Start");
    }

    public void OnWindowResize()
    {
        _ship?.Resize(_renderer.Width, _renderer.Height);
        foreach (var b in _bullets)   b.Resize(_renderer.Width, _renderer.Height);
        foreach (var a in _asteroids) a.Resize(_renderer.Width, _renderer.Height);
    }

    // Game flow

    private void StartGame()
    {
        _bullets.Clear();
        _asteroids.Clear();
        _particles.Clear();
        _score        = 0;
        _lives        = StartingLives;
        _waveNumber   = 1;
        _invincibility = 0;
        _flashTimer   = 0;

        _ship = new Ship(_renderer.Width / 2f, _renderer.Height / 2f,
                         _renderer.Width, _renderer.Height);
        _ship.Fired += OnShipFired;

        SpawnWave(_waveNumber);
        _state = GameState.Playing;
        UpdateTitle();
    }

    private void SpawnWave(int wave)
    {
        int count = 3 + wave;
        for (int i = 0; i < count; i++)
        {
            var (x, y) = SafeSpawnPosition(150f);
            float angle = _rng.NextSingle() * 360f;
            float rad   = angle * MathF.PI / 180f;
            float speed = 35f + _rng.NextSingle() * 30f;
            _asteroids.Add(new Asteroid(x, y,
                MathF.Cos(rad) * speed, MathF.Sin(rad) * speed,
                AsteroidSize.Large, _renderer.Width, _renderer.Height, _rng));
        }
    }

    private (float x, float y) SafeSpawnPosition(float minDist)
    {
        float cx = _renderer.Width  / 2f;
        float cy = _renderer.Height / 2f;
        float x, y;
        do
        {
            x = _rng.NextSingle() * _renderer.Width;
            y = _rng.NextSingle() * _renderer.Height;
        }
        while (Distance(x, y, cx, cy) < minDist);
        return (x, y);
    }

    private void OnShipFired(float x, float y, float angle)
        => _bullets.Add(new Bullet(x, y, angle, _renderer.Width, _renderer.Height));

    private void UpdateTitle()
        => _renderer.SetWindowTitle(
            $"Asteroids  |  Wave {_waveNumber}  |  Score: {_score}  |  Best: {_scores.HighScore}  |  Lives: {_lives}");

    // Main loop

    public void Update(double deltaTime, InputState input)
    {
        // Twinkle 2 random stars every frame regardless of game state
        for (int k = 0; k < 2; k++)
            _starB[_rng.Next(StarCount)] = (byte)(35 + _rng.Next(75));

        switch (_state)
        {
            case GameState.Menu:
                if (input.JustPressed(KeyCode.Return))
                    StartGame();
                break;
            case GameState.Playing:
                UpdatePlaying(deltaTime, input);
                break;
            case GameState.GameOver:
                if (input.JustPressed(KeyCode.Return))
                {
                    _state = GameState.Menu;
                    _renderer.SetWindowTitle($"Asteroids — Best: {_scores.HighScore} — Press Enter to Start");
                }
                break;
        }
    }

    private void UpdatePlaying(double deltaTime, InputState input)
    {
        float dt = (float)deltaTime;

        _ship?.Update(deltaTime, input);

        // Engine exhaust particles
        if (_ship != null && _ship.IsThrusting)
        {
            float rad  = _ship.Angle * MathF.PI / 180f;
            float cosA = MathF.Cos(rad);
            float sinA = MathF.Sin(rad);
            // exhaust exits from the rear of the ship (Size * 0.6 = 10.8)
            float ex = _ship.X - cosA * 10.8f;
            float ey = _ship.Y - sinA * 10.8f;
            for (int i = 0; i < 2; i++)
            {
                float spread    = (_rng.NextSingle() - 0.5f) * 0.85f; // radians
                float backAngle = rad + MathF.PI + spread;
                float spd       = 90f + _rng.NextSingle() * 80f;
                byte  rr = (byte)(215 + _rng.Next(40));
                byte  gg = (byte)(50 + _rng.Next(100));
                _particles.Spawn(ex, ey,
                                 MathF.Cos(backAngle) * spd,
                                 MathF.Sin(backAngle) * spd,
                                 0.10f + _rng.NextSingle() * 0.14f, rr, gg, 10);
            }
        }

        foreach (var b in _bullets)   b.Update(deltaTime, input);
        foreach (var a in _asteroids) a.Update(deltaTime, input);

        _particles.Update(dt);

        if (_flashTimer > 0) _flashTimer -= dt;

        ResolveBulletCollisions();
        ResolveShipCollisions(deltaTime);

        _bullets.RemoveAll(b => !b.IsAlive);
        _asteroids.RemoveAll(a => !a.IsAlive);

        if (_asteroids.Count == 0)
        {
            _waveNumber++;
            SpawnWave(_waveNumber);
            UpdateTitle();
        }
    }

    private void ResolveBulletCollisions()
    {
        var newAsteroids = new List<Asteroid>();

        foreach (var bullet in _bullets.Where(b => b.IsAlive))
        {
            var hit = _asteroids.FirstOrDefault(a =>
                a.IsAlive &&
                Distance(bullet.X, bullet.Y, a.X, a.Y) < a.Radius + BulletRadius);

            if (hit is null) continue;

            bullet.Kill();
            _score += ScoreFor(hit.Size);
            SpawnExplosion(hit.X, hit.Y, hit.Size);
            newAsteroids.AddRange(hit.Split(_renderer.Width, _renderer.Height, _rng));
            UpdateTitle();
        }

        _asteroids.AddRange(newAsteroids);
    }

    private void ResolveShipCollisions(double deltaTime)
    {
        _invincibility -= deltaTime;
        if (_ship is null || _invincibility > 0) return;

        bool hit = _asteroids.Any(a =>
            Distance(_ship.X, _ship.Y, a.X, a.Y) < a.Radius + ShipHitRadius);

        if (!hit) return;

        _lives--;
        _flashGameOver = _lives <= 0;
        _flashTimer    = FlashDuration;
        SpawnDeathBurst(_ship.X, _ship.Y, _flashGameOver);
        UpdateTitle();

        if (_lives <= 0)
        {
            _state = GameState.GameOver;
            _ = _scores.SaveAsync(_score);
            _renderer.SetWindowTitle(
                $"GAME OVER  |  Score: {_score}  |  Best: {_scores.HighScore}  |  Press Enter");
            return;
        }

        _ship.Respawn(_renderer.Width / 2f, _renderer.Height / 2f);
        _invincibility = InvincibleTime;
    }

    // Particle helpers 

    private void SpawnExplosion(float x, float y, AsteroidSize size)
    {
        int   count   = size switch { AsteroidSize.Large => 13, AsteroidSize.Medium => 9, _ => 6 };
        float speed   = size switch { AsteroidSize.Large => 85f, AsteroidSize.Medium => 130f, _ => 170f };
        float maxLife = size switch { AsteroidSize.Large => 0.65f, AsteroidSize.Medium => 0.45f, _ => 0.30f };

        for (int i = 0; i < count; i++)
        {
            float angle = _rng.NextSingle() * MathF.Tau;
            float s     = speed * (0.35f + _rng.NextSingle() * 0.65f);
            float life  = maxLife * (0.5f + _rng.NextSingle() * 0.5f);
            byte  b     = (byte)(120 + _rng.Next(90));
            _particles.Spawn(x, y, MathF.Cos(angle) * s, MathF.Sin(angle) * s,
                             life, b, b, b);
        }
    }

    private void SpawnDeathBurst(float x, float y, bool gameOver)
    {
        int count = gameOver ? 22 : 14;
        for (int i = 0; i < count; i++)
        {
            float angle = _rng.NextSingle() * MathF.Tau;
            float s     = 140f + _rng.NextSingle() * 120f;
            float life  = 0.25f + _rng.NextSingle() * 0.35f;
            byte  r     = gameOver ? (byte)255 : (byte)180;
            byte  g     = gameOver ? (byte)50  : (byte)200;
            byte  b     = gameOver ? (byte)50  : (byte)255;
            _particles.Spawn(x, y, MathF.Cos(angle) * s, MathF.Sin(angle) * s,
                             life, r, g, b);
        }
    }

    // Rendering 

    public void Render()
    {
        // Brief coloured flash on ship hit
        byte fr = 0, fg = 0, fb = 0;
        if (_flashTimer > 0)
        {
            float t = MathF.Min(_flashTimer / FlashDuration, 1f);
            if (_flashGameOver) { fr = (byte)(160 * t); }
            else               { fr = (byte)(30 * t); fg = (byte)(20 * t); fb = (byte)(70 * t); }
        }
        _renderer.Clear(fr, fg, fb);

        RenderStars();

        switch (_state)
        {
            case GameState.Menu:      RenderMenu();      break;
            case GameState.Playing:   RenderPlaying();   break;
            case GameState.GameOver:  RenderGameOver();  break;
        }

        _renderer.Present();
    }

    private void RenderStars()
    {
        for (int i = 0; i < StarCount; i++)
        {
            byte b = _starB[i];
            _renderer.SetColor(b, b, b);
            float sx = _starX[i], sy = _starY[i];
            if (_starV[i])
                _renderer.DrawLine(sx, sy - 5, sx, sy + 5);
            else
                _renderer.DrawLine(sx - 5, sy, sx + 5, sy);
        }
    }

    private void RenderMenu()
    {
        int h = _renderer.Height;

        DrawCentered("ASTEROIDS",                  h / 2 - 100, 5);
        DrawCentered($"BEST: {_scores.HighScore}",  h / 2 +  20, 5, 200, 200, 200);
        DrawCentered("PRESS ENTER TO PLAY",         h / 2 + 100, 5, 150, 150, 150);
    }

    private void RenderPlaying()
    {
        foreach (var a in _asteroids) a.Render(_renderer);
        foreach (var b in _bullets)   b.Render(_renderer);

        bool shipVisible = _invincibility <= 0 || (int)(_invincibility * 8) % 2 == 0;
        if (shipVisible) _ship?.Render(_renderer);

        _particles.Render(_renderer);

        const int padX = 14;
        const int padY = 50;
        PixelFont.DrawString(_renderer, $"SCORE: {_score}", padX, padY, 5);
        string livesText = $"LIVES: {_lives}";
        float livesX = _renderer.Width - PixelFont.MeasureWidth(livesText, 5) - padX;
        PixelFont.DrawString(_renderer, livesText, livesX, padY, 5);
        DrawCentered($"WAVE {_waveNumber}", padY, 5, 160, 160, 160);
    }

    private void RenderGameOver()
    {
        _particles.Render(_renderer);

        int h = _renderer.Height;
        DrawCentered("GAME OVER",                  h / 2 - 100, 5, 255, 80, 80);
        DrawCentered($"SCORE: {_score}",            h / 2,       5);
        DrawCentered($"BEST: {_scores.HighScore}",  h / 2 +  65, 5, 200, 200, 200);
        DrawCentered("PRESS ENTER TO RESTART",      h / 2 + 140, 5, 150, 150, 150);
    }

    private void DrawCentered(string text, float y, int scale,
                               byte r = 255, byte g = 255, byte b = 255)
    {
        float x = (_renderer.Width - PixelFont.MeasureWidth(text, scale)) / 2f;
        PixelFont.DrawString(_renderer, text, x, y, scale, r, g, b);
    }

    // Helpers 

    private static int ScoreFor(AsteroidSize size) => size switch
    {
        AsteroidSize.Large  => 20,
        AsteroidSize.Medium => 50,
        AsteroidSize.Small  => 100,
        _                   => 0
    };

    private static float Distance(float x1, float y1, float x2, float y2)
    {
        float dx = x2 - x1;
        float dy = y2 - y1;
        return MathF.Sqrt(dx * dx + dy * dy);
    }
}
