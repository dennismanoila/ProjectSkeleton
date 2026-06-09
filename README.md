# Asteroids

A faithful Asteroids clone written in C# (.NET 10) using SDL2 via Silk.NET, with no game engine.

## Game description

You pilot a triangular spaceship through waves of progressively larger asteroid fields. Shoot asteroids to split them into smaller pieces: large ones break into two mediums, mediums into two smalls. Destroying all asteroids advances you to the next wave. You start with 3 lives; colliding with an asteroid costs one. Your high score is saved between sessions.

**Controls**

| Key   | Action          |
| ----- | --------------- |
| ↑ / W | Thrust          |
| ← / A | Rotate left     |
| → / D | Rotate right    |
| Space | Shoot           |
| Enter | Start / restart |

## Gameplay

![Gameplay](Animation.gif)

## Build & run

Requires [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

```bash
git clone <your-fork-url>
cd ProjectSkeleton
dotnet run
```

No additional setup needed: the Silk.NET NuGet packages bundle the SDL2 native binaries.

## AI usage summary

This project used **Claude Sonnet 4.6** (Anthropic, via Claude Code CLI) for debugging and corrections.
The core game logic (physics, collision detection, wave progression, entity structure, score persistence) was written by me. Claude helped diagnose SDL2 rendering issues, suggested fixes, and wrote two standalone modules: `PixelFont.cs` and `ParticleSystem.cs`.

See [AI_USAGE.md](AI_USAGE.md) for the full disclosure.
