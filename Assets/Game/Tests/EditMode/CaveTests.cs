using System.Linq;
using NUnit.Framework;
using Sunny.Level;

namespace Sunny.Tests
{
    public class CaveTests
    {
        [Test]
        public void CaveBackCells_AreNeitherSolidNorSpawns()
        {
            var l = LevelLayout.Parse("#####\n#~~~#\nP~G~#\n#####");
            Assert.IsTrue(l.IsCaveBack(1, 2));
            Assert.IsFalse(l.IsSolid(1, 2));
            Assert.IsFalse(l.Spawns.Any(s => s.Kind == '~'));
        }

        [Test]
        public void SpawnsInsideACave_AreCaveCells()
        {
            // A gem inside the cave sits on cave background too.
            var l = LevelLayout.Parse("#####\n#~~~#\nP~G~#\n#####");
            Assert.IsTrue(l.IsCaveBack(2, 1), "spawn cell enclosed by cave back is cave");
        }

        [Test]
        public void CaveZones_GroupContiguousColumns()
        {
            var l = LevelLayout.Parse("P.~~..~\n#######");
            var zones = CaveZones.Find(l);
            Assert.AreEqual(2, zones.Count);
            Assert.AreEqual(2, zones[0].MinX);
            Assert.AreEqual(3, zones[0].MaxX);
            Assert.AreEqual(6, zones[1].MinX);
        }
    }
}
