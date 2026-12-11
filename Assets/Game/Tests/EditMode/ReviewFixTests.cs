using System.Collections.Generic;
using NUnit.Framework;
using Sunny.Combat;
using Sunny.Input;
using UnityEditor;
using UnityEngine;

namespace Sunny.Tests
{
    /// <summary>Tests for the findings of the final code review.</summary>
    public class ReviewFixTests
    {
        const float Dt = 1f / 60f;

        // Critical #1: at full fall speed one physics step can sink the feet ~0.37 units into the enemy.
        [Test]
        public void Stomp_AtTopFallSpeed_CountsEvenWhenFeetSankOneStep()
        {
            Assert.IsTrue(StompRule.IsStomp(-22f, 2.0f - 0.36f, 2.0f, Dt));
            Assert.IsTrue(StompRule.IsStomp(-22f, 2.0f - 0.6f, 2.0f, Dt), "two steps of sinking");
        }

        [Test]
        public void Stomp_StillRejectsSideAndRisingContacts()
        {
            Assert.IsFalse(StompRule.IsStomp(-22f, 2.0f - 1.2f, 2.0f, Dt), "deep side contact while falling");
            Assert.IsFalse(StompRule.IsStomp(-2f, 2.0f - 0.5f, 2.0f, Dt), "slow fall past the side");
            Assert.IsFalse(StompRule.IsStomp(6f, 2.0f, 2.0f, Dt), "rising");
        }

        // Important #1: contacts in one physics step are resolved together.
        static ContactBatch.Contact Enemy(bool stomp, bool stompable = true) => new ContactBatch.Contact { isEnemy = true, isStomp = stomp, stompable = stompable };
        static ContactBatch.Contact Hazard() => new ContactBatch.Contact { isEnemy = false };

        [Test]
        public void StompAndSideHitInSameStep_OneBounce_NoDamage_OrderIndependent()
        {
            foreach (var order in new[] { new[] { Enemy(false), Enemy(true) }, new[] { Enemy(true), Enemy(false) } })
            {
                var r = ContactBatch.Resolve(new List<ContactBatch.Contact>(order), false, false);
                Assert.IsTrue(r.bounce);
                Assert.IsFalse(r.damage);
                Assert.AreEqual(1, r.kills.Count);
                Assert.IsTrue(order[r.kills[0]].isStomp);
            }
        }

        [Test]
        public void TwoStompsInOneStep_KillBoth_BounceOnce()
        {
            var r = ContactBatch.Resolve(new List<ContactBatch.Contact> { Enemy(true), Enemy(true) }, false, false);
            Assert.IsTrue(r.bounce);
            CollectionAssert.AreEquivalent(new[] { 0, 1 }, r.kills);
        }

        [Test]
        public void HazardOnStompStep_DoesNotHurt()
        {
            var r = ContactBatch.Resolve(new List<ContactBatch.Contact> { Hazard(), Enemy(true) }, false, false);
            Assert.IsFalse(r.damage);
        }

        [Test]
        public void SpikyEnemy_CannotBeStomped_ButDashKillsIt()
        {
            var stomped = ContactBatch.Resolve(new List<ContactBatch.Contact> { Enemy(true, false) }, false, false);
            Assert.IsTrue(stomped.damage);
            Assert.IsEmpty(stomped.kills);
            var dashed = ContactBatch.Resolve(new List<ContactBatch.Contact> { Enemy(false, false) }, true, false);
            Assert.IsFalse(dashed.damage);
            Assert.AreEqual(1, dashed.kills.Count);
        }

        [Test]
        public void DuringStompGrace_NonStompContactsAreHarmless_AndKillNothing()
        {
            var r = ContactBatch.Resolve(new List<ContactBatch.Contact> { Enemy(false), Enemy(false, false), Hazard() }, false, true);
            Assert.IsFalse(r.damage);
            Assert.IsEmpty(r.kills);
            Assert.IsFalse(r.bounce);
        }

        [Test]
        public void PlainSideHit_DamagesOnce()
        {
            var r = ContactBatch.Resolve(new List<ContactBatch.Contact> { Enemy(false), Enemy(false), Hazard() }, false, false);
            Assert.IsTrue(r.damage);
            Assert.IsEmpty(r.kills);
        }

        // Important #2: a short invulnerability after respawning.
        [Test]
        public void Refill_GivesRespawnGrace()
        {
            var h = new Health(3, 1f);
            h.TryDamage(3, 0f);
            h.Refill(10f, 1.5f);
            Assert.IsFalse(h.TryDamage(1, 11f));
            Assert.IsTrue(h.TryDamage(1, 11.6f));
        }

        // Cherry: only report healing that happened.
        [Test]
        public void Heal_ReportsWhetherAHeartWasRestored()
        {
            var h = new Health(3, 0f);
            Assert.IsFalse(h.Heal(1));
            h.TryDamage(1, 0f);
            Assert.IsTrue(h.Heal(1));
        }

        // Important #3: the 60 Hz physics step must be saved in the project, not only in memory.
        [Test]
        public void FixedTimestep_IsSavedAs60Hz()
        {
            var tm = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TimeManager.asset")[0]);
            // Unity 6 stores the step as a rational: count / (numerator / denominator).
            long count = tm.FindProperty("Fixed Timestep.m_Count").longValue;
            long num = tm.FindProperty("Fixed Timestep.m_Rate.m_Numerator").longValue;
            long den = tm.FindProperty("Fixed Timestep.m_Rate.m_Denominator").longValue;
            Assert.AreEqual(1.0 / 60.0, count / ((double)num / den), 1e-6);
        }

        // Flyers are moved by transform; physics interpolation on them fights that and stutters.
        [TestCase("Eagle")]
        [TestCase("Bee")]
        [TestCase("Bat")]
        [TestCase("PiranhaSeed")]
        public void TransformDrivenEnemies_HaveNoInterpolation(string prefab)
        {
            var go = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game/Prefabs/" + prefab + ".prefab");
            Assert.AreEqual(RigidbodyInterpolation2D.None, go.GetComponent<Rigidbody2D>().interpolation);
        }

        // Simulated input must never survive into the next play session (domain reload is off).
        [Test]
        public void SimulatedInput_ResetsOnPlayStart()
        {
            GameInput.Simulated = true;
            GameInput.ResetStatics();
            Assert.IsFalse(GameInput.Simulated);
        }
    }
}
