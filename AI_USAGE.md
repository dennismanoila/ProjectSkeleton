# AI Usage Disclosure

## Tools used

| Tool                    | Version           | Use                                               |
| ----------------------- | ----------------- | ------------------------------------------------- |
| Claude Code (Anthropic) | Claude Sonnet 4.6 | Debugging, suggesting solutions, code corrections |

## How I used it

I built the game myself and used Claude Code in two ways:

**Debugging the SDL2 rendering pipeline.** The HUD text (score, lives, wave) was invisible during gameplay. I worked with Claude to diagnose the root cause: `RenderFillRectF` and texture blitting silently fail on the Windows 11 SDL hardware renderer, and `RenderDrawLineF` drops calls shorter than ~10 px. Claude suggested a bitmap font approach as the solution and wrote `PixelFont.cs` to implement it — this is one of the fully AI-generated files.

**Visual features and corrections.** For the particle system, animated effects, and polygon fill I asked Claude for solutions and it produced `ParticleSystem.cs` and the `FillPolygon` method. For the rest of the codebase (ship physics, asteroid splitting, collision detection, wave logic, score persistence) Claude helped by suggesting fixes, pointing out bugs, and correcting mistakes — the code and decisions are mine.

## Fully AI-generated files / blocks

Marked with `// AI-generated` / `// end AI-generated`:

- `Core/PixelFont.cs` — bitmap font, written by Claude to solve the SDL text rendering problem
- `Core/ParticleSystem.cs` — particle system for explosions and engine trail
- `GameRenderer.cs` — `FillPolygon` method (marked inline)

## Files written by me (with AI assistance for debugging / corrections)

- `Core/Game.cs`
- `Core/ScoreManager.cs`
- `Core/GameRenderer.cs` (except `FillPolygon`)
- `Entities/Ship.cs`
- `Entities/Asteroid.cs`
- `Entities/Bullet.cs`
- `Program.cs`
