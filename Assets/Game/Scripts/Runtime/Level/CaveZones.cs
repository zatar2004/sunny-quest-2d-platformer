using System.Collections.Generic;
using UnityEngine;

namespace Sunny.Level
{
    /// <summary>A run of columns containing cave cells, with the vertical extent of those cells (in cells).</summary>
    public readonly struct CaveZone
    {
        public CaveZone(int minX, int maxX, int minY, int maxY) { MinX = minX; MaxX = maxX; MinY = minY; MaxY = maxY; }
        public int MinX { get; }
        public int MaxX { get; }
        public int MinY { get; }
        public int MaxY { get; }
    }

    public static class CaveZones
    {
        public static List<CaveZone> Find(LevelLayout layout)
        {
            var zones = new List<CaveZone>();
            int start = -1, minY = int.MaxValue, maxY = int.MinValue;
            for (int x = 0; x <= layout.Width; x++)
            {
                bool any = false;
                if (x < layout.Width)
                {
                    for (int y = 0; y < layout.Height; y++)
                    {
                        if (!layout.IsCaveBack(x, y)) continue;
                        any = true;
                        minY = Mathf.Min(minY, y);
                        maxY = Mathf.Max(maxY, y);
                    }
                }
                if (any && start < 0) start = x;
                if (!any && start >= 0)
                {
                    zones.Add(new CaveZone(start, x - 1, minY, maxY));
                    start = -1;
                    minY = int.MaxValue;
                    maxY = int.MinValue;
                }
            }
            return zones;
        }
    }
}
