using Sunny.Animation;
using Sunny.Core;
using UnityEngine;

namespace Sunny.Enemies
{
    /// <summary>Waits, then hops toward the player (frog).</summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class Hopper : Enemy
    {
        [SerializeField] float interval = 1.6f;
        [SerializeField] float range = 9f;
        [SerializeField] Vector2 hop = new Vector2(4.5f, 13f);
        [SerializeField] Collider2D body;
        [SerializeField] SpriteClip idle, jump, fall;
        [Tooltip("Hitbox while sitting vs. while leaping (the leap pose is much taller)")]
        [SerializeField] Vector2 sitSize = new Vector2(1.15f, 0.95f), sitOffset = new Vector2(0f, 0.5f);
        [SerializeField] Vector2 leapSize = new Vector2(1.2f, 1.6f), leapOffset = new Vector2(0f, 0.85f);

        Rigidbody2D rb;
        float timer;
        int dir = -1;

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.freezeRotation = true;
            timer = interval;
        }

        void FixedUpdate()
        {
            var b = body.bounds;
            bool grounded = rb.linearVelocity.y <= 0.05f &&
                Physics2D.Raycast(new Vector2(b.center.x, b.min.y + 0.05f), Vector2.down, 0.15f, Layers.SolidMask);
            if (grounded)
            {
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
                timer -= Time.fixedDeltaTime;
                var p = Player;
                if (p != null) dir = p.position.x >= transform.position.x ? 1 : -1;
                Face(dir);
                if (timer <= 0f && p != null && Mathf.Abs(p.position.x - transform.position.x) < range)
                {
                    rb.linearVelocity = new Vector2(dir * hop.x, hop.y);
                    timer = interval;
                }
            }
            if (visual != null)
                visual.Play(grounded ? idle : rb.linearVelocity.y > 0f ? jump : fall);
            if (hitbox is BoxCollider2D box)
            {
                box.size = grounded ? sitSize : leapSize;
                box.offset = grounded ? sitOffset : leapOffset;
            }
        }
    }
}
