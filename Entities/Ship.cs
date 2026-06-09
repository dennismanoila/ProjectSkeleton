namespace TheAdventure;

public sealed class Ship : Entity
{
    private float _angle = -90f;
    private float _shootCooldown;
    private float _flameSize;
    private int _screenWidth;
    private int _screenHeight;

    private const float RotationSpeed = 200f;
    private const float ThrustForce = 250f;
    private const float MaxSpeed = 450f;
    private const float Drag = 0.99f;
    private const float Size = 18f;

    public float Angle       => _angle;
    public bool  IsThrusting => _flameSize > 0f;

    // Fired carries the bullet spawn position and angle
    public event Action<float, float, float>? Fired;

    public Ship(float x, float y, int screenWidth, int screenHeight)
        : base(x, y)
    {
        _screenWidth = screenWidth;
        _screenHeight = screenHeight;
    }

    public void Respawn(float x, float y)
    {
        X = x;
        Y = y;
        VelocityX = 0f;
        VelocityY = 0f;
        _angle = -90f;
    }

    public void Resize(int screenWidth, int screenHeight)
    {
        _screenWidth = screenWidth;
        _screenHeight = screenHeight;
    }

    public override void Update(double deltaTime, InputState input)
    {
        float dt = (float)deltaTime;

        if (input.IsDown(KeyCode.Left) || input.IsDown(KeyCode.A))
            _angle -= RotationSpeed * dt;
        if (input.IsDown(KeyCode.Right) || input.IsDown(KeyCode.D))
            _angle += RotationSpeed * dt;

        bool thrusting = input.IsDown(KeyCode.Up) || input.IsDown(KeyCode.W);
        _flameSize = thrusting ? 0.4f + Random.Shared.NextSingle() * 0.6f : 0f;

        if (thrusting)
        {
            float rad = _angle * MathF.PI / 180f;
            VelocityX += MathF.Cos(rad) * ThrustForce * dt;
            VelocityY += MathF.Sin(rad) * ThrustForce * dt;

            float speed = MathF.Sqrt(VelocityX * VelocityX + VelocityY * VelocityY);
            if (speed > MaxSpeed)
            {
                float scale = MaxSpeed / speed;
                VelocityX *= scale;
                VelocityY *= scale;
            }
        }

        // Frame-rate independent drag
        VelocityX *= MathF.Pow(Drag, dt * 60f);
        VelocityY *= MathF.Pow(Drag, dt * 60f);

        ApplyVelocity(deltaTime);
        WrapPosition(_screenWidth, _screenHeight);

        _shootCooldown -= dt;
        if (input.JustPressed(KeyCode.Space) && _shootCooldown <= 0f)
        {
            float rad = _angle * MathF.PI / 180f;
            float noseX = X + MathF.Cos(rad) * Size;
            float noseY = Y + MathF.Sin(rad) * Size;
            Fired?.Invoke(noseX, noseY, _angle);
            _shootCooldown = 0.25f;
        }
    }

    public override void Render(GameRenderer renderer)
    {
        float rad = _angle * MathF.PI / 180f;
        float cosA = MathF.Cos(rad);
        float sinA = MathF.Sin(rad);

        // Nose tip
        float noseX = X + cosA * Size;
        float noseY = Y + sinA * Size;

        // Rear center, then spread left/right with perpendicular vector
        float rearX = X - cosA * Size * 0.6f;
        float rearY = Y - sinA * Size * 0.6f;

        float leftX = rearX + sinA * Size * 0.8f;
        float leftY = rearY - cosA * Size * 0.8f;
        float rightX = rearX - sinA * Size * 0.8f;
        float rightY = rearY + cosA * Size * 0.8f;

        // Thrust flame — outer orange cone
        if (_flameSize > 0f)
        {
            float flameTipX = rearX - cosA * Size * 1.1f * _flameSize;
            float flameTipY = rearY - sinA * Size * 1.1f * _flameSize;
            float fSpread   = Size * 0.35f;

            // Fill flame polygon first
            renderer.SetColor(200, 70, 10);
            renderer.FillPolygon([
                (flameTipX, flameTipY),
                (rearX + sinA * fSpread, rearY - cosA * fSpread),
                (rearX - sinA * fSpread, rearY + cosA * fSpread)
            ]);
            // Bright outline
            renderer.SetColor(255, 110, 20);
            renderer.DrawLine(flameTipX, flameTipY, rearX + sinA * fSpread, rearY - cosA * fSpread);
            renderer.DrawLine(flameTipX, flameTipY, rearX - sinA * fSpread, rearY + cosA * fSpread);

            if (_flameSize > 0.5f)
            {
                float hotTipX = rearX - cosA * Size * 0.75f * _flameSize;
                float hotTipY = rearY - sinA * Size * 0.75f * _flameSize;
                float hSpread = Size * 0.15f;
                renderer.SetColor(255, 240, 160);
                renderer.FillPolygon([
                    (hotTipX, hotTipY),
                    (rearX + sinA * hSpread, rearY - cosA * hSpread),
                    (rearX - sinA * hSpread, rearY + cosA * hSpread)
                ]);
            }
        }

        // Hull fill — dark navy
        renderer.SetColor(35, 45, 80);
        renderer.FillPolygon([
            (noseX, noseY),
            (leftX, leftY),
            (rightX, rightY)
        ]);

        // Hull outline — blue-white
        renderer.SetColor(200, 215, 255);
        renderer.DrawLine(noseX, noseY, leftX, leftY);
        renderer.DrawLine(noseX, noseY, rightX, rightY);
        renderer.DrawLine(leftX, leftY, rightX, rightY);

        // Keel spine
        renderer.DrawLine(rearX, rearY, X + cosA * Size * 0.25f, Y + sinA * Size * 0.25f);

        // Cockpit canopy fill + outline
        float cbX    = X + cosA * Size * 0.15f;
        float cbY    = Y + sinA * Size * 0.15f;
        float spread = Size * 0.4f;
        float cpX    = X + cosA * Size * 0.6f;
        float cpY    = Y + sinA * Size * 0.6f;
        renderer.SetColor(20, 90, 170);
        renderer.FillPolygon([
            (cbX + sinA * spread, cbY - cosA * spread),
            (cpX, cpY),
            (cbX - sinA * spread, cbY + cosA * spread)
        ]);
        renderer.SetColor(80, 180, 255);
        renderer.DrawLine(cbX + sinA * spread, cbY - cosA * spread, cpX, cpY);
        renderer.DrawLine(cbX - sinA * spread, cbY + cosA * spread, cpX, cpY);
        renderer.DrawLine(cbX + sinA * spread, cbY - cosA * spread,
                          cbX - sinA * spread, cbY + cosA * spread);
    }
}
