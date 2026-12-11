using UnityEngine;

namespace Sunny.Level
{
    /// <summary>Scene-level facts written by the level builder.</summary>
    public sealed class LevelInfo : MonoBehaviour
    {
        public string levelId = "level01";
        public string displayName = "Sunny Meadow";
        public int width;
        public int height;
        public int totalGems;
        public string nextScene = "Title";

        public LevelBounds Bounds => new LevelBounds(0f, width, 0f);
        public static LevelInfo Current { get; private set; }

        void Awake() => Current = this;
        void OnDestroy() { if (Current == this) Current = null; }
    }
}
