using Sunny.Animation;
using Sunny.Core;
using Sunny.FX;
using UnityEngine;

namespace Sunny.Level
{
    /// <summary>The level's exit door: it opens and the level is complete.</summary>
    public sealed class Goal : MonoBehaviour
    {
        [SerializeField] SpriteRenderer door;
        [SerializeField] Sprite openSprite;
        [SerializeField] SpriteClip celebrateFx;

        bool reached;

        void OnTriggerEnter2D(Collider2D other)
        {
            if (reached || !other.CompareTag("Player")) return;
            reached = true;
            if (door != null && openSprite != null) door.sprite = openSprite;
            FxSpawner.Play(celebrateFx, transform.position + Vector3.up * 1.2f, 22, false, 2f);
            GameSession.Instance?.CompleteLevel();
        }
    }
}
