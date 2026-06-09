using Silk.NET.SDL;
using SdlRenderer = Silk.NET.SDL.Renderer;
using SdlWindow = Silk.NET.SDL.Window;

namespace TheAdventure;

public sealed class GameRenderer : IDisposable
{
    private readonly Sdl _sdl;
    private readonly nint _renderer;
    private readonly nint _window;
    private bool _disposed;

    public int Width { get; private set; }
    public int Height { get; private set; }

    public unsafe GameRenderer(Sdl sdl, nint renderer, nint window)
    {
        _sdl = sdl;
        _renderer = renderer;
        _window = window;
        _sdl.SetRenderDrawBlendMode((SdlRenderer*)_renderer, BlendMode.None);
        RefreshSize();
    }

    public unsafe void RefreshSize()
    {
        int w = 0, h = 0;
        _sdl.GetWindowSize((SdlWindow*)_window, ref w, ref h);
        Width = w;
        Height = h;
    }

    public unsafe void Clear(byte r = 0, byte g = 0, byte b = 0)
    {
        _sdl.SetRenderDrawColor((SdlRenderer*)_renderer, r, g, b, 255);
        _sdl.RenderClear((SdlRenderer*)_renderer);
    }

    public unsafe void Present() => _sdl.RenderPresent((SdlRenderer*)_renderer);

    public unsafe void SetColor(byte r, byte g, byte b, byte a = 255)
        => _sdl.SetRenderDrawColor((SdlRenderer*)_renderer, r, g, b, a);

    public unsafe void DrawLine(float x1, float y1, float x2, float y2)
        => _sdl.RenderDrawLineF((SdlRenderer*)_renderer, x1, y1, x2, y2);

    // AI-generated
    // Scanline polygon fill using DrawLine.
    // Lines shorter than ~10 px are invisible on this system, so we skip them;
    // very pointy tips won't fill completely but the bulk of any shape will.
    public void FillPolygon((float x, float y)[] verts)
    {
        int n = verts.Length;
        if (n < 3) return;

        float minY = verts[0].y, maxY = verts[0].y;
        for (int i = 1; i < n; i++)
        {
            if (verts[i].y < minY) minY = verts[i].y;
            if (verts[i].y > maxY) maxY = verts[i].y;
        }

        for (float sy = MathF.Ceiling(minY); sy <= maxY; sy += 1f)
        {
            float xMin = float.MaxValue, xMax = float.MinValue;
            for (int i = 0; i < n; i++)
            {
                float x1 = verts[i].x,        y1 = verts[i].y;
                float x2 = verts[(i+1) % n].x, y2 = verts[(i+1) % n].y;
                if ((y1 <= sy && sy < y2) || (y2 <= sy && sy < y1))
                {
                    float x = x1 + (sy - y1) / (y2 - y1) * (x2 - x1);
                    if (x < xMin) xMin = x;
                    if (x > xMax) xMax = x;
                }
            }
            if (xMax - xMin >= 10f)
                DrawLine(xMin, sy, xMax, sy);
        }
    }
    // end AI-generated

    public unsafe void SetWindowTitle(string title)
        => _sdl.SetWindowTitle((SdlWindow*)_window, title);

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        GC.SuppressFinalize(this);
    }
}
