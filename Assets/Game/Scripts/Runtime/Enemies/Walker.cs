using Sunny.Core;
using UnityEngine;

namespace Sunny.Enemies
{
    /// <summary>Patrols back and forth, turning at walls and ledges (opossum).</summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class Walker : Enemy
    {
        [SerializeField] float speed = 2.5f;
        [SerializeField] Collider2D body;

        Rigidbody2D rb;
        int dir = -1;

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.freezeRotation = true;
        }

        void FixedUpdate()
        {
            var b = body.bounds;
            bool grounded = Physics2D.Raycast(new Vector2(b.center.x, b.min.y + 0.05f), Vector2.down, 0.15f, Layers.SolidMask);
            if (grounded)
            {
                bool wall = Physics2D.Raycast(new Vector2(b.center.x, b.min.y + 0.3f), Vector2.right * dir, b.extents.x + 0.1f, Layers.GroundMask);
                bool ground = Physics2D.Raycast(new Vector2(b.center.x + dir * (b.extents.x + 0.15f), b.min.y + 0.1f), Vector2.down, 0.6f, Layers.SolidMask);
                dir = PatrolLogic.NextDir(dir, wall, ground);
            }
            rb.linearVelocity = new Vector2(grounded ? dir * speed : rb.linearVelocity.x, rb.linearVelocity.y);
            Face(dir);
        }
    }
}
