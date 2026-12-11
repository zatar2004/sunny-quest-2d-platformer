using System.Collections;
using Sunny.Core;
using Sunny.FX;
using Sunny.Player;
using UnityEngine;

namespace Sunny.Items
{
    /// <summary>A solid crate. Dash into it, land on it hard, or burn it, and it bursts into gems.</summary>
    public sealed class Crate : MonoBehaviour
    {
        public int baseId;
        [SerializeField] int gemCount = 5;
        [SerializeField] Collectible gemPrefab;
        [SerializeField] Animation.SpriteClip breakFx;

        bool broken;

        public int GemCount => gemCount;

        // The sensor reaches a little above the solid crate, so a falling player enters it while still
        // falling; landing on the solid top would zero the speed before a Stay callback could see it.
        void OnTriggerEnter2D(Collider2D other) => Check(other);
        void OnTriggerStay2D(Collider2D other) => Check(other);

        void Check(Collider2D other)
        {
            if (broken || !other.CompareTag("Player")) return;
            var pc = other.GetComponent<PlayerController>();
            if (pc == null) return;
            bool slam = pc.Velocity.y < -6f && pc.Bounds.min.y > transform.position.y + 1.6f;
            if (pc.IsDashing || slam)
            {
                if (slam) pc.Bounce(pc.Settings.stompBounce * 0.8f);
                Break();
            }
        }

        public void Break()
        {
            if (broken) return;
            broken = true;
            Vector3 c = transform.position + Vector3.up * 0.5f;
            FxSpawner.Play(breakFx, c, 22, false, 1.4f);
            GameEvents.Raise(GameEvent.CrateBroken, c);
            for (int i = 0; i < gemCount; i++)
            {
                var gem = Instantiate(gemPrefab, c, Quaternion.identity, transform.parent);
                gem.id = baseId + i;
                float t = gemCount == 1 ? 0.5f : i / (float)(gemCount - 1);
                var target = c + new Vector3(Mathf.Lerp(-1.6f, 1.6f, t), 1.2f + Mathf.Sin(t * Mathf.PI) * 1.2f, 0f);
                gem.StartCoroutine(Pop(gem.transform, c, target));
            }
            gameObject.SetActive(false);
        }

        static IEnumerator Pop(Transform gem, Vector3 from, Vector3 to)
        {
            var col = gem.GetComponent<Collider2D>();
            if (col != null) col.enabled = false;
            for (float t = 0f; t < 1f; t += Time.deltaTime / 0.35f)
            {
                gem.position = Vector3.LerpUnclamped(from, to, 1f - (1f - t) * (1f - t)) + Vector3.up * Mathf.Sin(t * Mathf.PI) * 0.6f;
                yield return null;
            }
            gem.position = to;
            if (col != null) col.enabled = true;
        }
    }
}
