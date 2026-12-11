using System.Collections.Generic;
using UnityEngine;

namespace Sunny.Level
{
    public enum SlopeKind { None, SteepUp, SteepDown, GentleUpLow, GentleUpHigh, GentleDownHigh, GentleDownLow }

    /// <summary>Geometry of slope cells, in cell-local units (0..1 from the cell's bottom-left).</summary>
    public static class SlopeShapes
    {
        /// <summary>Height of the walkable surface at horizontal position x01 (0 = left edge, 1 = right edge).</summary>
        public static float SurfaceY(SlopeKind kind, float x01)
        {
            switch (kind)
            {
                case SlopeKind.SteepUp: return x01;
                case SlopeKind.SteepDown: return 1f - x01;
                case SlopeKind.GentleUpLow: return 0.5f * x01;
                case SlopeKind.GentleUpHigh: return 0.5f + 0.5f * x01;
                case SlopeKind.GentleDownHigh: return 1f - 0.5f * x01;
                case SlopeKind.GentleDownLow: return 0.5f - 0.5f * x01;
                default: return 1f;
            }
        }

        /// <summary>Collision polygon of a slope cell (counter-clockwise from bottom-left, no zero-length edges).</summary>
        public static Vector2[] Outline(SlopeKind kind)
        {
            var pts = new List<Vector2> { new Vector2(0f, 0f), new Vector2(1f, 0f) };
            float right = SurfaceY(kind, 1f), left = SurfaceY(kind, 0f);
            if (right > 0f) pts.Add(new Vector2(1f, right));
            if (left > 0f) pts.Add(new Vector2(0f, left));
            return pts.ToArray();
        }

        /// <summary>Velocity that keeps horizontal speed vx while following a surface with this normal.</summary>
        public static Vector2 AlongSurface(float vx, Vector2 normal)
        {
            if (normal.y >= 0.999f || normal.y <= 0.01f) return new Vector2(vx, 0f);
            return new Vector2(vx, -vx * normal.x / normal.y);
        }
    }
}
