using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Sunny.Core
{
    public enum Trophy { None, Bronze, Silver, Gold }

    [System.Serializable]
    public sealed class LevelRecord
    {
        public bool completed;
        public Trophy trophy;
        public int starMask;
        public int bestGems;
    }

    /// <summary>Best result per level (trophy, stars found, gems), kept in a key-value store as JSON.</summary>
    public sealed class ProgressStore
    {
        const string Prefix = "sunny.progress.";
        const string IndexKey = "sunny.progress.index";
        readonly IKeyValueStore store;

        public ProgressStore(IKeyValueStore store) => this.store = store;

        public LevelRecord Get(string levelId)
        {
            string json = store.GetString(Prefix + levelId, "");
            if (string.IsNullOrEmpty(json)) return new LevelRecord();
            return JsonUtility.FromJson<LevelRecord>(json) ?? new LevelRecord();
        }

        public void Submit(string levelId, Trophy trophy, int starMask, int gems)
        {
            var r = Get(levelId);
            r.completed = true;
            if (trophy > r.trophy) r.trophy = trophy;
            r.starMask |= starMask;
            if (gems > r.bestGems) r.bestGems = gems;
            store.SetString(Prefix + levelId, JsonUtility.ToJson(r));
            var ids = Ids();
            if (!ids.Contains(levelId))
            {
                ids.Add(levelId);
                store.SetString(IndexKey, string.Join(",", ids));
            }
            store.Save();
        }

        public int TotalStars => Ids().Sum(id => CountBits(Get(id).starMask));

        List<string> Ids() => store.GetString(IndexKey, "").Split(',').Where(s => s.Length > 0).ToList();

        static int CountBits(int v)
        {
            int n = 0;
            while (v != 0) { n += v & 1; v >>= 1; }
            return n;
        }
    }
}
