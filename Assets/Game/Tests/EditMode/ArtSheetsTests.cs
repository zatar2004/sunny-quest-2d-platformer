using System.Linq;
using NUnit.Framework;
using Sunny.EditorTools;
using UnityEditor;
using UnityEngine;

namespace Sunny.Tests
{
    public class ArtSheetsTests
    {
        [OneTimeSetUp]
        public void ImportArt() => ArtImporter.ApplyAll();

        [Test]
        public void EveryTextureDividesByItsFrameSize()
        {
            Assert.IsNotEmpty(ArtSheets.All);
            foreach (var spec in ArtSheets.All)
            {
                var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(spec.AssetPath);
                Assert.IsNotNull(tex, spec.AssetPath);
                if (spec.IsSingle) continue;
                Assert.AreEqual(0, tex.width % spec.FrameW, $"{spec.AssetPath} width {tex.width} / {spec.FrameW}");
                Assert.AreEqual(0, tex.height % spec.FrameH, $"{spec.AssetPath} height {tex.height} / {spec.FrameH}");
            }
        }

        [Test]
        public void Foxy_SlicesAreNamedByGridIndex_WithBottomCenterPivot()
        {
            var sprites = AssetDatabase.LoadAllAssetsAtPath(ArtSheets.Foxy).OfType<Sprite>().ToDictionary(s => s.name);
            Assert.IsTrue(sprites.ContainsKey("foxy_0"), "idle frame 0");
            Assert.IsTrue(sprites.ContainsKey("foxy_6"), "run frame 0 (row 1)");
            Assert.IsTrue(sprites.ContainsKey("foxy_54"), "roll frame 0 (row 9)");
            Assert.IsFalse(sprites.ContainsKey("foxy_4"), "empty cell is not sliced");
            var run0 = sprites["foxy_6"];
            Assert.AreEqual(new Rect(0, 384 - 64, 33, 32), run0.rect);
            Assert.AreEqual(16f, run0.pixelsPerUnit);
            Assert.AreEqual(0f, run0.pivot.y, 0.01f);
        }

        [Test]
        public void Textures_UsePointFilterAndNoCompression()
        {
            foreach (var spec in ArtSheets.All)
            {
                var imp = (TextureImporter)AssetImporter.GetAtPath(spec.AssetPath);
                Assert.AreEqual(FilterMode.Point, imp.filterMode, spec.AssetPath);
                Assert.AreEqual(TextureImporterCompression.Uncompressed, imp.textureCompression, spec.AssetPath);
                Assert.AreEqual(16f, imp.spritePixelsPerUnit, spec.AssetPath);
            }
        }
    }
}
