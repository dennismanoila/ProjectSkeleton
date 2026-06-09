namespace TheAdventure;

public sealed class Bullet : Entity
{
    private double _lifetime;
    private int _screenWidth;
    private int _screenHeight;

    private const float Speed = 620f;
    private const double MaxLifetime = 0.75;

    public Bullet(float x, float y, float angleDegrees, int screenWidth, int screenHeight)
        : base(x, y)
    {
        float rad = angleDegrees * MathF.PI / 180f;
        VelocityX = MathF.Cos(rad) * Speed;
        VelocityY = MathF.Sin(rad) * Speed;
        _screenWidth = screenWidth;
        _screenHeight = screenHeight;
        _lifetime = MaxLifetime;
    }

    public void Resize(int screenWidth, int screenHeight)
    {
        _screenWidth = screenWidth;
        _screenHeight = screenHeight;
    }

    public override void Update(double deltaTime, InputState input)
    {
        _lifetime -= deltaTime;
        if (_lifetime <= 0)
        {
            IsAlive = false;
            return;
        }

        ApplyVelocity(deltaTime);
        WrapPosition(_screenWidth, _screenHeight);
    }

    public override void Render(GameRenderer renderer)
    {
        float speed = MathF.Sqrt(VelocityX * VelocityX + VelocityY * VelocityY);
        float dx = VelocityX / speed * 7f;
        float dy = VelocityY / speed * 7f;
        renderer.SetColor(255, 230, 80);
        renderer.DrawLine(X - dx, Y - dy, X + dx, Y + dy);   // 14 px directional dash
    }
}
