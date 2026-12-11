using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Sunny.Level
{
    /// <summary>
    /// Blends the world lighting between outdoors and caves: the sun (global light) dims and
    /// the light Foxy carries fades in.
    /// </summary>
    public sealed class Ambience : MonoBehaviour
    {
        [SerializeField] Light2D sun;
        [SerializeField] Light2D playerLight;
        [SerializeField] float outdoorIntensity = 1f;
        [SerializeField] float caveIntensity = 0.28f;
        [SerializeField] Color caveTint = new Color(0.75f, 0.7f, 1f);
        [SerializeField] float playerLightIntensity = 1.1f;
        [SerializeField] float blendSpeed = 2.5f;

        int caveDepth;
        float blend;

        public static Ambience Instance { get; private set; }
        public bool InCave => caveDepth > 0;

        void Awake() => Instance = this;

        public void EnterCave() => caveDepth++;
        public void ExitCave() => caveDepth = Mathf.Max(0, caveDepth - 1);

        void Update()
        {
            blend = Mathf.MoveTowards(blend, InCave ? 1f : 0f, blendSpeed * Time.unscaledDeltaTime);
            float t = blend * blend * (3f - 2f * blend);
            if (sun != null)
            {
                sun.intensity = Mathf.Lerp(outdoorIntensity, caveIntensity, t);
                sun.color = Color.Lerp(Color.white, caveTint, t);
            }
            if (playerLight != null)
            {
                playerLight.intensity = playerLightIntensity * t;
                playerLight.enabled = t > 0.001f;
            }
        }
    }
}
