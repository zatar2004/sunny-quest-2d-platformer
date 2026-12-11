using System.Linq;
using NUnit.Framework;
using Sunny.Level;
using UnityEngine;

namespace Sunny.Tests
{
    public class SlopeTests
    {
        [Test]
        public void Parse_ReadsSlopeCellsAsTerrainNotSpawns()
        {
            var l = LevelLayout.Parse(string.Join("\n", ".../\\..", ".{}..[]P", "########"));
            Assert.AreEqual(SlopeKind.SteepUp, l.SlopeAt(3, 2));
            Assert.AreEqual(SlopeKind.SteepDown, l.SlopeAt(4, 2));
            Assert.AreEqual(SlopeKind.GentleUpLow, l.SlopeAt(1, 1));
            Assert.AreEqual(SlopeKind.GentleUpHigh, l.SlopeAt(2, 1));
            Assert.AreEqual(SlopeKind.GentleDownHigh, l.SlopeAt(5, 1));
            Assert.AreEqual(SlopeKind.GentleDownLow, l.SlopeAt(6, 1));
            Assert.AreEqual(SlopeKind.None, l.SlopeAt(0, 1));
            Assert.IsFalse(l.Spawns.Any(s => "/{}[]".IndexOf(s.Kind) >= 0 || s.Kind == '\\'));
            Assert.IsFalse(l.IsSolid(3, 2));
        }

        [Test]
        public void SteepUp_IsTriangleRisingToTheRight()
        {
            var pts = SlopeShapes.Outline(SlopeKind.SteepUp);
            CollectionAssert.AreEquivalent(new[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(1, 1) }, pts);
        }

        [Test]
        public void GentlePairsMeetAtHalfHeight()
        {
            Assert.AreEqual(0.5f, SlopeShapes.SurfaceY(SlopeKind.GentleUpLow, 1f), 1e-5f);
            Assert.AreEqual(0.5f, SlopeShapes.SurfaceY(SlopeKind.GentleUpHigh, 0f), 1e-5f);
            Assert.AreEqual(1f, SlopeShapes.SurfaceY(SlopeKind.GentleUpHigh, 1f), 1e-5f);
            Assert.AreEqual(1f, SlopeShapes.SurfaceY(SlopeKind.GentleDownHigh, 0f), 1e-5f);
            Assert.AreEqual(0.5f, SlopeShapes.SurfaceY(SlopeKind.GentleDownLow, 0f), 1e-5f);
            Assert.AreEqual(0f, SlopeShapes.SurfaceY(SlopeKind.SteepDown, 1f), 1e-5f);
        }

        [Test]
        public void SlopeVelocity_FollowsSurfaceAtSameHorizontalSpeed()
        {
            var n = new Vector2(-1f, 1f).normalized; // 45° rising to the right
            var v = SlopeShapes.AlongSurface(9f, n);
            Assert.AreEqual(9f, v.x, 1e-4f);
            Assert.AreEqual(9f, v.y, 1e-4f);
            Assert.AreEqual(new Vector2(4f, 0f), SlopeShapes.AlongSurface(4f, Vector2.up));
        }
    }
}
