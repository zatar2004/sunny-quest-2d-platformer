using UnityEngine;

namespace Sunny.FX
{
    /// <summary>Trauma-style camera shake, snapped to whole pixels so the art never blurs.</summary>
    [RequireComponent(typeof(CameraRig))]
    public sealed class ScreenShake : MonoBehaviour
    {
        [SerializeField] float maxOffset = 0.45f;
        [SerializeField] float decay = 2.4f;

        CameraRig rig;
        float trauma;
        float seed;

        public static ScreenShake Main { get; private set; }

        void Awake()
        {
            Main = this;
            rig = GetComponent<CameraRig>();
            seed = Random.value * 100f;
        }

        /// <summary>Add shake; amount 0..1 (0.15 small bump, 0.5 big hit).</summary>
        public void Add(float amount) => trauma = Mathf.Clamp01(trauma + amount);

        void LateUpdate()
        {
            if (trauma <= 0f) { rig.SetShakeOffset(Vector3.zero); return; }
            float t = Time.unscaledTime * 25f;
            float k = trauma * trauma * maxOffset;
            var offset = new Vector3((Mathf.PerlinNoise(seed, t) - 0.5f) * 2f * k, (Mathf.PerlinNoise(seed + 7f, t) - 0.5f) * 2f * k, 0f);
            offset.x = Mathf.Round(offset.x * 16f) / 16f;
            offset.y = Mathf.Round(offset.y * 16f) / 16f;
            rig.SetShakeOffset(offset);
            trauma = Mathf.Max(0f, trauma - decay * Time.unscaledDeltaTime);
        }
    }
}
