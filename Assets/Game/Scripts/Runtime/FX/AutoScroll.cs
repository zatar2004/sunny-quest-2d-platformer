using UnityEngine;

namespace Sunny.FX
{
    /// <summary>Scrolls a layer left forever, wrapping every <see cref="wrap"/> units (used on the title screen).</summary>
    public sealed class AutoScroll : MonoBehaviour
    {
        [SerializeField] float speed = 4f;
        [SerializeField] float wrap = 24f;

        Vector3 start;
        float offset;

        public void Configure(float scrollSpeed, float wrapWidth) { speed = scrollSpeed; wrap = wrapWidth; }

        void Start() => start = transform.position;

        void Update()
        {
            offset = Mathf.Repeat(offset + speed * Time.unscaledDeltaTime, wrap);
            float x = start.x - offset;
            transform.position = new Vector3(Mathf.Round(x * 16f) / 16f, start.y, start.z);
        }
    }
}
