using NUnit.Framework;
using Sunny.EditorTools;

namespace Sunny.Tests
{
    public class ClipBuilderTests
    {
        [Test]
        public void EveryCatalogClipHasItsFrames()
        {
            ClipBuilder.BuildAll();
            foreach (var spec in ClipCatalog.All)
            {
                var clip = ClipBuilder.Load(spec.Name);
                Assert.IsNotNull(clip, spec.Name);
                Assert.Greater(clip.Count, 0, spec.Name);
                Assert.LessOrEqual(clip.Count, spec.Count, spec.Name);
            }
            Assert.AreEqual(6, ClipBuilder.Load("foxy-run").Count);
            Assert.AreEqual("foxy_54", ClipBuilder.Load("foxy-roll").frames[0].name);
        }
    }
}
