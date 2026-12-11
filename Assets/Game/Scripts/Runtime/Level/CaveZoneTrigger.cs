using UnityEngine;

namespace Sunny.Level
{
    /// <summary>Tells <see cref="Ambience"/> when the player is inside a cave.</summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class CaveZoneTrigger : MonoBehaviour
    {
        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player")) Ambience.Instance?.EnterCave();
        }

        void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player")) Ambience.Instance?.ExitCave();
        }
    }
}
