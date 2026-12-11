using System.Collections.Generic;
using Sunny.Core;

namespace Sunny.Items
{
    /// <summary>What the player has picked up in the current level.</summary>
    public sealed class LevelStats
    {
        public const int StarCount = 3;
        readonly HashSet<int> gemIds = new HashSet<int>();

        public LevelStats(int totalGems) => TotalGems = totalGems;

        public int TotalGems { get; }
        public int Gems => gemIds.Count;
        public int StarMask { get; private set; }
        public int Stars
        {
            get
            {
                int n = 0;
                for (int i = 0; i < StarCount; i++) if (HasStar(i)) n++;
                return n;
            }
        }
        public float GemRatio => TotalGems <= 0 ? 1f : (float)Gems / TotalGems;

        public Trophy Trophy
        {
            get
            {
                if (Gems >= TotalGems) return Trophy.Gold;
                float r = GemRatio;
                if (r >= 0.8f) return Trophy.Silver;
                if (r >= 0.5f) return Trophy.Bronze;
                return Trophy.None;
            }
        }

        public bool CollectGem(int id) => gemIds.Add(id);

        public void CollectStar(int index)
        {
            if (index < 0 || index >= StarCount) return;
            StarMask |= 1 << index;
        }

        public bool HasStar(int index) => index >= 0 && index < StarCount && (StarMask & (1 << index)) != 0;
    }
}
