using Sunny.Core;
using UnityEngine;

namespace Sunny.FX
{
    /// <summary>Turns game events into feel: hit-stop, screen shake and pixel bursts.</summary>
    public sealed class Juice : MonoBehaviour
    {
        static readonly Color Dust = new Color32(214, 186, 150, 255);
        static readonly Color DustDark = new Color32(150, 110, 90, 255);
        static readonly Color Spark = new Color32(255, 236, 140, 255);
        static readonly Color Gem = new Color32(255, 140, 220, 255);
        static readonly Color GemB = new Color32(190, 120, 255, 255);
        static readonly Color Hurt = new Color32(255, 80, 90, 255);
        static readonly Color Wood = new Color32(190, 120, 70, 255);
        static readonly Color WoodDark = new Color32(120, 70, 40, 255);
        static readonly Color Fire = new Color32(255, 150, 40, 255);
        static readonly Color FireB = new Color32(255, 230, 90, 255);
        static readonly Color Leaf = new Color32(110, 180, 62, 255);

        void OnEnable() => GameEvents.Raised += OnEvent;
        void OnDisable() => GameEvents.Raised -= OnEvent;

        static void Shake(float a) { if (ScreenShake.Main != null) ScreenShake.Main.Add(a); }
        static void Stop(float s) => TimeControl.Instance.HitStop(s);

        void OnEvent(GameEvent e, Vector3 at)
        {
            Vector2 p = at;
            switch (e)
            {
                case GameEvent.Jump:
                    PixelParticles.Burst(p + new Vector2(0f, 0.05f), 6, Dust, 2.5f, 0.35f, 4f, 1f, new Vector2(0f, 0.5f), 160f, false, DustDark);
                    break;
                case GameEvent.Land:
                    PixelParticles.Burst(p + new Vector2(-0.3f, 0.05f), 5, Dust, 3f, 0.35f, 6f, 1f, new Vector2(-1.5f, 0.6f), 50f, false, DustDark);
                    PixelParticles.Burst(p + new Vector2(0.3f, 0.05f), 5, Dust, 3f, 0.35f, 6f, 1f, new Vector2(1.5f, 0.6f), 50f, false, DustDark);
                    break;
                case GameEvent.Dash:
                    PixelParticles.Burst(p + new Vector2(0f, 0.3f), 10, Dust, 3f, 0.4f, 2f, 1f, Vector2.zero, 360f, false, Spark);
                    Shake(0.08f);
                    break;
                case GameEvent.Stomp:
                    PixelParticles.Burst(p + new Vector2(0f, 0.6f), 14, Spark, 7f, 0.45f, 12f, 2f, new Vector2(0f, 2f), 200f, true);
                    Shake(0.22f);
                    Stop(0.06f);
                    break;
                case GameEvent.EnemyKilled:
                    PixelParticles.Burst(p, 12, Spark, 6f, 0.5f, 10f, 2f, Vector2.zero, 360f, true, Color.white);
                    Shake(0.18f);
                    Stop(0.05f);
                    break;
                case GameEvent.PlayerHurt:
                    PixelParticles.Burst(p + new Vector2(0f, 0.7f), 16, Hurt, 6f, 0.5f, 14f, 2f, Vector2.zero, 360f, false, Color.white);
                    Shake(0.45f);
                    Stop(0.09f);
                    break;
                case GameEvent.PlayerDied:
                    PixelParticles.Burst(p + new Vector2(0f, 0.7f), 30, Hurt, 8f, 0.8f, 10f, 2f, Vector2.zero, 360f, false, Spark);
                    Shake(0.6f);
                    break;
                case GameEvent.Gem:
                    PixelParticles.Burst(p, 6, Gem, 3.5f, 0.35f, 0f, 1f, Vector2.zero, 360f, true, GemB);
                    break;
                case GameEvent.Star:
                    PixelParticles.Burst(p, 30, Spark, 8f, 0.9f, 4f, 2f, Vector2.zero, 360f, true, Color.white);
                    Shake(0.2f);
                    Stop(0.05f);
                    break;
                case GameEvent.Cherry:
                case GameEvent.PowerUp:
                    PixelParticles.Burst(p, 18, Spark, 5f, 0.7f, 2f, 1f, Vector2.zero, 360f, true, Gem);
                    break;
                case GameEvent.CrateBroken:
                    PixelParticles.Burst(p, 20, Wood, 8f, 0.7f, 22f, 2f, new Vector2(0f, 3f), 360f, false, WoodDark);
                    Shake(0.25f);
                    Stop(0.04f);
                    break;
                case GameEvent.Fireball:
                    PixelParticles.Burst(p, 6, Fire, 3f, 0.3f, -2f, 1f, Vector2.zero, 360f, true, FireB);
                    break;
                case GameEvent.FireballHit:
                    PixelParticles.Burst(p, 14, Fire, 6f, 0.45f, 6f, 2f, Vector2.zero, 360f, true, FireB);
                    Shake(0.12f);
                    break;
                case GameEvent.Checkpoint:
                    PixelParticles.Burst(p + new Vector2(0f, 1f), 24, Spark, 6f, 0.9f, 3f, 1f, new Vector2(0f, 2f), 140f, true, Leaf);
                    break;
                case GameEvent.LevelComplete:
                    for (int i = 0; i < 4; i++)
                        PixelParticles.Burst(p + new Vector2(Random.Range(-2f, 2f), 2f + i), 20, Gem, 9f, 1.6f, 9f, 2f, new Vector2(0f, 4f), 360f, true, Spark);
                    Shake(0.3f);
                    break;
                case GameEvent.EnemyShot:
                    PixelParticles.Burst(p, 4, Leaf, 2f, 0.3f, 2f);
                    break;
            }
        }
    }
}
