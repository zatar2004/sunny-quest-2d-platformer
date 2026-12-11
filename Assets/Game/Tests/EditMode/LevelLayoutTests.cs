using System;
using System.Linq;
using NUnit.Framework;
using Sunny.Level;

namespace Sunny.Tests
{
    public class LevelLayoutTests
    {
        [Test]
        public void Parse_ReadsSizeAndFlipsY()
        {
            var l = LevelLayout.Parse("....\n.P..\n####=");
            Assert.AreEqual(5, l.Width);
            Assert.AreEqual(3, l.Height);
            Assert.IsTrue(l.IsSolid(0, 0));
            Assert.IsFalse(l.IsSolid(0, 2));
            Assert.IsTrue(l.IsOneWay(4, 0));
            Assert.IsFalse(l.IsSolid(4, 0));
            var p = l.Spawns.Single(s => s.Kind == 'P');
            Assert.AreEqual(1, p.X);
            Assert.AreEqual(1, p.Y);
        }

        [Test]
        public void Parse_AssignsUniqueIdsPerSpawn()
        {
            var l = LevelLayout.Parse("GGG\nP.G\n###");
            var gems = l.Spawns.Where(s => s.Kind == 'G').ToList();
            Assert.AreEqual(4, gems.Count);
            Assert.AreEqual(l.Spawns.Count, l.Spawns.Select(s => s.Id).Distinct().Count());
        }

        [Test]
        public void Parse_IgnoresCommentLinesAndCarriageReturns()
        {
            var l = LevelLayout.Parse("; comment\r\nP.\r\n##\r\n");
            Assert.AreEqual(2, l.Height);
            Assert.IsTrue(l.IsSolid(1, 0));
        }

        [Test]
        public void Parse_RejectsMissingPlayerStart() =>
            Assert.Throws<FormatException>(() => LevelLayout.Parse("...\n###"));

        [Test]
        public void Parse_RejectsTwoPlayerStarts() =>
            Assert.Throws<FormatException>(() => LevelLayout.Parse("P.P\n###"));

        [Test]
        public void OutOfRangeCellsAreNotSolid()
        {
            var l = LevelLayout.Parse("P\n#");
            Assert.IsFalse(l.IsSolid(-1, 0));
            Assert.IsFalse(l.IsSolid(0, 5));
        }

        [Test]
        public void KillPlane_BelowLevel_TriggersRespawn()
        {
            var b = new LevelBounds(0f, 100f, 0f);
            Assert.IsTrue(b.IsBelow(-2.1f));
            Assert.IsFalse(b.IsBelow(-1.9f));
        }
    }

    public class AutoTileTests
    {
        // Arguments: is the neighbour solid? (up, down, left, right)
        [Test] public void Surface_IsTop() => Assert.AreEqual(TileSlot.Top, AutoTile.Pick(false, true, true, true));
        [Test] public void Inside_IsFill() => Assert.AreEqual(TileSlot.Fill, AutoTile.Pick(true, true, true, true));
        [Test] public void LeftEdgeOfSurface_IsTopLeft() => Assert.AreEqual(TileSlot.TopLeft, AutoTile.Pick(false, true, false, true));
        [Test] public void RightWall_IsRight() => Assert.AreEqual(TileSlot.Right, AutoTile.Pick(true, true, true, false));
        [Test] public void UndersideCorner_IsBottomRight() => Assert.AreEqual(TileSlot.BottomRight, AutoTile.Pick(true, false, true, false));
        [Test] public void IsolatedColumnTop_UsesTop() => Assert.AreEqual(TileSlot.Top, AutoTile.Pick(false, true, false, false));
        [Test] public void ThinLedge_UsesTopRow() => Assert.AreEqual(TileSlot.TopLeft, AutoTile.Pick(false, false, false, true));
    }
}
