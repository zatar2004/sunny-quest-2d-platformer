using System;
using UnityEngine;

namespace Sunny.Combat
{
    /// <summary>Hit points with post-hit invulnerability. Time is passed in so the rules stay testable.</summary>
    public sealed class Health
    {
        readonly float invulnSeconds;
        float lastHit = float.NegativeInfinity;

        public Health(int max, float invulnSeconds)
        {
            Max = Mathf.Max(1, max);
            Current = Max;
            this.invulnSeconds = invulnSeconds;
        }

        public event Action<int> Changed;
        public int Current { get; private set; }
        public int Max { get; }
        public bool IsDead => Current <= 0;
        /// <summary>When true (level finished, respawning) no damage is taken.</summary>
        public bool Locked { get; set; }

        public bool IsInvulnerable(float now) => now < lastHit + invulnSeconds;

        public bool TryDamage(int amount, float now)
        {
            if (Locked || IsDead || amount <= 0 || IsInvulnerable(now)) return false;
            lastHit = now;
            Current = Mathf.Max(0, Current - amount);
            Changed?.Invoke(Current);
            return true;
        }

        public bool Heal(int n)
        {
            if (IsDead || n <= 0) return false;
            int before = Current;
            Current = Mathf.Min(Max, Current + n);
            if (Current == before) return false;
            Changed?.Invoke(Current);
            return true;
        }

        /// <summary>Full health plus <paramref name="grace"/> seconds of invulnerability (used on respawn).</summary>
        public void Refill(float now, float grace)
        {
            Current = Max;
            lastHit = now + grace - invulnSeconds;
            Changed?.Invoke(Current);
        }

        public void Refill()
        {
            Current = Max;
            lastHit = float.NegativeInfinity;
            Changed?.Invoke(Current);
        }
    }
}
