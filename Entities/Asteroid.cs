namespace TheAdventure;

public enum AsteroidSize { Large, Medium, Small }

public sealed class Asteroid : Entity
{
    private readonly AsteroidSize _size;
    private readonly float[] _vertexAngles;
    private readonly float[] _vertexRadii;
    private readonly float _rotationSpeed;
    private float _rotation;
    private int _screenWidth;
    private int _screenHeight;

    public AsteroidSize Size => _size;

    public float Radius => _size switch
    {
        AsteroidSize.Large  => 55f,
        AsteroidSize.Medium => 27f,
        AsteroidSize.Small  => 13f,
        _                   => 13f
    };

    public Asteroid(float x, float y, float vx, float vy,
                    AsteroidSize size, int screenWidth, int screenHeight,
                    Random? rng = null)
        : base(x, y)
    {
        _size = size;
        _screenWidth = screenWidth;
        _screenHeight = screenHeight;
        VelocityX = vx;
        VelocityY = vy;

        rng ??= Random.Shared;

        // Smaller asteroids spin faster; direction is random
        float baseSpeed = size switch
        {
            AsteroidSize.Large  => 15f,
            AsteroidSize.Medium => 35f,
            _                   => 60f
        };
        _rotationSpeed = (rng.NextSingle() * baseSpeed + baseSpeed * 0.5f)
                         * (rng.Next(2) == 0 ? 1f : -1f);

        int vertexCount = size switch
        {
            AsteroidSize.Large  => 12,
            AsteroidSize.Medium => 10,
            _                   => 8
        };

        _vertexAngles = new float[vertexCount];
        _vertexRadii  = new float[vertexCount];

        float step = 360f / vertexCount;
        for (int i = 0; i < vertexCount; i++)
        {
            // Offset each vertex slightly from the uniform angle to get a jagged look
            _vertexAngles[i] = i * step + rng.NextSingle() * step * 0.5f;
            _vertexRadii[i]  = Radius * (0.65f + rng.NextSingle() * 0.7f);
        }
    }

    // Returns the two smaller asteroids produced by this hit; marks this one dead.
    public List<Asteroid> Split(int screenWidth, int screenHeight, Random rng)
    {
        IsAlive = false;

        if (_size == AsteroidSize.Small)
            return [];

        var nextSize  = _size == AsteroidSize.Large ? AsteroidSize.Medium : AsteroidSize.Small;
        float currentSpeed = MathF.Sqrt(VelocityX * VelocityX + VelocityY * VelocityY);
        float childSpeed   = currentSpeed * (_size == AsteroidSize.Large ? 1.5f : 1.7f);

        var children = new List<Asteroid>(2);
        for (int i = 0; i < 2; i++)
        {
            float angle = rng.NextSingle() * 360f;
            float rad   = angle * MathF.PI / 180f;
            children.Add(new Asteroid(X, Y,
                MathF.Cos(rad) * childSpeed,
                MathF.Sin(rad) * childSpeed,
                nextSize, screenWidth, screenHeight, rng));
        }
        return children;
    }

    public void Resize(int screenWidth, int screenHeight)
    {
        _screenWidth  = screenWidth;
        _screenHeight = screenHeight;
    }

    public override void Update(double deltaTime, InputState input)
    {
        _rotation += _rotationSpeed * (float)deltaTime;
        ApplyVelocity(deltaTime);
        WrapPosition(_screenWidth, _screenHeight);
    }

    public override void Render(GameRenderer renderer)
    {
        int n = _vertexAngles.Length;

        // Precompute rotated vertices once
        var verts = new (float x, float y)[n];
        for (int i = 0; i < n; i++)
        {
            float a = (_vertexAngles[i] + _rotation) * MathF.PI / 180f;
            verts[i] = (X + MathF.Cos(a) * _vertexRadii[i],
                        Y + MathF.Sin(a) * _vertexRadii[i]);
        }

        // Fill body
        switch (_size)
        {
            case AsteroidSize.Large:  renderer.SetColor(55,  60,  70);  break;
            case AsteroidSize.Medium: renderer.SetColor(65,  58,  50);  break;
            default:                  renderer.SetColor(55,  55,  62);  break;
        }
        renderer.FillPolygon(verts);

        // Outer outline
        switch (_size)
        {
            case AsteroidSize.Large:  renderer.SetColor(170, 175, 185); break;
            case AsteroidSize.Medium: renderer.SetColor(185, 175, 165); break;
            default:                  renderer.SetColor(200, 200, 215); break;
        }
        for (int i = 0; i < n; i++)
        {
            int j = (i + 1) % n;
            renderer.DrawLine(verts[i].x, verts[i].y, verts[j].x, verts[j].y);
        }

        // Inner detail
        if (_size == AsteroidSize.Large)
        {
            const float InnerScale = 0.58f;
            var inner = new (float x, float y)[n];
            for (int i = 0; i < n; i++)
            {
                float a = (_vertexAngles[i] + _rotation) * MathF.PI / 180f;
                inner[i] = (X + MathF.Cos(a) * _vertexRadii[i] * InnerScale,
                            Y + MathF.Sin(a) * _vertexRadii[i] * InnerScale);
            }
            renderer.SetColor(40, 44, 55);
            renderer.FillPolygon(inner);
            renderer.SetColor(95, 100, 115);
            for (int i = 0; i < n; i++)
            {
                int j = (i + 1) % n;
                renderer.DrawLine(inner[i].x, inner[i].y, inner[j].x, inner[j].y);
            }
        }
        else if (_size == AsteroidSize.Medium)
        {
            renderer.SetColor(115, 110, 105);
            const float CrackScale = 0.70f;
            int half    = n / 2;
            int quarter = n / 4;
            float ac0 = (_vertexAngles[0]            + _rotation) * MathF.PI / 180f;
            float ac1 = (_vertexAngles[half]          + _rotation) * MathF.PI / 180f;
            float ac2 = (_vertexAngles[quarter]       + _rotation) * MathF.PI / 180f;
            float ac3 = (_vertexAngles[half + quarter]+ _rotation) * MathF.PI / 180f;
            renderer.DrawLine(X + MathF.Cos(ac0) * _vertexRadii[0]             * CrackScale,
                              Y + MathF.Sin(ac0) * _vertexRadii[0]             * CrackScale,
                              X + MathF.Cos(ac1) * _vertexRadii[half]          * CrackScale,
                              Y + MathF.Sin(ac1) * _vertexRadii[half]          * CrackScale);
            renderer.DrawLine(X + MathF.Cos(ac2) * _vertexRadii[quarter]       * CrackScale,
                              Y + MathF.Sin(ac2) * _vertexRadii[quarter]       * CrackScale,
                              X + MathF.Cos(ac3) * _vertexRadii[half + quarter]* CrackScale,
                              Y + MathF.Sin(ac3) * _vertexRadii[half + quarter]* CrackScale);
        }
    }
}
