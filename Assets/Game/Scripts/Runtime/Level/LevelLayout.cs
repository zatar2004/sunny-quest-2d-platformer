using System;
using System.Collections.Generic;
using System.Linq;

namespace Sunny.Level
{
    public sealed class Spawn
    {
        public Spawn(char kind, int x, int y, int id) { Kind = kind; X = x; Y = y; Id = id; }
        public char Kind { get; }
        public int X { get; }
        public int Y { get; }
        public int Id { get; }
        public override string ToString() => $"{Kind}@{X},{Y}#{Id}";
    }

    /// <summary>
    /// A level written as text, one character per 1×1 cell. Lines starting with ';' are comments.
    /// The last line is the bottom (y = 0). Legend: # ground, = one-way platform, . or space empty,
    /// slopes (see SlopeOf), ~ cave interior (drawn as a back wall, dark),
    /// any other character is a spawn (see LevelSceneBuilder).
    /// </summary>
    public sealed class LevelLayout
    {
        public const char Ground = '#';
        public const char OneWay = '=';
        public const char PlayerStart = 'P';

        readonly char[,] cells;
        readonly bool[,] cave;
        readonly List<Spawn> spawns;

        LevelLayout(char[,] cells, List<Spawn> spawns)
        {
            this.cells = cells;
            this.spawns = spawns;
            cave = BuildCaveMask(cells);
        }

        static bool IsSpawnChar(char c) => c != '.' && c != Ground && c != OneWay && c != CaveBack && SlopeOf(c) == SlopeKind.None;

        static bool[,] BuildCaveMask(char[,] cells)
        {
            int w = cells.GetLength(0), h = cells.GetLength(1);
            var mask = new bool[w, h];
            for (int x = 0; x < w; x++)
                for (int y = 0; y < h; y++)
                    mask[x, y] = cells[x, y] == CaveBack;
            // Spawns touching cave cells (sideways or vertically) are inside the cave too.
            bool changed = true;
            while (changed)
            {
                changed = false;
                for (int x = 0; x < w; x++)
                    for (int y = 0; y < h; y++)
                    {
                        if (mask[x, y] || !IsSpawnChar(cells[x, y])) continue;
                        bool near = (x > 0 && mask[x - 1, y]) || (x < w - 1 && mask[x + 1, y])
                                    || (y > 0 && mask[x, y - 1]) || (y < h - 1 && mask[x, y + 1]);
                        if (near) { mask[x, y] = true; changed = true; }
                    }
            }
            return mask;
        }

        public int Width => cells.GetLength(0);
        public int Height => cells.GetLength(1);
        public IReadOnlyList<Spawn> Spawns => spawns;

        public bool InRange(int x, int y) => x >= 0 && y >= 0 && x < Width && y < Height;
        public bool IsSolid(int x, int y) => InRange(x, y) && cells[x, y] == Ground;
        public bool IsOneWay(int x, int y) => InRange(x, y) && cells[x, y] == OneWay;
        public const char CaveBack = '~';

        /// <summary>True for cave interior cells ('~'), and for spawns placed inside a cave.</summary>
        public bool IsCaveBack(int x, int y) => InRange(x, y) && cave[x, y];
        public SlopeKind SlopeAt(int x, int y) => InRange(x, y) ? SlopeOf(cells[x, y]) : SlopeKind.None;

        /// <summary>Slope characters: / and BACKSLASH are 45° up/down; { } a gentle rise (low, high); [ ] a gentle fall (high, low).</summary>
        public static SlopeKind SlopeOf(char c)
        {
            switch (c)
            {
                case '/': return SlopeKind.SteepUp;
                case '\\': return SlopeKind.SteepDown;
                case '{': return SlopeKind.GentleUpLow;
                case '}': return SlopeKind.GentleUpHigh;
                case '[': return SlopeKind.GentleDownHigh;
                case ']': return SlopeKind.GentleDownLow;
                default: return SlopeKind.None;
            }
        }

        public static LevelLayout Parse(string text)
        {
            var lines = text.Replace("\r", "").Split('\n')
                .Where(l => !l.StartsWith(";"))
                .ToList();
            while (lines.Count > 0 && lines[lines.Count - 1].Length == 0) lines.RemoveAt(lines.Count - 1);
            if (lines.Count == 0) throw new FormatException("Level is empty.");

            int h = lines.Count;
            int w = lines.Max(l => l.Length);
            var cells = new char[w, h];
            var found = new List<(char kind, int x, int y)>();
            for (int row = 0; row < h; row++)
            {
                int y = h - 1 - row;
                for (int x = 0; x < w; x++)
                {
                    char c = x < lines[row].Length ? lines[row][x] : '.';
                    if (c == ' ') c = '.';
                    cells[x, y] = c;
                    if (IsSpawnChar(c)) found.Add((c, x, y));
                }
            }

            int starts = found.Count(f => f.kind == PlayerStart);
            if (starts != 1) throw new FormatException($"Level needs exactly one player start 'P' (found {starts}).");

            var spawns = found
                .OrderBy(f => f.x).ThenBy(f => f.y)
                .Select((f, i) => new Spawn(f.kind, f.x, f.y, i))
                .ToList();
            return new LevelLayout(cells, spawns);
        }
    }
}
