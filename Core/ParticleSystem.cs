// AI-generated
namespace TheAdventure;

public sealed class ParticleSystem
{
    private struct Particle
    {
        public float X, Y, VX, VY;
        public float Life, MaxLife;
        public byte  R, G, B;
        public float HalfLen;
        public float CosA, SinA;   // fixed line orientation (set at spawn from velocity)
    }

    private readonly List<Particle> _pool = new(256);

    public void Spawn(float x, float y, float vx, float vy,
                      float life, byte r, byte g, byte b, float halfLen = 7f)
    {
        float speed = MathF.Sqrt(vx * vx + vy * vy);
        float ca = speed > 0.01f ? vx / speed : 1f;
        float sa = speed > 0.01f ? vy / speed : 0f;
        _pool.Add(new Particle
        {
            X = x, Y = y, VX = vx, VY = vy,
            Life = life, MaxLife = life,
            R = r, G = g, B = b,
            HalfLen = halfLen,
            CosA = ca, SinA = sa
        });
    }

    public void Update(float dt)
    {
        for (int i = _pool.Count - 1; i >= 0; i--)
        {
            var p = _pool[i];
            p.X    += p.VX * dt;
            p.Y    += p.VY * dt;
            p.VX   *= MathF.Pow(0.88f, dt * 60f);   // frame-rate-independent drag
            p.VY   *= MathF.Pow(0.88f, dt * 60f);
            p.Life -= dt;
            if (p.Life <= 0) { _pool.RemoveAt(i); continue; }
            _pool[i] = p;
        }
    }

    public void Render(GameRenderer renderer)
    {
        foreach (var p in _pool)
        {
            float t  = p.Life / p.MaxLife;           // 1 = fresh, 0 = dead
            byte  r  = (byte)(p.R * t);
            byte  g  = (byte)(p.G * t);
            byte  b  = (byte)(p.B * t);
            float dx = p.CosA * p.HalfLen;
            float dy = p.SinA * p.HalfLen;
            renderer.SetColor(r, g, b);
            renderer.DrawLine(p.X - dx, p.Y - dy, p.X + dx, p.Y + dy);
        }
    }

    public void Clear() => _pool.Clear();
}
// end AI-generated
