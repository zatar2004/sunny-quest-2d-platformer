using NUnit.Framework;
using Sunny.Combat;
using Sunny.Enemies;

namespace Sunny.Tests
{
    public class CombatTests
    {
        [Test]
        public void Health_InvulnerableAfterHit()
        {
            var h = new Health(3, 1f);
            Assert.IsTrue(h.TryDamage(1, 0f));
            Assert.AreEqual(2, h.Current);
            Assert.IsFalse(h.TryDamage(1, 0.5f));
            Assert.AreEqual(2, h.Current);
            Assert.IsTrue(h.TryDamage(1, 1.01f));
            Assert.AreEqual(1, h.Current);
        }

        [Test]
        public void Health_HealClampsToMax()
        {
            var h = new Health(3, 1f);
            h.TryDamage(2, 0f);
            h.Heal(5);
            Assert.AreEqual(3, h.Current);
        }

        [Test]
        public void Health_IgnoresDamage_WhenLocked()
        {
            var h = new Health(3, 1f) { Locked = true };
            Assert.IsFalse(h.TryDamage(1, 0f));
            Assert.AreEqual(3, h.Current);
        }

        [Test]
        public void Health_DiesAtZero_AndRefillRevives()
        {
            var h = new Health(3, 0f);
            h.TryDamage(1, 0f); h.TryDamage(1, 1f); h.TryDamage(1, 2f);
            Assert.IsTrue(h.IsDead);
            Assert.IsFalse(h.TryDamage(1, 3f));
            h.Refill();
            Assert.IsFalse(h.IsDead);
            Assert.AreEqual(3, h.Current);
        }

        [Test]
        public void Health_ChangedEventReportsCurrent()
        {
            var h = new Health(3, 0f);
            int seen = -1;
            h.Changed += v => seen = v;
            h.TryDamage(1, 0f);
            Assert.AreEqual(2, seen);
        }

        [Test]
        public void Stomp_OnlyWhenFallingFromAbove()
        {
            Assert.IsTrue(StompRule.IsStomp(-5f, 2.0f, 2.1f), "falling onto the head");
            Assert.IsFalse(StompRule.IsStomp(5f, 2.0f, 2.1f), "rising into it");
            Assert.IsFalse(StompRule.IsStomp(-5f, 1.0f, 2.1f), "falling past its side");
        }

        [Test]
        public void Stomp_TakesPriorityOverContactDamage()
        {
            Assert.AreEqual(ContactResult.Stomp, ContactResolver.Resolve(true, false, false));
            Assert.AreEqual(ContactResult.Stomp, ContactResolver.Resolve(true, true, false));
        }

        [Test]
        public void RecentStomp_KillsSecondEnemyWithoutBounceOrHurt()
        {
            Assert.AreEqual(ContactResult.KillNoBounce, ContactResolver.Resolve(false, false, true));
        }

        [Test]
        public void Dash_KillsOnContact_OtherwiseHurts()
        {
            Assert.AreEqual(ContactResult.Kill, ContactResolver.Resolve(false, true, false));
            Assert.AreEqual(ContactResult.Hurt, ContactResolver.Resolve(false, false, false));
        }
    }

    public class PatrolLogicTests
    {
        [Test]
        public void Patrol_TurnsAtWallOrLedge()
        {
            Assert.AreEqual(-1, PatrolLogic.NextDir(1, true, true));
            Assert.AreEqual(-1, PatrolLogic.NextDir(1, false, false));
            Assert.AreEqual(1, PatrolLogic.NextDir(-1, false, false));
            Assert.AreEqual(1, PatrolLogic.NextDir(1, false, true));
        }
    }
}
