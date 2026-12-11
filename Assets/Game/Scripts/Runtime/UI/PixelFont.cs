using System.Collections.Generic;
using UnityEngine;

namespace Sunny.UI
{
    /// <summary>
    /// The game's own 5x7 pixel font. Text is rendered into a small texture with a vertical colour
    /// gradient, a 1-pixel outline and an optional drop shadow, then shown at an integer scale.
    /// </summary>
    public static class PixelFont
    {
        public const int Height = 7;
        const int SpaceWidth = 3;

        static readonly Dictionary<char, string[]> Glyphs = new Dictionary<char, string[]>
        {
            ['A'] = new[] { ".###.", "#...#", "#...#", "#####", "#...#", "#...#", "#...#" },
            ['B'] = new[] { "####.", "#...#", "#...#", "####.", "#...#", "#...#", "####." },
            ['C'] = new[] { ".####", "#....", "#....", "#....", "#....", "#....", ".####" },
            ['D'] = new[] { "####.", "#...#", "#...#", "#...#", "#...#", "#...#", "####." },
            ['E'] = new[] { "#####", "#....", "#....", "####.", "#....", "#....", "#####" },
            ['F'] = new[] { "#####", "#....", "#....", "####.", "#....", "#....", "#...." },
            ['G'] = new[] { ".####", "#....", "#....", "#.###", "#...#", "#...#", ".###." },
            ['H'] = new[] { "#...#", "#...#", "#...#", "#####", "#...#", "#...#", "#...#" },
            ['I'] = new[] { "###", ".#.", ".#.", ".#.", ".#.", ".#.", "###" },
            ['J'] = new[] { "..###", "...#.", "...#.", "...#.", "#..#.", "#..#.", ".##.." },
            ['K'] = new[] { "#...#", "#..#.", "#.#..", "##...", "#.#..", "#..#.", "#...#" },
            ['L'] = new[] { "#....", "#....", "#....", "#....", "#....", "#....", "#####" },
            ['M'] = new[] { "#...#", "##.##", "#.#.#", "#.#.#", "#...#", "#...#", "#...#" },
            ['N'] = new[] { "#...#", "##..#", "#.#.#", "#..##", "#...#", "#...#", "#...#" },
            ['O'] = new[] { ".###.", "#...#", "#...#", "#...#", "#...#", "#...#", ".###." },
            ['P'] = new[] { "####.", "#...#", "#...#", "####.", "#....", "#....", "#...." },
            ['Q'] = new[] { ".###.", "#...#", "#...#", "#...#", "#.#.#", "#..#.", ".##.#" },
            ['R'] = new[] { "####.", "#...#", "#...#", "####.", "#.#..", "#..#.", "#...#" },
            ['S'] = new[] { ".####", "#....", "#....", ".###.", "....#", "....#", "####." },
            ['T'] = new[] { "#####", "..#..", "..#..", "..#..", "..#..", "..#..", "..#.." },
            ['U'] = new[] { "#...#", "#...#", "#...#", "#...#", "#...#", "#...#", ".###." },
            ['V'] = new[] { "#...#", "#...#", "#...#", "#...#", "#...#", ".#.#.", "..#.." },
            ['W'] = new[] { "#...#", "#...#", "#...#", "#.#.#", "#.#.#", "##.##", "#...#" },
            ['X'] = new[] { "#...#", "#...#", ".#.#.", "..#..", ".#.#.", "#...#", "#...#" },
            ['Y'] = new[] { "#...#", "#...#", ".#.#.", "..#..", "..#..", "..#..", "..#.." },
            ['Z'] = new[] { "#####", "....#", "...#.", "..#..", ".#...", "#....", "#####" },
            ['0'] = new[] { ".###.", "#...#", "#..##", "#.#.#", "##..#", "#...#", ".###." },
            ['1'] = new[] { ".#.", "##.", ".#.", ".#.", ".#.", ".#.", "###" },
            ['2'] = new[] { ".###.", "#...#", "....#", "...#.", "..#..", ".#...", "#####" },
            ['3'] = new[] { "####.", "....#", "....#", ".###.", "....#", "....#", "####." },
            ['4'] = new[] { "...#.", "..##.", ".#.#.", "#..#.", "#####", "...#.", "...#." },
            ['5'] = new[] { "#####", "#....", "####.", "....#", "....#", "#...#", ".###." },
            ['6'] = new[] { ".###.", "#....", "#....", "####.", "#...#", "#...#", ".###." },
            ['7'] = new[] { "#####", "....#", "...#.", "..#..", "..#..", "..#..", "..#.." },
            ['8'] = new[] { ".###.", "#...#", "#...#", ".###.", "#...#", "#...#", ".###." },
            ['9'] = new[] { ".###.", "#...#", "#...#", ".####", "....#", "....#", ".###." },
            ['!'] = new[] { "#", "#", "#", "#", "#", ".", "#" },
            ['?'] = new[] { ".###.", "#...#", "....#", "...#.", "..#..", ".....", "..#.." },
            ['.'] = new[] { ".", ".", ".", ".", ".", ".", "#" },
            [','] = new[] { "..", "..", "..", "..", "..", ".#", "#." },
            [':'] = new[] { ".", "#", ".", ".", ".", "#", "." },
            ['-'] = new[] { "...", "...", "...", "###", "...", "...", "..." },
            ['+'] = new[] { "...", "...", ".#.", "###", ".#.", "...", "..." },
            ['/'] = new[] { "..#", "..#", ".#.", ".#.", ".#.", "#..", "#.." },
            ['%'] = new[] { "##...", "##..#", "...#.", "..#..", ".#...", "#..##", "...##" },
            ['('] = new[] { ".#", "#.", "#.", "#.", "#.", "#.", ".#" },
            [')'] = new[] { "#.", ".#", ".#", ".#", ".#", ".#", "#." },
            ['\''] = new[] { "#", "#", ".", ".", ".", ".", "." },
            ['<'] = new[] { "...#", "..#.", ".#..", "#...", ".#..", "..#.", "...#" },
            ['>'] = new[] { "#...", ".#..", "..#.", "...#", "..#.", ".#..", "#..." },
        };

