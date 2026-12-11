using UnityEngine;

namespace Sunny.Player
{
    [CreateAssetMenu(menuName = "Sunny/Motor Settings")]
    public sealed class MotorSettings : ScriptableObject
    {
        public float maxRun = 9f;
        public float groundAccel = 90f;
        public float groundDecel = 110f;
        public float airAccel = 60f;
        public float jumpHeight = 4.2f;
        public float timeToApex = 0.38f;
        public float fallGravityMul = 1.6f;
        public float maxFall = 22f;
        public float jumpCutMul = 0.5f;
        public float coyote = 0.10f;
        public float jumpBuffer = 0.12f;
        public float dashSpeed = 18f;
        public float dashTime = 0.15f;
        public float dashCooldown = 0.40f;
        public int airDashes = 1;
        public float stompBounce = 14f;
        public float climbSpeed = 5f;

        /// <summary>Rising gravity that gives exactly <see cref="jumpHeight"/> at <see cref="timeToApex"/>.</summary>
        public float Gravity => 2f * jumpHeight / (timeToApex * timeToApex);
        public float JumpVelocity => 2f * jumpHeight / timeToApex;
    }
}
