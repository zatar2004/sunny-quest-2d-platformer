using System.Collections.Generic;
using NUnit.Framework;
using Sunny.Core;
using Sunny.Items;

namespace Sunny.Tests
{
    public class LevelStatsTests
    {
        [Test]
        public void Stats_CountsEachGemIdOnce()
        {
            var s = new LevelStats(10);
            Assert.IsTrue(s.CollectGem(5));
            Assert.IsFalse(s.CollectGem(5));
            Assert.AreEqual(1, s.Gems);
        }

        [TestCase(49, Trophy.None)]
        [TestCase(50, Trophy.Bronze)]
        [TestCase(79, Trophy.Bronze)]
        [TestCase(80, Trophy.Silver)]
        [TestCase(99, Trophy.Silver)]
        [TestCase(100, Trophy.Gold)]
        public void Trophy_Thresholds(int collected, Trophy expected)
        {
            var s = new LevelStats(100);
            for (int i = 0; i < collected; i++) s.CollectGem(i);
            Assert.AreEqual(expected, s.Trophy);
        }

        [Test]
        public void Stars_CountedOnce_AndOutOfRangeIgnored()
        {
            var s = new LevelStats(1);
            s.CollectStar(1);
            s.CollectStar(1);
            s.CollectStar(7);
            Assert.AreEqual(1, s.Stars);
            Assert.IsTrue(s.HasStar(1));
            Assert.AreEqual(0b010, s.StarMask);
        }
    }

    public class ProgressStoreTests
    {
        sealed class MemoryStore : IKeyValueStore
        {
            readonly Dictionary<string, string> d = new Dictionary<string, string>();
            public string GetString(string key, string fallback) => d.TryGetValue(key, out var v) ? v : fallback;
            public void SetString(string key, string value) => d[key] = value;
            public void Save() { }
        }

        [Test]
        public void Progress_KeepsBestResult()
        {
            var p = new ProgressStore(new MemoryStore());
            p.Submit("level01", Trophy.Gold, 0b011, 100);
            p.Submit("level01", Trophy.Bronze, 0b100, 50);
            var r = p.Get("level01");
            Assert.AreEqual(Trophy.Gold, r.trophy);
            Assert.AreEqual(0b111, r.starMask);
            Assert.AreEqual(100, r.bestGems);
            Assert.IsTrue(r.completed);
        }

        [Test]
        public void Progress_RoundTripsThroughStore()
        {
            var store = new MemoryStore();
            new ProgressStore(store).Submit("level01", Trophy.Silver, 0b001, 80);
            var r = new ProgressStore(store).Get("level01");
            Assert.AreEqual(Trophy.Silver, r.trophy);
            Assert.AreEqual(80, r.bestGems);
        }

        [Test]
        public void Progress_UnknownLevelIsEmpty_AndTotalStarsSumsLevels()
        {
            var p = new ProgressStore(new MemoryStore());
            Assert.IsFalse(p.Get("nope").completed);
            p.Submit("a", Trophy.None, 0b101, 1);
            p.Submit("b", Trophy.None, 0b001, 1);
            Assert.AreEqual(3, p.TotalStars);
        }
    }
}
