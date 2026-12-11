using System;
using Sunny.Core;
using Sunny.Level;
using Sunny.Player;
using UnityEngine;

namespace Sunny.Combat
{
    [RequireComponent(typeof(PlayerController))]
    public sealed class PlayerHealth : MonoBehaviour
    {
        [SerializeField] int maxHearts = 3;
        [SerializeField] float invulnSeconds = 1f;
        [SerializeField] float respawnGrace = 1.5f;
        [SerializeField] SpriteRenderer visual;

        PlayerController pc;
        bool dying;
        float flashTimer;

        public Health Health { get; private set; }
        public bool IsDying => dying;
        public event Action Died;

        void Awake()
        {
            pc = GetComponent<PlayerController>();
            Health = new Health(maxHearts, invulnSeconds);
        }

        void Update()
        {
            if (visual != null)
            {
                flashTimer -= Time.unscaledDeltaTime;
                visual.color = flashTimer > 0f ? new Color(1f, 0.45f, 0.45f) : Color.white;
                bool blink = !dying && Health.IsInvulnerable(Time.time) && !Health.Locked;
                visual.enabled = !blink || Mathf.Repeat(Time.time * 16f, 1f) > 0.45f;
            }
            var info = LevelInfo.Current;
            if (!dying && info != null && info.Bounds.IsBelow(transform.position.y)) Kill();
        }

        /// <summary>Damage from an enemy or hazard at <paramref name="from"/>. Returns true if it landed.</summary>
        public bool TakeHit(Vector2 from, int damage = 1)
        {
            if (dying || !Health.TryDamage(damage, Time.time)) return false;
            GameEvents.Raise(GameEvent.PlayerHurt, transform.position);
            flashTimer = 0.12f;
            if (Health.IsDead) Die();
            else pc.Knockback(from, 0.45f);
            return true;
        }

        /// <summary>Instant death (falling out of the level).</summary>
        public void Kill()
        {
            if (dying || Health.Locked) return;
            Die();
        }

        void Die()
        {
            dying = true;
            pc.SetFrozen(true);
            GameEvents.Raise(GameEvent.PlayerDied, transform.position);
            Died?.Invoke();
        }

        public void Revive()
        {
            dying = false;
            Health.Refill(Time.time, respawnGrace);
            pc.SetFrozen(false);
            if (visual != null) visual.enabled = true;
        }
    }
}
