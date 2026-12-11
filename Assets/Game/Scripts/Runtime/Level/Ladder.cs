using UnityEngine;

namespace Sunny.Level
{
    /// <summary>Trigger area the player can climb.</summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class Ladder : MonoBehaviour
    {
        public float CenterX => transform.position.x;
        public Bounds Bounds => GetComponent<BoxCollider2D>().bounds;
    }
}
