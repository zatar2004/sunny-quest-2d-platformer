using Sunny.Animation;
using Sunny.Core;
using UnityEngine;

namespace Sunny.Enemies
{
    /// <summary>Harmless wildlife: idles, wanders a little, and runs (or hops) away from the player.</summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class Critter : MonoBehaviour
    {
        [SerializeField] SpriteAnimator visual;
        [SerializeField] SpriteClip idle, move;
        [SerializeField] Collider2D body;
        [SerializeField] bool hops;
        [SerializeField] bool spriteFacesLeft;
        [SerializeField] float wanderSpeed = 1.5f;
        [SerializeField] float fleeSpeed = 6.5f;
        [SerializeField] float fleeRange = 3.5f;

        Rigidbody2D rb;
        Transform player;
        float timer;
        int dir = 1;
        bool moving;
        bool fleeing;
        float hopTimer;

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.freezeRotation = true;
            timer = Random.Range(0.5f, 2.5f);
            var go = GameObject.FindWithTag("Player");
            if (go != null) player = go.transform;
        }

        void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;
            var b = body.bounds;
            bool grounded = Physics2D.Raycast(new Vector2(b.center.x, b.min.y + 0.05f), Vector2.down, 0.15f, Layers.SolidMask);

            if (player != null)
            {
                float dx = transform.position.x - player.position.x;
                if (Mathf.Abs(dx) < fleeRange && Mathf.Abs(transform.position.y - player.position.y) < 2.5f)
                {
                    fleeing = true;
                    moving = true;
                    dir = dx >= 0f ? 1 : -1;
                    timer = 1.2f;
                }
            }

            timer -= dt;
            if (timer <= 0f)
            {
                fleeing = false;
                moving = !moving;
                if (moving) dir = Random.value < 0.5f ? -1 : 1;
                timer = moving ? Random.Range(0.8f, 1.8f) : Random.Range(1.5f, 3.5f);
            }

            if (grounded && moving)
            {
                bool wall = Physics2D.Raycast(new Vector2(b.center.x, b.min.y + 0.3f), Vector2.right * dir, b.extents.x + 0.15f, Layers.GroundMask);
                bool ground = Physics2D.Raycast(new Vector2(b.center.x + dir * (b.extents.x + 0.2f), b.min.y + 0.1f), Vector2.down, 0.8f, Layers.SolidMask);
                if (wall || !ground)
                {
                    if (fleeing) { moving = false; timer = 0.6f; }
                    else dir = -dir;
                }
            }

            float speed = moving ? (fleeing ? fleeSpeed : wanderSpeed) : 0f;
            if (hops)
            {
                hopTimer -= dt;
                if (grounded && moving && hopTimer <= 0f)
                {
                    rb.linearVelocity = new Vector2(dir * speed, fleeing ? 8f : 5f);
                    hopTimer = fleeing ? 0.3f : 0.6f;
                }
                else if (grounded && !moving) rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            }
            else if (grounded)
            {
                rb.linearVelocity = new Vector2(dir * speed, rb.linearVelocity.y);
            }

            var s = transform.localScale;
            transform.localScale = new Vector3(Mathf.Abs(s.x) * (spriteFacesLeft ? -dir : dir), s.y, s.z);
            if (visual != null) visual.Play(moving && (!hops || !grounded || Mathf.Abs(rb.linearVelocity.x) > 0.1f) ? move : idle);
        }
    }
}
