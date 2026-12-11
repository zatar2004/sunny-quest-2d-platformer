using Sunny.Player;
using UnityEngine;

namespace Sunny.FX
{
    /// <summary>Platformer camera: look-ahead in the facing direction, vertical dead zone, clamped to the level.</summary>
    [RequireComponent(typeof(Camera))]
    public sealed class CameraRig : MonoBehaviour
    {
        [SerializeField] Transform target;
        [SerializeField] Vector2 levelMin;
        [SerializeField] Vector2 levelMax;
        [SerializeField] float lookAhead = 2.5f;
        [SerializeField] float lookAheadSpeed = 5f;
        [SerializeField] float smoothTimeX = 0.12f;
        [SerializeField] float smoothTimeY = 0.22f;
        [SerializeField] float deadZoneUp = 2.5f;
        [SerializeField] float deadZoneDown = 1.0f;
        [SerializeField] float verticalBias = 1.5f;

        Camera cam;
        PlayerController player;
        float lookX;
        float focusY;
        Vector2 velocity;
        Vector3 shakeOffset;

        public static CameraRig Main { get; private set; }
        public Camera Camera => cam;

        public void SetTarget(Transform t) { target = t; player = t != null ? t.GetComponent<PlayerController>() : null; }
        public void SetBounds(Vector2 min, Vector2 max) { levelMin = min; levelMax = max; }
        public void SetShakeOffset(Vector3 offset) => shakeOffset = offset;

        void Awake()
        {
            Main = this;
            cam = GetComponent<Camera>();
            SetTarget(target);
        }

        void Start() => Snap();

        public void Snap()
        {
            if (target == null) return;
            focusY = target.position.y + verticalBias;
            lookX = player != null ? player.Facing * lookAhead : 0f;
            var p = Clamp(new Vector2(target.position.x + lookX, focusY));
            transform.position = new Vector3(p.x, p.y, -10f);
            velocity = Vector2.zero;
        }

        void LateUpdate()
        {
            if (target == null) return;
            float dt = Time.unscaledDeltaTime;
            Vector2 tp = target.position;

            float desiredLook = player != null ? player.Facing * lookAhead : 0f;
            if (player != null && Mathf.Abs(player.Velocity.x) < 0.5f) desiredLook *= 0.5f;
            lookX = Mathf.MoveTowards(lookX, desiredLook, lookAheadSpeed * dt);

            float anchor = tp.y + verticalBias;
            bool grounded = player == null || player.Grounded;
            if (grounded) focusY = Mathf.Lerp(focusY, anchor, 1f - Mathf.Exp(-6f * dt));
            if (anchor > focusY + deadZoneUp) focusY = anchor - deadZoneUp;
            if (anchor < focusY - deadZoneDown) focusY = anchor + deadZoneDown;

            Vector2 current = (Vector2)transform.position - (Vector2)shakeOffset;
            Vector2 desired = Clamp(new Vector2(tp.x + lookX, focusY));
            float x = Mathf.SmoothDamp(current.x, desired.x, ref velocity.x, smoothTimeX, Mathf.Infinity, dt);
            float y = Mathf.SmoothDamp(current.y, desired.y, ref velocity.y, smoothTimeY, Mathf.Infinity, dt);
            transform.position = new Vector3(x, y, -10f) + shakeOffset;
        }

        Vector2 Clamp(Vector2 p)
        {
            if (cam == null) cam = GetComponent<Camera>();
            float halfH = cam.orthographicSize;
            float halfW = halfH * cam.aspect;
            float minX = levelMin.x + halfW, maxX = levelMax.x - halfW;
            float minY = levelMin.y + halfH, maxY = levelMax.y - halfH;
            p.x = minX > maxX ? (levelMin.x + levelMax.x) * 0.5f : Mathf.Clamp(p.x, minX, maxX);
            p.y = minY > maxY ? (levelMin.y + levelMax.y) * 0.5f : Mathf.Clamp(p.y, minY, maxY);
            return p;
        }
    }
}
