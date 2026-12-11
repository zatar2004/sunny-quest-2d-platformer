using Sunny.Animation;
using Sunny.Core;
using Sunny.Enemies;
using Sunny.FX;
using UnityEngine;

namespace Sunny.Combat
{
    /// <summary>Foxy's fire power-up projectile: flies straight, kills the first enemy it touches.</summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class Fireball : MonoBehaviour
    {
        [SerializeField] float speed = 15f;
        [SerializeField] float lifetime = 1.1f;
        [SerializeField] SpriteClip hitFx;

        Rigidbody2D rb;
        bool done;

        public void Launch(int dir)
        {
            rb = GetComponent<Rigidbody2D>();
            rb.linearVelocity = new Vector2(dir * speed, 0f);
            transform.localScale = new Vector3(dir, 1f, 1f);
            Destroy(gameObject, lifetime);
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (done) return;
            var enemy = other.GetComponentInParent<Enemy>();
            if (enemy != null && enemy.Alive)
            {
                enemy.Kill(rb.linearVelocity.normalized);
                Hit();
                return;
            }
            var crate = other.GetComponentInParent<Items.Crate>();
            if (crate != null) { crate.Break(); Hit(); return; }
            if (other.gameObject.layer == Layers.Id(Layers.Ground)) Hit();
        }

        void Hit()
        {
            done = true;
            FxSpawner.Play(hitFx, transform.position, 21);
            GameEvents.Raise(GameEvent.FireballHit, transform.position);
            Destroy(gameObject);
        }
    }
}
