using System;
using Sunny.Animation;
using Sunny.Core;
using Sunny.Input;
using Sunny.Level;
using UnityEngine;

namespace Sunny.Player
{
    /// <summary>Feeds input to <see cref="PlatformerMotor"/>, applies it to the Rigidbody2D and drives Foxy's visuals.</summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(CapsuleCollider2D))]
    public sealed class PlayerController : MonoBehaviour
    {
        [SerializeField] MotorSettings settings;
        [SerializeField] SpriteAnimator visual;
        [Header("Clips")]
        [SerializeField] SpriteClip idle;
        [SerializeField] SpriteClip run;
        [SerializeField] SpriteClip jump;
        [SerializeField] SpriteClip fall;
        [SerializeField] SpriteClip roll;
        [SerializeField] SpriteClip climb;
        [SerializeField] SpriteClip crouch;
        [SerializeField] SpriteClip hurt;
        [SerializeField] SpriteClip victory;

        Rigidbody2D rb;
        CapsuleCollider2D col;
        PlatformerMotor motor;
        Ladder ladder;
        bool climbing;
        bool frozen;
        bool celebrating;
        float hurtTimer;
        float dropTimer;
        Collider2D droppingThrough;
        // Input latched in Update, consumed in FixedUpdate.
        bool jumpLatch, dashLatch;
        Vector3 visualScale = Vector3.one;
        Vector2 groundNormal = Vector2.up;
        // Short window after leaving the ground on purpose (jump, bounce, knockback) where we never re-ground or snap.
        float airGrace;

        public PlatformerMotor Motor => motor;
        public bool Grounded { get; private set; }
        public bool IsDashing => motor != null && motor.IsDashing;
        public int Facing => motor != null ? motor.Facing : 1;
        public Vector2 Velocity => rb != null ? rb.linearVelocity : Vector2.zero;
        public Bounds Bounds => col.bounds;
        public MotorSettings Settings => settings;

        /// <summary>If set and it returns true, the dash button was used for something else (fireball).</summary>
        public Func<bool> DashOverride;

        public event Action Jumped;
        public event Action<float> Landed;
        public event Action Dashed;

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            col = GetComponent<CapsuleCollider2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            motor = new PlatformerMotor(settings);
            motor.Jumped += () =>
            {
                airGrace = 0.12f;
                visualScale = new Vector3(0.75f, 1.3f, 1f);
                Jumped?.Invoke();
                Core.GameEvents.Raise(Core.GameEvent.Jump, transform.position);
            };
            motor.Dashed += () =>
            {
                visualScale = new Vector3(1.3f, 0.8f, 1f);
                Dashed?.Invoke();
                Core.GameEvents.Raise(Core.GameEvent.Dash, transform.position);
            };
        }

        void Update()
        {
            // While paused, menu presses must not turn into a jump after resuming.
            if (frozen || Time.timeScale < 0.01f) return;
            if (GameInput.JumpPressed) jumpLatch = true;
            if (GameInput.DashPressed && (DashOverride == null || !DashOverride())) dashLatch = true;
            UpdateVisual();
        }

        void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;
            if (frozen) { rb.linearVelocity = new Vector2(0f, Mathf.Min(rb.linearVelocity.y, 0f)); return; }
            hurtTimer -= dt;
            airGrace -= dt;
            UpdateDropThrough(dt);

            Vector2 move = GameInput.Move;
            float preVy = rb.linearVelocity.y;
            motor.SetVelocity(rb.linearVelocity);
            bool wasGrounded = Grounded;
            Grounded = CheckGrounded(false);
            // Stay glued to the ground over hill crests and down slopes instead of hopping off.
            if (!Grounded && wasGrounded && airGrace <= 0f && !climbing) Grounded = CheckGrounded(true);

            if (TryClimb(move, dt)) { ConsumeLatches(); return; }

            bool crouching = Grounded && move.y < -0.5f && !motor.IsDashing;
            if (crouching && jumpLatch && StandingOnOneWay(out var platform))
            {
                DropThrough(platform);
                jumpLatch = false;
            }

