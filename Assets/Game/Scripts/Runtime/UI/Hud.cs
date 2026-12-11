using System.Collections;
using Sunny.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Sunny.UI
{
    /// <summary>
    /// In-game HUD: the Sunny Land LIFE plank, gem counter, star slots, fire timer,
    /// the level-name banner and short toasts.
    /// </summary>
    public sealed class Hud : MonoBehaviour
    {
        [SerializeField] UiSkin skin;

        RectTransform root;
        Image life;
        Image gemIcon;
        PixelText gemText;
        readonly Image[] stars = new Image[3];
        readonly bool[] starShown = new bool[3];
        RectTransform fireGroup;
        Image fireFill;
        PixelText toast;
        float shownGems;
        int lastHearts = -1;
        float gemBump, lifeShake;

        GameSession Session => GameSession.Instance;

        void Start()
        {
            root = PixelCanvas.Create("HudCanvas", 10, transform).Root;

            life = Ui.Place(Ui.Image("Life", root, skin.lifeRows[3], Vector2.zero), new Vector2(0, 1), new Vector2(6, -6));

            // Wooden planks behind the counters keep them readable over any background.
            var gemPlank = Ui.Place(Ui.Image("GemPlank", root, skin.panel, new Vector2(58, 15), true), new Vector2(0, 1), new Vector2(65, -4));
            gemIcon = Ui.Place(Ui.Image("GemIcon", gemPlank.transform, skin.gem, Vector2.zero), new Vector2(0, 1), new Vector2(4, -1));
            gemText = Ui.Place(Ui.Text("Gems", gemPlank.transform, "X 000", UiSkin.Cream, UiSkin.Muted), new Vector2(0, 1), new Vector2(21, -3));

            var starPlank = Ui.Place(Ui.Image("StarPlank", root, skin.panel, new Vector2(54, 17), true), new Vector2(1, 1), new Vector2(-4, -3));
            for (int i = 0; i < 3; i++)
            {
                stars[i] = Ui.Image("Star" + i, starPlank.transform, skin.starSlot, Vector2.zero);
                Ui.Place(stars[i], new Vector2(0, 1), new Vector2(4 + i * 16, -2));
            }

            fireGroup = Ui.Node("Fire", root);
            Ui.Place(fireGroup, new Vector2(0, 1), new Vector2(6, -19));
            fireGroup.sizeDelta = new Vector2(70, 12);
            var carrot = Ui.Image("Carrot", fireGroup, skin.carrot, new Vector2(12, 13));
            Ui.Place(carrot, new Vector2(0, 0.5f), Vector2.zero);
            var bg = Ui.Image("BarBg", fireGroup, skin.white, new Vector2(42, 5), true);
            bg.color = UiSkin.Outline;
            Ui.Place(bg, new Vector2(0, 0.5f), new Vector2(15, 0));
            fireFill = Ui.Image("BarFill", bg.transform, skin.white, new Vector2(40, 3), true);
            fireFill.color = UiSkin.Orange;
            fireFill.rectTransform.anchorMin = fireFill.rectTransform.anchorMax = fireFill.rectTransform.pivot = new Vector2(0, 0.5f);
            fireFill.rectTransform.anchoredPosition = new Vector2(1, 0);
            fireGroup.gameObject.SetActive(false);

            toast = Ui.Place(Ui.Text("Toast", root, "", UiSkin.Gold, UiSkin.Orange), new Vector2(0.5f, 1), new Vector2(0, -50));
            toast.gameObject.SetActive(false);

            GameEvents.Raised += OnEvent;
            StartCoroutine(Banner());
        }

        void OnDestroy() => GameEvents.Raised -= OnEvent;

        void OnEvent(GameEvent e, Vector3 at)
        {
            switch (e)
            {
                case GameEvent.Checkpoint: Toast("CHECKPOINT!"); break;
                case GameEvent.PowerUp: Toast("FIRE POWER!  PRESS X"); break;
                case GameEvent.Star: Toast("STAR FOUND!"); break;
                case GameEvent.HeartRestored: Toast("+1 HEART"); break;
                case GameEvent.Gem: gemBump = 1f; break;
            }
        }

        IEnumerator Banner()
        {
            var info = Session != null ? Session.Info : null;
            if (info == null) yield break;
            var panel = Ui.Image("Banner", root, skin.panel, new Vector2(150, 34), true);
            var rt = panel.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 1f);
            var lvl = Ui.Place(Ui.Text("Level", rt, "LEVEL 1", UiSkin.Muted), new Vector2(0.5f, 1), new Vector2(0, -6));
            var name = Ui.Place(Ui.Text("Name", rt, info.displayName.ToUpperInvariant(), UiSkin.Gold, UiSkin.Orange), new Vector2(0.5f, 0), new Vector2(0, 6));
            rt.sizeDelta = new Vector2(Mathf.Max(110, name.Rect.sizeDelta.x + 24), 34);
            yield return new WaitForSecondsRealtime(0.5f);
            for (float t = 0; t < 1f; t += Time.unscaledDeltaTime / 0.35f)
            {
                rt.anchoredPosition = new Vector2(0, Mathf.Round(Mathf.Lerp(40, -26, EaseOut(t))));
                yield return null;
            }
            rt.anchoredPosition = new Vector2(0, -26);
            yield return new WaitForSecondsRealtime(2.2f);
            for (float t = 0; t < 1f; t += Time.unscaledDeltaTime / 0.3f)
            {
                rt.anchoredPosition = new Vector2(0, Mathf.Round(Mathf.Lerp(-26, 40, t * t)));
                yield return null;
            }
            Destroy(panel.gameObject);
        }

        static float EaseOut(float t) { t = Mathf.Clamp01(t); float a = 1f - t; return 1f - a * a * a + Mathf.Sin(t * Mathf.PI) * 0.12f; }

        Coroutine toastRoutine;

        void Toast(string message)
        {
            if (toastRoutine != null) StopCoroutine(toastRoutine);
            toastRoutine = StartCoroutine(ToastRoutine(message));
        }

        IEnumerator ToastRoutine(string message)
        {
            toast.Text = message;
            toast.gameObject.SetActive(true);
            var rt = toast.Rect;
            for (float t = 0; t < 1f; t += Time.unscaledDeltaTime / 1.4f)
            {
                rt.anchoredPosition = new Vector2(0, Mathf.Round(-50 + Mathf.Min(t * 30f, 6f)));
                var raw = toast.GetComponent<RawImage>();
                raw.color = new Color(1, 1, 1, t < 0.75f ? 1f : 1f - (t - 0.75f) / 0.25f);
                yield return null;
            }
            toast.gameObject.SetActive(false);
        }

        void Update()
        {
            var s = Session;
            if (s == null || life == null) return;

            int hearts = s.Health != null ? Mathf.Clamp(s.Health.Health.Current, 0, 3) : 3;
            if (hearts != lastHearts)
            {
                if (lastHearts >= 0 && hearts < lastHearts) lifeShake = 1f;
                life.sprite = skin.lifeRows[hearts];
                lastHearts = hearts;
            }
            lifeShake = Mathf.Max(0f, lifeShake - Time.unscaledDeltaTime * 3f);
            life.rectTransform.anchoredPosition = new Vector2(6 + Mathf.Round(Mathf.Sin(Time.unscaledTime * 60f) * 2f * lifeShake), -6);

            int gems = s.Stats.Gems;
            shownGems = Mathf.MoveTowards(shownGems, gems, Mathf.Max(20f, (gems - shownGems) * 8f) * Time.unscaledDeltaTime);
            gemText.Text = "X " + Format.Count(Mathf.RoundToInt(shownGems), 3);
            gemBump = Mathf.Max(0f, gemBump - Time.unscaledDeltaTime * 6f);
            gemIcon.rectTransform.anchoredPosition = new Vector2(4, -1 + Mathf.Round(gemBump * 2f));

            for (int i = 0; i < 3; i++)
            {
                bool has = s.Stats.HasStar(i);
                if (has && !starShown[i])
                {
                    starShown[i] = true;
                    stars[i].sprite = skin.star;
                    StartCoroutine(Pop(stars[i].rectTransform));
                }
            }

            var combat = s.Combat;
            bool fire = combat != null && combat.HasFire;
            if (fireGroup.gameObject.activeSelf != fire) fireGroup.gameObject.SetActive(fire);
            if (fire)
            {
                float k = combat.FireTimeLeft / combat.FireDuration;
                fireFill.rectTransform.sizeDelta = new Vector2(Mathf.Round(40 * k), 3);
                bool blink = combat.FireTimeLeft < 2f && Mathf.Repeat(Time.unscaledTime * 8f, 1f) < 0.5f;
                fireFill.color = blink ? UiSkin.Cream : UiSkin.Orange;
            }
        }

        static IEnumerator Pop(RectTransform rt)
        {
            for (float t = 0; t < 1f; t += Time.unscaledDeltaTime / 0.35f)
            {
                float s = 1f + Mathf.Sin(t * Mathf.PI) * 0.8f;
                rt.localScale = new Vector3(Mathf.Round(s * 2f) / 2f, Mathf.Round(s * 2f) / 2f, 1f);
                yield return null;
            }
            rt.localScale = Vector3.one;
        }
    }
}
