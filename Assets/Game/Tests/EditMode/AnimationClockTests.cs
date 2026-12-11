using NUnit.Framework;
using Sunny.Animation;

namespace Sunny.Tests
{
    public class AnimationClockTests
    {
        [Test] public void FirstFrameAtZero() => Assert.AreEqual(0, AnimationClock.FrameAt(0f, 10f, 4, true));
        [Test] public void AdvancesWithTime() => Assert.AreEqual(2, AnimationClock.FrameAt(0.25f, 10f, 4, true));
        [Test] public void LoopWrapsAround() => Assert.AreEqual(0, AnimationClock.FrameAt(0.45f, 10f, 4, true));
        [Test] public void OneShotClampsToLastFrame() => Assert.AreEqual(3, AnimationClock.FrameAt(1f, 10f, 4, false));
        [Test] public void OneShotIsFinishedAfterLastFrameDuration()
        {
            Assert.IsFalse(AnimationClock.IsFinished(0.39f, 10f, 4, false));
            Assert.IsTrue(AnimationClock.IsFinished(0.40f, 10f, 4, false));
            Assert.IsFalse(AnimationClock.IsFinished(5f, 10f, 4, true));
        }
        [Test] public void EmptyClipReturnsZero() => Assert.AreEqual(0, AnimationClock.FrameAt(1f, 10f, 0, true));
    }
}
