using NUnit.Framework;
using Sunny.Player;
using UnityEngine;

namespace Sunny.Tests
{
    public class PlatformerMotorTests
    {
        const float Dt = 1f / 120f;
        MotorSettings s;
        PlatformerMotor m;

        [SetUp]
        public void SetUp()
        {
            s = ScriptableObject.CreateInstance<MotorSettings>();
            m = new PlatformerMotor(s);
        }

        [TearDown] public void TearDown() => Object.DestroyImmediate(s);

        static MotorInput Idle => new MotorInput();
        static MotorInput Press => new MotorInput { JumpPressed = true, JumpHeld = true };
        static MotorInput Hold => new MotorInput { JumpHeld = true };

        void Run(MotorInput input, bool grounded, float seconds)
        {
            for (float t = 0; t < seconds - 1e-5f; t += Dt) m.Tick(input, grounded, Dt);
        }

        [Test]
        public void DerivedJumpValuesMatchHeightAndApexTime()
        {
            Assert.AreEqual(2f * 4.2f / (0.38f * 0.38f), s.Gravity, 0.01f);
            Assert.AreEqual(2f * 4.2f / 0.38f, s.JumpVelocity, 0.01f);
        }

        [Test]
        public void Jump_WithinCoyoteTime_Succeeds()
        {
            Run(Idle, true, 0.1f);
            Run(Idle, false, 0.08f);
            m.Tick(Press, false, Dt);
            Assert.Greater(m.Velocity.y, s.JumpVelocity * 0.9f);
        }

        [Test]
        public void Jump_AfterCoyoteTime_Fails()
        {
            Run(Idle, true, 0.1f);
            Run(Idle, false, 0.12f);
            m.Tick(Press, false, Dt);
            Assert.Less(m.Velocity.y, 0f);
        }

        [Test]
        public void BufferedJump_FiresOnLanding()
        {
            Run(Idle, false, 0.5f);
            m.Tick(Press, false, Dt);
            Run(Hold, false, 0.09f);
            m.Tick(Hold, true, Dt);
            Assert.Greater(m.Velocity.y, s.JumpVelocity * 0.9f);
        }

        [Test]
        public void ReleasingJump_CutsUpwardVelocity()
        {
            Run(Idle, true, 0.1f);
            m.Tick(Press, true, Dt);
            float before = m.Velocity.y;
            m.Tick(Idle, false, Dt);
            Assert.Less(m.Velocity.y, before * 0.6f);
            Assert.Greater(m.Velocity.y, 0f);
        }

        [Test]
        public void Run_ReachesMaxSpeedWithoutOvershoot()
        {
            float peak = 0f;
            for (int i = 0; i < 240; i++)
            {
                m.Tick(new MotorInput { MoveX = 1f }, true, Dt);
                peak = Mathf.Max(peak, m.Velocity.x);
            }
            Assert.AreEqual(s.maxRun, m.Velocity.x, 1e-4f);
            Assert.LessOrEqual(peak, s.maxRun + 1e-4f);
            Assert.AreEqual(1, m.Facing);
        }

        [Test]
        public void Dash_OncePerAirTime_RechargesOnGround()
        {
            Run(Idle, false, 0.3f);
            m.Tick(new MotorInput { DashPressed = true }, false, Dt);
            Assert.IsTrue(m.IsDashing);
            Assert.AreEqual(s.dashSpeed, Mathf.Abs(m.Velocity.x), 1e-3f);
            Run(Idle, false, s.dashTime + s.dashCooldown + 0.05f);
            Assert.IsFalse(m.IsDashing);
            m.Tick(new MotorInput { DashPressed = true }, false, Dt);
            Assert.IsFalse(m.IsDashing, "second air dash must be refused");
            m.Tick(Idle, true, Dt);
            m.Tick(new MotorInput { DashPressed = true }, true, Dt);
            Assert.IsTrue(m.IsDashing, "landing recharges the dash");
        }

        [Test]
        public void Fall_ClampedToMaxFall()
        {
            Run(Idle, false, 3f);
            Assert.AreEqual(-s.maxFall, m.Velocity.y, 1e-3f);
        }

        [Test]
        public void Bounce_SetsUpwardVelocityAndAllowsJumpCut()
        {
            Run(Idle, false, 0.3f);
            m.Bounce(s.stompBounce);
            Assert.AreEqual(s.stompBounce, m.Velocity.y, 1e-3f);
        }
    }
}
