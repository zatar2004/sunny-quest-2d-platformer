using Sunny.Core;
using UnityEngine;

namespace Sunny.Enemies
{
    /// <summary>A seed spat by a plant. Hurts the player (via its Hazard component), breaks on walls.</summary>
    public sealed class EnemyProjectile : MonoBehaviour
    {
        [SerializeField] float speed = 7f;
        [SerializeField] float lifetime = 3f;

        Vector2 velocity;

        public void Launch(Vector2 dir)
        {
            velocity = dir.normalized * speed;
            Destroy(gameObject, lifetime);
        }

        void Update()
        {
            transform.position += (Vector3)(velocity * Time.deltaTime);
            if (Physics2D.OverlapPoint(transform.position, Layers.GroundMask)) Destroy(gameObject);
        }
    }
}
