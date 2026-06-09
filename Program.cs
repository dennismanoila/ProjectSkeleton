using System.Diagnostics;
using Silk.NET.SDL;

namespace TheAdventure;

public static class Program
{
    public static async Task Main()
    {
        using var scores = new ScoreManager();
        await scores.LoadAsync();

        var sdl = new Sdl(new SdlContext());

        if (sdl.Init(Sdl.InitVideo | Sdl.InitAudio | Sdl.InitEvents | Sdl.InitTimer |
                     Sdl.InitGamecontroller | Sdl.InitJoystick) < 0)
            throw new InvalidOperationException("Failed to initialize SDL.");

        nint window;
        unsafe
        {
            window = (nint)sdl.CreateWindow(
                "Asteroids", Sdl.WindowposUndefined, Sdl.WindowposUndefined, 900, 900,
                (uint)WindowFlags.Resizable
            );
        }

        if (window == 0)
            throw sdl.GetErrorAsException() ?? new Exception("Failed to create window.");

        nint renderer;
        unsafe
        {
            renderer = (nint)sdl.CreateRenderer((Window*)window, -1, (uint)RendererFlags.Accelerated);
            sdl.RenderSetVSync((Renderer*)renderer, 1);
        }

        if (renderer == 0)
            throw sdl.GetErrorAsException() ?? new Exception("Failed to create renderer.");

        ReadOnlySpan<byte> keyboardState;
        unsafe
        {
            keyboardState = new(sdl.GetKeyboardState(null), (int)KeyCode.Count);
        }

        var input = new InputState();
        using var gameRenderer = new GameRenderer(sdl, renderer, window);
        var game = new Game(gameRenderer, scores);
        var timer = new Stopwatch();
        var ev = new Event();
        bool quit = false;

        timer.Start();

        while (!quit)
        {
            while (sdl.PollEvent(ref ev) != 0)
            {
                switch (ev.Type)
                {
                    case (uint)EventType.Quit:
                        quit = true;
                        break;
                    case (uint)EventType.Windowevent when ev.Window.Event == (byte)WindowEventID.SizeChanged:
                        gameRenderer.RefreshSize();
                        game.OnWindowResize();
                        break;
                    case (uint)EventType.Windowevent when ev.Window.Event == (byte)WindowEventID.TakeFocus:
                        unsafe { sdl.SetWindowInputFocus(sdl.GetWindowFromID(ev.Window.WindowID)); }
                        break;
                }
            }

            var deltaTime = timer.Elapsed.TotalSeconds;
            timer.Restart();

            input.Sync(keyboardState);
            game.Update(deltaTime, input);
            game.Render();
        }

        unsafe
        {
            sdl.DestroyRenderer((Renderer*)renderer);
            sdl.DestroyWindow((Window*)window);
        }

        sdl.Quit();
    }
}
