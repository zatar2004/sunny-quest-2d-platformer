using System.Collections.Generic;

namespace Sunny.Core
{
    /// <summary>
    /// Several systems want to slow time (pause = 0, hit-stop = tiny). The slowest active request wins,
    /// and releasing one never cancels another.
    /// </summary>
    public sealed class TimeScaleStack
    {
        readonly Dictionary<int, float> entries = new Dictionary<int, float>();
        int next = 1;

        public float Current
        {
            get
            {
                float s = 1f;
                foreach (var v in entries.Values) if (v < s) s = v;
                return s;
            }
        }

        public int Push(float scale)
        {
            int h = next++;
            entries[h] = scale;
            return h;
        }

        public void Pop(int handle) => entries.Remove(handle);
        public void Clear() => entries.Clear();
    }
}
