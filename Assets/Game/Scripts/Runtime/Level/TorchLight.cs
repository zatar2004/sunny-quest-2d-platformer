using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Sunny.Level
{
    /// <summary>Makes a 2D light flicker like a flame.</summary>
    [RequireComponent(typeof(Light2D))]
    public sealed class TorchLight : MonoBehaviour
    {
        [SerializeField] float baseIntensity = 1.2f;
        [SerializeField] float flicker = 0.25f;

        Light2D light2D;
        float seed;

        void Awake()
        {
            light2D = GetComponent<Light2D>();
            seed = Random.value * 100f;
        }

        void Update()
        {
            float n = Mathf.PerlinNoise(seed, Time.time * 6f) - 0.5f;
            light2D.intensity = baseIntensity + n * 2f * flicker;
        }
    }
}
