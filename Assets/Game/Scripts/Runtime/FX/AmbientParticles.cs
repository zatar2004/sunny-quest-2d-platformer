using Sunny.Level;
using UnityEngine;

namespace Sunny.FX
{
    /// <summary>Drifting leaves and pollen outdoors, glowing fireflies in caves, spawned around the camera.</summary>
    public sealed class AmbientParticles : MonoBehaviour
    {
        [SerializeField] float leavesPerSecond = 3f;
        [SerializeField] float firefliesPerSecond = 4f;

        static readonly Color LeafA = new Color32(110, 180, 62, 255);
        static readonly Color LeafB = new Color32(66, 130, 52, 255);
        static readonly Color Pollen = new Color32(255, 240, 170, 255);
        static readonly Color Firefly = new Color32(255, 236, 120, 255);
        static readonly Color FireflyB = new Color32(190, 255, 140, 255);

        Camera cam;
        float leafAcc, flyAcc;

        void Start() => cam = Camera.main;

        void Update()
        {
            var pp = PixelParticles.Instance;
            if (pp == null || cam == null) return;
            float dt = Time.deltaTime;
            float h = cam.orthographicSize, w = h * cam.aspect;
            Vector2 c = cam.transform.position;
            bool cave = Ambience.Instance != null && Ambience.Instance.InCave;

            if (!cave)
            {
                leafAcc += leavesPerSecond * dt;
                while (leafAcc >= 1f)
                {
                    leafAcc -= 1f;
                    bool pollen = Random.value < 0.35f;
                    var pos = new Vector2(c.x + Random.Range(-w, w * 1.2f), c.y + h + 0.5f);
                    var vel = new Vector2(Random.Range(-1.8f, -0.6f), Random.Range(-1.2f, -0.6f));
                    pp.Spawn(pos, vel, pollen ? Pollen : (Random.value < 0.5f ? LeafA : LeafB), 9f, 0f, pollen ? 1f : 2f, pollen, 0f);
                }
            }
            else
            {
                flyAcc += firefliesPerSecond * dt;
                while (flyAcc >= 1f)
                {
                    flyAcc -= 1f;
                    var pos = new Vector2(c.x + Random.Range(-w, w), c.y + Random.Range(-h * 0.8f, h * 0.6f));
                    var vel = Random.insideUnitCircle * 0.6f + Vector2.up * 0.2f;
                    pp.Spawn(pos, vel, Random.value < 0.6f ? Firefly : FireflyB, Random.Range(2.5f, 4.5f), -0.1f, 1f, true, 0f);
                }
            }
        }
    }
}
