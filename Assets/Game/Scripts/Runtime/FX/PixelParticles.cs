using System.Collections.Generic;
using UnityEngine;

namespace Sunny.FX
{
    /// <summary>
    /// Tiny pooled particle system made of 1-pixel sprites, so effects stay crisp at any zoom.
    /// Glowing particles use an unlit material and shine in dark caves.
    /// </summary>
    public sealed class PixelParticles : MonoBehaviour
    {
        struct P
        {
            public SpriteRenderer sr;
            public Vector2 pos, vel;
            public float life, maxLife, gravity, drag, size;
            public Color color;
            public bool alive;
        }

        [SerializeField] Material litMaterial;
        [SerializeField] Material glowMaterial;
        [SerializeField] int capacity = 600;

        static PixelParticles instance;
        readonly List<P> pool = new List<P>();
        Sprite pixel;
        int cursor;

        public static PixelParticles Instance => instance;

        void Awake()
        {
            instance = this;
            var tex = new Texture2D(1, 1, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();
            pixel = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 16f);
            for (int i = 0; i < capacity; i++)
            {
                var go = new GameObject("px");
                go.transform.SetParent(transform, false);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = pixel;
                sr.sortingOrder = 30;
                go.SetActive(false);
                pool.Add(new P { sr = sr });
            }
        }

        void OnDestroy() { if (instance == this) instance = null; }

        public static void Burst(Vector2 at, int count, Color color, float speed, float life, float gravity = 20f,
            float size = 1f, Vector2 bias = default, float spread = 360f, bool glow = false, Color? color2 = null)
        {
            if (instance == null) return;
            for (int i = 0; i < count; i++)
            {
                float a = (Random.Range(-spread, spread) * 0.5f + Vector2.SignedAngle(Vector2.right, bias == default ? Vector2.up : bias)) * Mathf.Deg2Rad;
                if (spread >= 360f) a = Random.Range(0f, Mathf.PI * 2f);
                var v = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * speed * Random.Range(0.4f, 1f) + bias;
                var c = color2.HasValue ? Color.Lerp(color, color2.Value, Random.value) : color;
                instance.Spawn(at + Random.insideUnitCircle * 0.1f, v, c, life * Random.Range(0.7f, 1.2f), gravity, size, glow, 2.5f);
            }
        }

        public void Spawn(Vector2 pos, Vector2 vel, Color color, float life, float gravity, float size, bool glow, float drag)
        {
            var p = pool[cursor];
            cursor = (cursor + 1) % pool.Count;
            p.pos = pos; p.vel = vel; p.life = life; p.maxLife = life; p.gravity = gravity; p.drag = drag;
            p.size = size; p.color = color; p.alive = true;
            p.sr.sharedMaterial = glow && glowMaterial != null ? glowMaterial : litMaterial;
            p.sr.color = color;
            p.sr.transform.localScale = Vector3.one * size;
            p.sr.gameObject.SetActive(true);
            pool[(cursor + pool.Count - 1) % pool.Count] = p;
        }

        void Update()
        {
            float dt = Time.deltaTime;
            for (int i = 0; i < pool.Count; i++)
            {
                var p = pool[i];
                if (!p.alive) continue;
                p.life -= dt;
                if (p.life <= 0f)
                {
                    p.alive = false;
                    p.sr.gameObject.SetActive(false);
                    pool[i] = p;
                    continue;
                }
                p.vel.y -= p.gravity * dt;
                p.vel *= Mathf.Max(0f, 1f - p.drag * dt);
                p.pos += p.vel * dt;
                float k = p.life / p.maxLife;
                var c = p.color;
                c.a *= Mathf.Clamp01(k * 2f);
                p.sr.color = c;
                // Snap to the pixel grid for crisp art.
                p.sr.transform.position = new Vector3(Mathf.Round(p.pos.x * 16f) / 16f, Mathf.Round(p.pos.y * 16f) / 16f, 0f);
                p.sr.transform.localScale = Vector3.one * Mathf.Max(1f, Mathf.Round(p.size * Mathf.Lerp(0.6f, 1f, k)));
                pool[i] = p;
            }
        }
    }
}
