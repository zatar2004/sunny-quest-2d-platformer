using Sunny.Animation;
using Sunny.Core;
using Sunny.FX;
using UnityEngine;

namespace Sunny.Enemies
{
    /// <summary>
    /// Base for every enemy. The root (Enemy layer) carries the body collider; a child "Hitbox"
    /// (Hazard layer, trigger) is what the player touches.
    /// </summary>
    public abstract class Enemy : MonoBehaviour
    {
        [SerializeField] protected SpriteAnimator visual;
        [SerializeField] protected Collider2D hitbox;
        [SerializeField] SpriteClip deathFx;
        [SerializeField] bool stompable = true;
        [Tooltip("Sunny Land sheets mostly face left")]
        [SerializeField] bool spriteFacesLeft = true;

        static Transform player;

        public bool Alive { get; private set; } = true;
        public bool Stompable => stompable;
        public float TopY => hitbox != null ? hitbox.bounds.max.y : transform.position.y + 1f;
        protected Vector3 Center => hitbox != null ? hitbox.bounds.center : transform.position;

        protected static Transform Player
        {
            get
            {
                if (player == null)
                {
                    var go = GameObject.FindWithTag("Player");
                    if (go != null) player = go.transform;
                }
                return player;
            }
        }

        /// <summary>Flip so the sprite looks toward dir (+1 right, -1 left).</summary>
        protected void Face(int dir)
        {
            if (dir == 0) return;
            float sx = spriteFacesLeft ? -dir : dir;
            var s = transform.localScale;
            transform.localScale = new Vector3(Mathf.Abs(s.x) * sx, s.y, s.z);
        }

        public virtual void Kill(Vector2 hitDir)
        {
            if (!Alive) return;
            Alive = false;
            FxSpawner.Play(deathFx, Center, 22);
            GameEvents.Raise(GameEvent.EnemyKilled, Center);
            gameObject.SetActive(false);
        }
    }
}
