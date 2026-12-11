using System.Collections;
using Sunny.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Sunny.UI
{
    /// <summary>End-of-level screen: gem tally, trophy, stars, time, then Continue / Retry.</summary>
    public sealed class ResultsScreen : MonoBehaviour
    {
        [SerializeField] UiSkin skin;

        RectTransform root;

        void Start()
        {
            if (GameSession.Instance != null) GameSession.Instance.LevelCompleted += () => StartCoroutine(Show());
        }

        IEnumerator Show()
        {
            var s = GameSession.Instance;
            yield return new WaitForSecondsRealtime(1.8f);

            root = PixelCanvas.Create("ResultsCanvas", 60, transform).Root;
            var dim = Ui.Overlay(root, skin.white, new Color(0.05f, 0.03f, 0.08f, 0f));
            var panel = Ui.Image("Panel", root, skin.panel, new Vector2(212, 176), true);
            Ui.Place(panel, new Vector2(0.5f, 0.5f), new Vector2(0, 0));
            var p = panel.rectTransform;

            for (float t = 0; t < 1f; t += Time.unscaledDeltaTime / 0.35f)
            {
                dim.color = new Color(0.05f, 0.03f, 0.08f, 0.55f * t);
                float k = 1f - Mathf.Pow(1f - t, 3f);
                p.localScale = new Vector3(Mathf.Round(Mathf.Lerp(0.2f, 1f, k) * 8f) / 8f, Mathf.Round(Mathf.Lerp(0.2f, 1f, k) * 8f) / 8f, 1f);
                yield return null;
            }
            p.localScale = Vector3.one;

            Ui.Place(Ui.Text("Title", p, "LEVEL CLEAR!", UiSkin.Gold, UiSkin.Orange, 2), new Vector2(0.5f, 1), new Vector2(0, -9));

            // Gems
            var gemIcon = Ui.Place(Ui.Image("Gem", p, skin.gem, Vector2.zero), new Vector2(0, 1), new Vector2(18, -38));
            var gemLabel = Ui.Place(Ui.Text("Gems", p, "000 / " + Format.Count(s.Stats.TotalGems, 3), UiSkin.Cream, UiSkin.Muted), new Vector2(0, 1), new Vector2(38, -39));
            int shown = 0;
            float timer = 0f;
            while (shown < s.Stats.Gems)
            {
                timer += Time.unscaledDeltaTime;
                int step = Mathf.Max(1, s.Stats.Gems / 60);
                while (timer > 0.022f && shown < s.Stats.Gems)
                {
                    timer -= 0.022f;
                    shown = Mathf.Min(s.Stats.Gems, shown + step);
                    gemLabel.Text = Format.Count(shown, 3) + " / " + Format.Count(s.Stats.TotalGems, 3);
                    GameEvents.Raise(GameEvent.GemTally);
                }
                if (GameInputSkip()) { shown = s.Stats.Gems; gemLabel.Text = Format.Count(shown, 3) + " / " + Format.Count(s.Stats.TotalGems, 3); }
                yield return null;
            }

            // Trophy
            var trophy = Ui.Image("Trophy", p, skin.trophies[(int)s.Stats.Trophy], new Vector2(48, 48));
            Ui.Place(trophy, new Vector2(1, 1), new Vector2(-16, -30));
            yield return Pop(trophy.rectTransform, 0.4f);
            string trophyName = s.Stats.Trophy == Trophy.None ? "NO CUP - FIND MORE GEMS" : s.Stats.Trophy.ToString().ToUpperInvariant() + " CUP!";
            Ui.Place(Ui.Text("TrophyName", p, trophyName, s.Stats.Trophy == Trophy.None ? UiSkin.Muted : UiSkin.Gold, s.Stats.Trophy == Trophy.None ? UiSkin.Muted : UiSkin.Orange), new Vector2(0, 1), new Vector2(18, -56));
            if (s.Stats.Trophy != Trophy.None) Audio.AudioManager.Play(Audio.SfxId.Star, 0.9f);

            // Stars
            Ui.Place(Ui.Text("StarsLabel", p, "STARS", UiSkin.Cream, UiSkin.Muted), new Vector2(0, 1), new Vector2(18, -76));
            for (int i = 0; i < 3; i++)
            {
                bool has = s.Stats.HasStar(i);
                var img = Ui.Image("Star" + i, p, has ? skin.star : skin.starSlot, new Vector2(26, 26));
                Ui.Place(img, new Vector2(0, 1), new Vector2(62 + i * 30, -70));
                if (has) { Audio.AudioManager.Play(Audio.SfxId.Checkpoint, 0.8f, 1f + i * 0.12f); yield return Pop(img.rectTransform, 0.3f); }
                else yield return new WaitForSecondsRealtime(0.15f);
            }

            Ui.Place(Ui.Text("Time", p, "TIME " + Format.Time(s.ElapsedTime) + "    FALLS " + s.Deaths, UiSkin.Cream, UiSkin.Muted), new Vector2(0, 1), new Vector2(18, -104));

            string next = s.Info != null ? s.Info.nextScene : GameFlow.TitleScene;
            MenuList.Create(p, skin, new Vector2(0.5f, 0), new Vector2(0, 12), 12,
                ("CONTINUE", () => GameFlow.Load(next)),
                ("RETRY", GameFlow.Reload));
        }

        static bool GameInputSkip() => Input.GameInput.SubmitPressed;

        static IEnumerator Pop(RectTransform rt, float seconds)
        {
            for (float t = 0; t < 1f; t += Time.unscaledDeltaTime / seconds)
            {
                float k = t < 0.6f ? Mathf.Lerp(0f, 1.35f, t / 0.6f) : Mathf.Lerp(1.35f, 1f, (t - 0.6f) / 0.4f);
                rt.localScale = Vector3.one * (Mathf.Round(k * 8f) / 8f);
                yield return null;
            }
            rt.localScale = Vector3.one;
        }
    }
}
