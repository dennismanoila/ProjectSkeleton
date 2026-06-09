// AI-generated
namespace TheAdventure;

// 5×7 bitmap font rendered entirely with DrawLine.
// Each glyph pixel is rendered by TWO passes:
//   H-pass: horizontal runs per row  → makes wide strokes (top/bottom bars) long lines
//   V-pass: vertical   runs per col  → makes tall strokes (sides of C/O/S/…) long lines
// At scale=5 a 2-pixel run = 10 px, which is right at the SDL line-length visibility
// floor on the hardware renderer.  Isolated single pixels remain invisible (~5 px) but
// every connected stroke is guaranteed to appear.
public static class PixelFont
{
    private static readonly Dictionary<char, string[]> Glyphs = new()
    {
        [' '] = [".....", ".....", ".....", ".....", ".....", ".....", "....."],

        ['0'] = [".###.", "#...#", "#...#", "#.#.#", "#...#", "#...#", ".###."],
        ['1'] = ["..#..", ".##..", "..#..", "..#..", "..#..", "..#..", ".###."],
        ['2'] = [".###.", "#...#", "....#", "..##.", ".#...", "#....", "#####"],
        ['3'] = [".###.", "....#", "....#", "..##.", "....#", "....#", ".###."],
        ['4'] = ["...#.", "..##.", ".#.#.", "#..#.", "#####", "...#.", "...#."],
        ['5'] = ["#####", "#....", "#....", "####.", "....#", "....#", "####."],
        ['6'] = [".###.", "#....", "#....", "####.", "#...#", "#...#", ".###."],
        ['7'] = ["#####", "....#", "...#.", "..#..", ".#...", ".#...", ".#..."],
        ['8'] = [".###.", "#...#", "#...#", ".###.", "#...#", "#...#", ".###."],
        ['9'] = [".###.", "#...#", "#...#", ".####", "....#", "....#", ".###."],

        ['A'] = [".###.", "#...#", "#...#", "#####", "#...#", "#...#", "#...#"],
        ['B'] = ["####.", "#...#", "#...#", "####.", "#...#", "#...#", "####."],
        ['C'] = [".###.", "#...#", "#....", "#....", "#....", "#...#", ".###."],
        ['D'] = ["####.", "#...#", "#...#", "#...#", "#...#", "#...#", "####."],
        ['E'] = ["#####", "#....", "#....", "####.", "#....", "#....", "#####"],
        ['F'] = ["#####", "#....", "#....", "####.", "#....", "#....", "#...."],
        ['G'] = [".###.", "#...#", "#....", "#.###", "#...#", "#...#", ".####"],
        ['H'] = ["#...#", "#...#", "#...#", "#####", "#...#", "#...#", "#...#"],
        ['I'] = [".###.", "..#..", "..#..", "..#..", "..#..", "..#..", ".###."],
        ['J'] = ["..###", "...#.", "...#.", "...#.", "...#.", "#..#.", ".##.."],
        ['K'] = ["#...#", "#..#.", "#.#..", "##...", "#.#..", "#..#.", "#...#"],
        ['L'] = ["#....", "#....", "#....", "#....", "#....", "#....", "#####"],
        ['M'] = ["#...#", "##.##", "#.#.#", "#...#", "#...#", "#...#", "#...#"],
        ['N'] = ["#...#", "##..#", "#.#.#", "#..##", "#...#", "#...#", "#...#"],
        ['O'] = [".###.", "#...#", "#...#", "#...#", "#...#", "#...#", ".###."],
        ['P'] = ["####.", "#...#", "#...#", "####.", "#....", "#....", "#...."],
        ['Q'] = [".###.", "#...#", "#...#", "#...#", "#.#.#", "#..##", ".####"],
        ['R'] = ["####.", "#...#", "#...#", "####.", "#.#..", "#..#.", "#...#"],
        ['S'] = [".###.", "#...#", "#....", ".###.", "....#", "#...#", ".###."],
        ['T'] = ["#####", "..#..", "..#..", "..#..", "..#..", "..#..", "..#.."],
        ['U'] = ["#...#", "#...#", "#...#", "#...#", "#...#", "#...#", ".###."],
        ['V'] = ["#...#", "#...#", "#...#", "#...#", ".#.#.", ".#.#.", "..#.."],
        ['W'] = ["#...#", "#...#", "#...#", "#.#.#", "#.#.#", "##.##", "#...#"],
        ['X'] = ["#...#", "#...#", ".#.#.", "..#..", ".#.#.", "#...#", "#...#"],
        ['Y'] = ["#...#", "#...#", ".#.#.", "..#..", "..#..", "..#..", "..#.."],
        ['Z'] = ["#####", "....#", "...#.", "..#..", ".#...", "#....", "#####"],

        [':'] = [".....", "..#..", "..#..", ".....", "..#..", "..#..", "....."],
        ['-'] = [".....", ".....", ".....", "#####", ".....", ".....", "....."],
        ['!'] = ["..#..", "..#..", "..#..", "..#..", "..#..", ".....", "..#.."],
        ['.'] = [".....", ".....", ".....", ".....", ".....", ".....", "..#.."],
    };

    private const int GlyphW = 5;
    private const int GlyphH = 7;

    public static float MeasureWidth(string text, int scale = 5) =>
        text.Length == 0 ? 0 : (text.Length * 6 - 1) * scale;

    public static void DrawString(GameRenderer renderer, string text,
                                  float x, float y, int scale = 5,
                                  byte r = 255, byte g = 255, byte b = 255)
    {
        renderer.SetColor(r, g, b);
        float cx = x;

        foreach (char ch in text.ToUpperInvariant())
        {
            if (!Glyphs.TryGetValue(ch, out var rows))
            {
                cx += 6 * scale;
                continue;
            }

            // ── Horizontal pass: consecutive lit pixels per row ──────────────
            // Makes top/bottom bars and any wide run into a single long DrawLine.
            for (int row = 0; row < GlyphH; row++)
            {
                string line = rows[row];
                int col = 0;
                while (col < GlyphW)
                {
                    if (line[col] != '#') { col++; continue; }
                    int runStart = col;
                    while (col < GlyphW && line[col] == '#') col++;

                    float x1 = cx + runStart * scale;
                    float x2 = cx + col    * scale - 1;
                    for (int dy = 0; dy < scale; dy++)
                        renderer.DrawLine(x1, y + row * scale + dy, x2, y + row * scale + dy);
                }
            }

            // ── Vertical pass: consecutive lit pixels per column ─────────────
            // Makes tall side-strokes (C/O/S left side, etc.) into long DrawLines
            // instead of many short horizontals that fall below the SDL threshold.
            for (int col = 0; col < GlyphW; col++)
            {
                int row = 0;
                while (row < GlyphH)
                {
                    if (rows[row][col] != '#') { row++; continue; }
                    int runStart = row;
                    while (row < GlyphH && rows[row][col] == '#') row++;

                    float y1 = y + runStart * scale;
                    float y2 = y + row      * scale - 1;
                    for (int dx = 0; dx < scale; dx++)
                        renderer.DrawLine(cx + col * scale + dx, y1, cx + col * scale + dx, y2);
                }
            }

            cx += 6 * scale;
        }
    }
}
// end AI-generated
