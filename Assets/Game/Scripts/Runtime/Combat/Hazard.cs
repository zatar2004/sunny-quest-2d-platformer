using UnityEngine;

namespace Sunny.Combat
{
    /// <summary>Hurts the player on touch (spikes, enemy projectiles).</summary>
    public sealed class Hazard : MonoBehaviour
    {
        public int damage = 1;
        public bool destroyOnHit;
    }
}
