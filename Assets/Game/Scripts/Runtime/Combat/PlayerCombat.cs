using System.Collections.Generic;
using Sunny.Core;
using Sunny.Enemies;
using Sunny.Player;
using UnityEngine;

namespace Sunny.Combat
{
    /// <summary>Resolves touches with enemies and hazards (stomp, dash kill, damage) and the fire power-up.</summary>
    [RequireComponent(typeof(PlayerController), typeof(PlayerHealth))]
    public sealed class PlayerCombat : MonoBehaviour
    {
        [SerializeField] Fireball fireballPrefab;
        [SerializeField] float fireDuration = 10f;
        [SerializeField] int maxFireballs = 2;
        [SerializeField] float stompBounceBoost = 1.15f;

        PlayerController pc;
        PlayerHealth ph;
        float lastStompTime = -10f;
        float fireTimer;
        readonly List<Fireball> live = new List<Fireball>();

        public bool HasFire => fireTimer > 0f;
        public float FireTimeLeft => Mathf.Max(0f, fireTimer);
        public float FireDuration => fireDuration;

        void Awake()
        {
            pc = GetComponent<PlayerController>();
            ph = GetComponent<PlayerHealth>();
            pc.DashOverride = TryThrowFireball;
        }

        void Update()
        {
            if (fireTimer > 0f) fireTimer -= Time.deltaTime;
        }

        public void GiveFire() => fireTimer = fireDuration;
        public void ClearFire() => fireTimer = 0f;

        bool TryThrowFireball()
        {
            if (!HasFire || fireballPrefab == null) return false;
            live.RemoveAll(f => f == null);
            if (live.Count >= maxFireballs) return true;
            var pos = (Vector2)transform.position + new Vector2(pc.Facing * 0.7f, 0.75f);
            var fb = Instantiate(fireballPrefab, pos, Quaternion.identity);
            fb.Launch(pc.Facing);
            live.Add(fb);
            GameEvents.Raise(GameEvent.Fireball, pos);
            return true;
        }

        // Touches reported by the physics step are collected, then resolved together in the next
        // FixedUpdate so the outcome never depends on callback order.
        readonly List<ContactBatch.Contact> contacts = new List<ContactBatch.Contact>();
        readonly List<Component> sources = new List<Component>();
        const float StompGrace = 0.15f;

        void OnTriggerEnter2D(Collider2D other) => Record(other);
        void OnTriggerStay2D(Collider2D other) => Record(other);

        void Record(Collider2D other)
        {
            if (ph.IsDying || !enabled) return;
            var enemy = other.GetComponentInParent<Enemy>();
            if (enemy != null)
            {
                if (!enemy.Alive || sources.Contains(enemy)) return;
                sources.Add(enemy);
                contacts.Add(new ContactBatch.Contact
                {
                    isEnemy = true,
                    stompable = enemy.Stompable,
                    isStomp = StompRule.IsStomp(pc.Velocity.y, pc.Bounds.min.y, enemy.TopY, Time.fixedDeltaTime),
                });
                return;
            }
            var hazard = other.GetComponentInParent<Hazard>();
            if (hazard != null && !sources.Contains(hazard))
            {
                sources.Add(hazard);
                contacts.Add(new ContactBatch.Contact { isEnemy = false });
            }
        }

        void FixedUpdate()
        {
            if (contacts.Count == 0) return;
            if (!ph.IsDying)
            {
                var r = ContactBatch.Resolve(contacts, pc.IsDashing, Time.time - lastStompTime < StompGrace);
                Vector3 stompAt = transform.position;
                foreach (int i in r.kills)
                {
                    var e = sources[i] as Enemy;
                    if (e == null || !e.Alive) continue;
                    stompAt = e.transform.position;
                    e.Kill(r.bounce ? Vector2.down : new Vector2(pc.Facing, 0f));
                }
                if (r.bounce)
                {
                    lastStompTime = Time.time;
                    pc.Bounce(pc.Settings.stompBounce * stompBounceBoost);
                    GameEvents.Raise(GameEvent.Stomp, stompAt);
                }
                else if (r.damage)
                {
                    for (int i = 0; i < sources.Count; i++)
                    {
                        if (r.kills.Contains(i) || sources[i] == null) continue;
                        if (sources[i] is Hazard h)
                        {
                            if (ph.TakeHit(h.transform.position, h.damage) && h.destroyOnHit) Destroy(h.gameObject);
                        }
                        else ph.TakeHit(sources[i].transform.position, 1);
                        break;
                    }
                }
            }
            contacts.Clear();
            sources.Clear();
        }
    }
}
