using UnityEngine;

namespace Sunny.Animation
{
    /// <summary>Pure frame math for flipbook animation.</summary>
    public static class AnimationClock
    {
        public static int FrameAt(float elapsed, float fps, int count, bool loop)
        {
            if (count <= 0 || fps <= 0f) return 0;
            int raw = Mathf.FloorToInt(elapsed * fps + 1e-4f);
            if (raw < 0) raw = 0;
            return loop ? raw % count : Mathf.Min(raw, count - 1);
        }

        public static bool IsFinished(float elapsed, float fps, int count, bool loop)
        {
            if (loop) return false;
            if (count <= 0 || fps <= 0f) return true;
            return elapsed * fps + 1e-4f >= count;
        }
    }
}
