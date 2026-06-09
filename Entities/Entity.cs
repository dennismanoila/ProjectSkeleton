namespace TheAdventure;

public abstract class Entity : IUpdatable, IRenderable
{
    public float X { get; protected set; }
    public float Y { get; protected set; }
    protected float VelocityX;
    protected float VelocityY;
    public bool IsAlive { get; protected set; } = true;

    public void Kill() => IsAlive = false;

    protected Entity(float x, float y)
    {
        X = x;
        Y = y;
    }

    protected void ApplyVelocity(double deltaTime)
    {
        X += VelocityX * (float)deltaTime;
        Y += VelocityY * (float)deltaTime;
    }

    protected void WrapPosition(int width, int height)
    {
        if (X < 0) X += width;
        else if (X > width) X -= width;
        if (Y < 0) Y += height;
        else if (Y > height) Y -= height;
    }

    public abstract void Update(double deltaTime, InputState input);
    public abstract void Render(GameRenderer renderer);
}
