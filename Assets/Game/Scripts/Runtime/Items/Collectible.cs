using Sunny.Animation;
using Sunny.Core;
using Sunny.FX;
using UnityEngine;

namespace Sunny.Items
{
    public enum ItemKind { Gem, Cherry, Star, Fire }

    /// <summary>A pickup. The visual bobs; gems are pulled toward the player when close.</summary>
    public sealed class Collectible : MonoBehaviour
    {
        public ItemKind kind;
        public int id;
        public int starIndex;
        [SerializeField] Transform visual;
        [SerializeField] SpriteClip pickupFx;
        [SerializeField] float bobAmplitude = 0.1f;
        [SerializeField] float magnetRange = 1.8f;

        bool taken;
        float phase;
        float magnetSpeed;
        Transform player;

        void Start()
        {
            phase = (transform.position.x * 0.7f + transform.position.y * 0.3f) % (Mathf.PI * 2f);
            var go = GameObject.FindWithTag("Player");
            if (go != null) player = go.transform;
        }

        void Update()
        {
            if (taken) return;
            if (visual != null)
                visual.localPosition = new Vector3(0f, Mathf.Sin(Time.time * 3f + phase) * bobAmplitude, 0f);
            if (kind == ItemKind.Gem && player != null)
            {
                Vector3 target = player.position + Vector3.up * 0.7f;
                if ((target - transform.position).sqrMagnitude < magnetRange * magnetRange)
                {
                    magnetSpeed = Mathf.Min(magnetSpeed + 60f * Time.deltaTime, 18f);
                    transform.position = Vector3.MoveTowards(transform.position, target, magnetSpeed * Time.deltaTime);
                }
            }
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (taken || !other.CompareTag("Player")) return;
            Collect();
        }

        public void Collect()
        {
            taken = true;
            var session = GameSession.Instance;
            Vector3 at = transform.position;
            if (session != null)
            {
                switch (kind)
                {
                    case ItemKind.Gem: session.CollectGem(id, at); break;
                    case ItemKind.Cherry: session.CollectCherry(at); break;
                    case ItemKind.Star: session.CollectStar(starIndex, at); break;
                    case ItemKind.Fire: session.CollectFire(at); break;
                }
            }
            FxSpawner.Play(pickupFx, at, 22, false, kind == ItemKind.Gem ? 0.75f : 1.2f);
            gameObject.SetActive(false);
        }
    }
}