        static char Norm(char c) => char.ToUpperInvariant(c);

        public static bool Has(char c) => Glyphs.ContainsKey(Norm(c));

        static int Width(char c)
        {
            if (c == ' ') return SpaceWidth;
            return Glyphs.TryGetValue(Norm(c), out var g) ? g[0].Length : SpaceWidth;
        }

        /// <summary>Width in pixels of the glyphs alone (1-pixel gap between characters).</summary>
        public static int Measure(string text)
        {
            if (string.IsNullOrEmpty(text)) return 0;
            int w = 0;
            for (int i = 0; i < text.Length; i++) w += Width(text[i]) + (i > 0 ? 1 : 0);
            return w;
        }

        /// <summary>
        /// Renders text with a top-to-bottom gradient, a 1px outline and (optionally) a 1px drop shadow.
        /// Size: (Measure + 2 + shadow) x (Height + 2 + shadow).
        /// </summary>
        public static Texture2D Render(string text, Color top, Color bottom, Color outline, bool shadow) =>
            Render(text, top, bottom, outline, shadow, false);

        /// <summary>Bold doubles every vertical stroke (one extra pixel per glyph) — used for big titles.</summary>
        public static Texture2D Render(string text, Color top, Color bottom, Color outline, bool shadow, bool bold)
        {
            text = text ?? "";
            int s = shadow ? 1 : 0;
            int glyphs = 0;
            foreach (char ch in text) if (ch != ' ') glyphs++;
            int w = Mathf.Max(1, Measure(text) + (bold ? glyphs : 0) + 2 + s);
            int h = Height + 2 + s;
            var fill = new Color[w, h];
            var solid = new bool[w, h];

            int pen = 1;
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (i > 0) pen += 1;
                if (c != ' ' && Glyphs.TryGetValue(Norm(c), out var g))
                {
                    for (int row = 0; row < Height; row++)
                    {
                        var line = g[row];
                        var color = Color.Lerp(top, bottom, row / (float)(Height - 1));
                        for (int col = 0; col < line.Length; col++)
                        {
                            if (line[col] != '#') continue;
                            int x = pen + col, y = h - 2 - row; // texture origin is bottom-left
                            solid[x, y] = true;
                            fill[x, y] = color;
                            if (bold) { solid[x + 1, y] = true; fill[x + 1, y] = color; }
                        }
                    }
                }
                pen += Width(c) + (bold && c != ' ' ? 1 : 0);
            }

            var px = new Color[w * h];
            var shadowColor = new Color(outline.r * 0.6f, outline.g * 0.6f, outline.b * 0.6f, outline.a * 0.85f);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    Color c = Color.clear;
                    if (shadow && Near(solid, x, y + 1, w, h)) c = shadowColor;
                    if (Near(solid, x, y, w, h)) c = outline;
                    if (solid[x, y]) c = fill[x, y];
                    px[y * w + x] = c;
                }
            }

            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
                name = "PixelText",
            };
            tex.SetPixels(px);
            tex.Apply(false, false);
            return tex;
        }

        static bool Near(bool[,] solid, int x, int y, int w, int h)
        {
            for (int dy = -1; dy <= 1; dy++)
                for (int dx = -1; dx <= 1; dx++)
                {
                    int nx = x + dx, ny = y + dy;
                    if (nx >= 0 && ny >= 0 && nx < w && ny < h && solid[nx, ny]) return true;
                }
            return false;
        }
    }

    public static class PixelScale
    {
        /// <summary>Largest whole-number scale at which the reference resolution fits the screen (at least 1).</summary>
        public static int For(int screenW, int screenH, int refW, int refH) =>
            Mathf.Max(1, Mathf.Min(screenW / refW, screenH / refH));
    }

    public static class Format
    {
        public static string Time(float seconds)
        {
            int s = Mathf.Max(0, Mathf.FloorToInt(seconds));
            return $"{s / 60}:{s % 60:00}";
        }

        public static string Count(int n, int digits) => n.ToString().PadLeft(digits, '0');
    }
}