            var input = new MotorInput
            {
                MoveX = crouching || hurtTimer > 0.25f ? 0f : move.x,
                JumpPressed = jumpLatch,
                JumpHeld = GameInput.JumpHeld,
                DashPressed = dashLatch && hurtTimer <= 0f,
            };
            ConsumeLatches();
            var v = motor.Tick(input, Grounded, dt);
            if (Grounded && airGrace <= 0f && groundNormal.y < 0.999f) v = SlopeShapes.AlongSurface(v.x, groundNormal);
            rb.linearVelocity = v;

            if (!wasGrounded && Grounded && preVy < -4f)
            {
                float k = Mathf.InverseLerp(4f, settings.maxFall, -preVy);
                visualScale = new Vector3(1f + 0.35f * k, 1f - 0.3f * k, 1f);
                Landed?.Invoke(-preVy);
                Core.GameEvents.Raise(Core.GameEvent.Land, transform.position);
            }
        }

        void ConsumeLatches() { jumpLatch = false; dashLatch = false; }

        /// <summary>
        /// Circle-casts under the feet. Records the ground normal (for slopes). With <paramref name="snap"/>,
        /// looks further down and pulls the body onto the ground it finds.
        /// </summary>
        bool CheckGrounded(bool snap)
        {
            groundNormal = Vector2.up;
            if (airGrace > 0f) return false;
            var b = col.bounds;
            float r = b.extents.x * 0.9f;
            var origin = new Vector2(b.center.x, b.min.y + r + 0.02f);
            float dist = snap ? 0.45f : 0.1f;
            var hits = Physics2D.CircleCastAll(origin, r, Vector2.down, dist, Layers.SolidMask);
            int oneWayLayer = Layers.Id(Layers.OneWay);
            foreach (var h in hits)
            {
                if (h.collider == droppingThrough || h.collider.isTrigger) continue;
                if (h.normal.y <= 0.5f) continue;
                if (h.collider.gameObject.layer == oneWayLayer)
                {
                    // Only land on a one-way platform from above, never while passing up through it.
                    if (h.distance <= 0f || rb.linearVelocity.y > 0.1f || h.point.y > b.min.y + 0.05f) continue;
                }
                if (snap && h.distance > 0.03f) rb.position += Vector2.down * (h.distance - 0.02f);
                groundNormal = h.normal;
                return true;
            }
            return false;
        }

        bool StandingOnOneWay(out Collider2D platform)
        {
            platform = null;
            var b = col.bounds;
            var hit = Physics2D.BoxCast(new Vector2(b.center.x, b.min.y + 0.03f), new Vector2(b.size.x * 0.8f, 0.05f), 0f, Vector2.down, 0.1f, LayerMask.GetMask(Layers.OneWay));
            if (hit.collider == null) return false;
            platform = hit.collider;
            // Only drop if nothing solid is also under us.
            var solid = Physics2D.BoxCast(new Vector2(b.center.x, b.min.y + 0.03f), new Vector2(b.size.x * 0.8f, 0.05f), 0f, Vector2.down, 0.1f, Layers.GroundMask);
            return solid.collider == null;
        }

        void DropThrough(Collider2D platform)
        {
            droppingThrough = platform;
            dropTimer = 0.3f;
            Physics2D.IgnoreCollision(col, platform, true);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, -3f);
        }

        void UpdateDropThrough(float dt)
        {
            if (droppingThrough == null) return;
            dropTimer -= dt;
            if (dropTimer <= 0f)
            {
                Physics2D.IgnoreCollision(col, droppingThrough, false);
                droppingThrough = null;
            }
        }

        bool TryClimb(Vector2 move, float dt)
        {
            if (ladder == null) { climbing = false; return false; }
            float feet = col.bounds.min.y;
            var lb = ladder.Bounds;
            if (!climbing)
            {
                bool wantUp = move.y > 0.5f && feet < lb.max.y - 0.3f;
                bool wantDown = move.y < -0.5f && feet > lb.min.y + 0.1f;
                if (!wantUp && !wantDown) return false;
                climbing = true;
                if (wantDown && StandingOnOneWay(out var top)) DropThrough(top);
            }
            if (move.y > 0f && feet > lb.max.y - 0.05f)
            {
                // Reached the top: pop up onto the ledge.
                climbing = false;
                motor.Reset();
                airGrace = 0.12f;
                rb.linearVelocity = new Vector2(0f, 4f);
                return true;
            }
            if (jumpLatch)
            {
                climbing = false;
                motor.Reset();
                airGrace = 0.12f;
                motor.Bounce(settings.JumpVelocity * 0.75f);
                rb.linearVelocity = new Vector2(move.x * settings.maxRun, motor.Velocity.y);
                return true;
            }
            float x = Mathf.MoveTowards(rb.position.x, ladder.CenterX, 12f * dt);
            rb.position = new Vector2(x, rb.position.y);
            float vy = move.y * settings.climbSpeed;
            rb.linearVelocity = new Vector2(0f, vy);
            if (Grounded && move.y < 0f) climbing = false;
            return true;
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            var l = other.GetComponent<Ladder>();
            if (l != null) ladder = l;
        }

        void OnTriggerExit2D(Collider2D other)
        {
            var l = other.GetComponent<Ladder>();
            if (l != null && l == ladder) { ladder = null; climbing = false; }
        }

        void UpdateVisual()
        {
            if (visual == null) return;
            visualScale = Vector3.Lerp(visualScale, Vector3.one, 1f - Mathf.Exp(-14f * Time.deltaTime));
            var t = visual.transform;
            t.localScale = new Vector3(visualScale.x * (motor.Facing < 0 ? -1f : 1f), visualScale.y, 1f);

            if (celebrating) { visual.Play(victory); return; }
            if (hurtTimer > 0f) { visual.Play(hurt); return; }
            if (climbing)
            {
                visual.Play(climb);
                visual.Speed = Mathf.Abs(rb.linearVelocity.y) > 0.1f ? 1f : 0f;
                return;
            }
            visual.Speed = 1f;
            if (motor.IsDashing) { visual.Play(roll); return; }
            if (!Grounded) { visual.Play(rb.linearVelocity.y > 0.5f ? jump : fall); return; }
            if (GameInput.Move.y < -0.5f) { visual.Play(crouch); return; }
            if (Mathf.Abs(rb.linearVelocity.x) > 0.6f)
            {
                visual.Play(run);
                visual.Speed = Mathf.Lerp(0.6f, 1.1f, Mathf.Abs(rb.linearVelocity.x) / settings.maxRun);
                return;
            }
            visual.Play(idle);
        }

        /// <summary>Knock the player back after taking a hit.</summary>
        public void Knockback(Vector2 from, float seconds)
        {
            hurtTimer = seconds;
            airGrace = 0.12f;
            climbing = false;
            motor.CancelDash();
            float dir = Mathf.Sign(transform.position.x - from.x);
            if (dir == 0f) dir = -motor.Facing;
            rb.linearVelocity = new Vector2(dir * 7f, 9f);
            motor.SetVelocity(rb.linearVelocity);
        }

        public void Bounce(float vy)
        {
            airGrace = 0.12f;
            motor.Bounce(vy);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, vy);
            visualScale = new Vector3(0.8f, 1.25f, 1f);
        }

        public void Teleport(Vector2 position)
        {
            rb.position = position;
            transform.position = position;
            rb.linearVelocity = Vector2.zero;
            motor.Reset();
            climbing = false;
            hurtTimer = 0f;
        }

        public void SetFrozen(bool value)
        {
            frozen = value;
            if (frozen) { motor.CancelDash(); ConsumeLatches(); }
        }

        public void Celebrate()
        {
            celebrating = true;
            SetFrozen(true);
            if (visual != null) visual.Play(victory, true);
        }
    }
}
