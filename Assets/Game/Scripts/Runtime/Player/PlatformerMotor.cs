using System;
using UnityEngine;

namespace Sunny.Player
{
    public struct MotorInput
    {
        public float MoveX;
        public bool JumpPressed;
        public bool JumpHeld;
        public bool DashPressed;
    }

    /// <summary>
    /// Engine-free platformer movement: acceleration, variable jump, coyote time, jump buffer, dash.
    /// The caller reports whether the body is grounded; the motor returns the velocity to apply.
    /// </summary>
    public sealed class PlatformerMotor
    {
        readonly MotorSettings s;
        Vector2 velocity;
        float coyoteTimer;
        float bufferTimer;
        float dashTimer;
        float dashCooldownTimer;
        int dashDir = 1;
        int airDashesLeft;
        bool canCutJump;
        bool wasGrounded;

        public PlatformerMotor(MotorSettings settings)
        {
            s = settings;
            Reset();
        }

        public event Action Jumped;
        public event Action Landed;
        public event Action Dashed;

        public Vector2 Velocity => velocity;
        public int Facing { get; private set; } = 1;
        public bool IsDashing => dashTimer > 0f;
        public bool IsGrounded => wasGrounded;

        public void Reset()
        {
            velocity = Vector2.zero;
            coyoteTimer = bufferTimer = dashTimer = dashCooldownTimer = 0f;
            airDashesLeft = s.airDashes;
            canCutJump = false;
            wasGrounded = false;
        }

        public void SetVelocity(Vector2 v) => velocity = v;

        /// <summary>Launch upward (stomp, spring). Holding jump keeps the full bounce, releasing cuts it.</summary>
        public void Bounce(float vy)
        {
            velocity.y = vy;
            dashTimer = 0f;
            canCutJump = true;
            coyoteTimer = 0f;
            airDashesLeft = s.airDashes;
        }

        public void CancelDash() => dashTimer = 0f;

        public Vector2 Tick(MotorInput input, bool grounded, float dt)
        {
            if (grounded)
            {
                coyoteTimer = s.coyote;
                airDashesLeft = s.airDashes;
                if (!wasGrounded && velocity.y <= 0f) Landed?.Invoke();
            }
            else
            {
                coyoteTimer -= dt;
            }
            wasGrounded = grounded;

            bufferTimer = input.JumpPressed ? s.jumpBuffer : bufferTimer - dt;
            dashCooldownTimer -= dt;

            if (Mathf.Abs(input.MoveX) > 0.01f) Facing = input.MoveX > 0f ? 1 : -1;

            if (input.DashPressed && dashCooldownTimer <= 0f && (grounded || airDashesLeft > 0))
            {
                dashTimer = s.dashTime;
                dashCooldownTimer = s.dashTime + s.dashCooldown;
                dashDir = Facing;
                if (!grounded) airDashesLeft--;
                Dashed?.Invoke();
            }

            bool jumped = false;
            if (bufferTimer > 0f && coyoteTimer > 0f)
            {
                bool fromDash = IsDashing;
                dashTimer = 0f;
                velocity.y = s.JumpVelocity;
                if (fromDash) velocity.x = dashDir * Mathf.Max(Mathf.Abs(velocity.x), s.maxRun * 1.15f);
                bufferTimer = 0f;
                coyoteTimer = 0f;
                canCutJump = true;
                jumped = true;
                Jumped?.Invoke();
            }

            if (IsDashing)
            {
                dashTimer -= dt;
                velocity = new Vector2(dashDir * s.dashSpeed, 0f);
                if (!IsDashing) velocity.x = dashDir * s.maxRun;
                return velocity;
            }

            float target = input.MoveX * s.maxRun;
            float accel = grounded
                ? (Mathf.Abs(target) > 0.01f ? s.groundAccel : s.groundDecel)
                : s.airAccel;
            if (Mathf.Abs(velocity.x) > s.maxRun && Mathf.Sign(target) == Mathf.Sign(velocity.x) && !grounded)
                accel *= 0.25f; // keep dash-jump momentum in the air
            velocity.x = Mathf.MoveTowards(velocity.x, target, accel * dt);

            if (canCutJump && !input.JumpHeld && velocity.y > 0f)
            {
                velocity.y *= s.jumpCutMul;
                canCutJump = false;
            }
            if (velocity.y <= 0f) canCutJump = false;

            if (grounded && !jumped && velocity.y <= 0f)
            {
                velocity.y = 0f;
            }
            else
            {
                float g = s.Gravity * (velocity.y < 0f ? s.fallGravityMul : 1f);
                velocity.y = Mathf.Max(velocity.y - g * dt, -s.maxFall);
            }
            return velocity;
        }
    }
}
