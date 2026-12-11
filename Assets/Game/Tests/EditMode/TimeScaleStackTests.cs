using NUnit.Framework;
using Sunny.Core;

namespace Sunny.Tests
{
    public class TimeScaleStackTests
    {
        [Test]
        public void EmptyStackIsNormalSpeed() => Assert.AreEqual(1f, new TimeScaleStack().Current);

        [Test]
        public void TimeScaleStack_RestoresAfterPauseAndHitStop()
        {
            var s = new TimeScaleStack();
            int pause = s.Push(0f);
            int hit = s.Push(0.05f);
            Assert.AreEqual(0f, s.Current);
            s.Pop(hit);
            Assert.AreEqual(0f, s.Current);
            s.Pop(pause);
            Assert.AreEqual(1f, s.Current);
        }

        [Test]
        public void SlowestEntryWins_RegardlessOfOrder()
        {
            var s = new TimeScaleStack();
            int a = s.Push(0.5f);
            int b = s.Push(0.2f);
            s.Pop(b);
            Assert.AreEqual(0.5f, s.Current);
            s.Pop(a);
            s.Pop(a); // double pop is harmless
            Assert.AreEqual(1f, s.Current);
        }
    }
}
