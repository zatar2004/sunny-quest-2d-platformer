using NUnit.Framework;
using Sunny.Audio;
using Sunny.EditorTools;
using Sunny.UI;
using UnityEngine;

namespace Sunny.Tests
{
    public class PixelFontTests
    {
        [Test] public void Measure_TwoWideGlyphs_HasOneColumnGap() => Assert.AreEqual(11, PixelFont.Measure("AB"));
        [Test] public void Measure_IsCaseInsensitive() => Assert.AreEqual(PixelFont.Measure("HELLO"), PixelFont.Measure("hello"));
        [Test] public void Measure_Empty_IsZero() => Assert.AreEqual(0, PixelFont.Measure(""));
        [Test] public void Measure_NarrowGlyphs() => Assert.AreEqual(3 + 1 + 1, PixelFont.Measure("1!"));
        [Test] public void EveryDigitAndLetterHasAGlyph()
        {
            foreach (char c in "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!?.,:-+/x%()'<>")
                Assert.IsTrue(PixelFont.Has(c), $"missing glyph '{c}'");
        }

        [Test]
        public void Render_AddsOutlineAndShadow()
        {
            var tex = PixelFont.Render("AB", Color.white, Color.white, new Color(0, 0, 0, 1), true);
            Assert.AreEqual(11 + 2, tex.width - 1);
            Assert.AreEqual(PixelFont.Height + 2 + 1, tex.height);
            Object.DestroyImmediate(tex);
        }
    }

    public class UiScaleTests
    {
        [TestCase(1920, 1080, 5)]
        [TestCase(1366, 768, 3)]
        [TestCase(1280, 720, 3)]
        [TestCase(800, 600, 2)]
        [TestCase(300, 200, 1)]
        [TestCase(3840, 2160, 10)]
        public void IntegerScaleFitsReferenceResolution(int w, int h, int expected) =>
            Assert.AreEqual(expected, PixelScale.For(w, h, 384, 216));
    }

    public class FormatTests
    {
        [Test] public void Time_MinutesAndPaddedSeconds() => Assert.AreEqual("2:05", Format.Time(125.4f));
        [Test] public void Time_UnderAMinute() => Assert.AreEqual("0:09", Format.Time(9.9f));
        [Test] public void Count_PadsWithZeros() => Assert.AreEqual("042", Format.Count(42, 3));
    }

    public class SfxSynthTests
    {
        [Test]
        public void Generate_ProducesNonSilentClip_OfExpectedLength()
        {
            foreach (SfxId id in System.Enum.GetValues(typeof(SfxId)))
            {
                var samples = SfxSynth.Generate(id, 22050);
                Assert.Greater(samples.Length, 22050 / 50, id.ToString());
                Assert.Less(samples.Length, 22050 * 3, id.ToString());
                float peak = 0f;
                foreach (var s in samples) peak = Mathf.Max(peak, Mathf.Abs(s));
                Assert.Greater(peak, 0.1f, id.ToString());
                Assert.LessOrEqual(peak, 1f, id.ToString());
            }
        }
    }
}

namespace Sunny.Tests
{
    public class PixelFontBoldTests
    {
        [Test]
        public void Bold_AddsOneColumnPerGlyph()
        {
            var normal = Sunny.UI.PixelFont.Render("AB C", UnityEngine.Color.white, UnityEngine.Color.white, UnityEngine.Color.black, false, false);
            var bold = Sunny.UI.PixelFont.Render("AB C", UnityEngine.Color.white, UnityEngine.Color.white, UnityEngine.Color.black, false, true);
            NUnit.Framework.Assert.AreEqual(normal.width + 3, bold.width);
            UnityEngine.Object.DestroyImmediate(normal);
            UnityEngine.Object.DestroyImmediate(bold);
        }
    }
}
