using Sunny.Animation;
using Sunny.Core;
using Sunny.FX;
using UnityEngine;

namespace Sunny.Level
{
    /// <summary>A lever: touching it flips it up and makes it the respawn point.</summary>
    public sealed class Checkpoint : MonoBehaviour
    {
        [SerializeField] SpriteRenderer lever;
        [SerializeField] Sprite activeSprite;
        [SerializeField] SpriteClip activateFx;

        bool active;

        void OnTriggerEnter2D(Collider2D other)
        {
            if (active || !other.CompareTag("Player")) return;
            active = true;
            if (lever != null && activeSprite != null) lever.sprite = activeSprite;
            FxSpawner.Play(activateFx, transform.position + Vector3.up * 0.8f, 22, false, 1.5f);
            GameSession.Instance?.SetCheckpoint(transform.position);
        }
    }
}
