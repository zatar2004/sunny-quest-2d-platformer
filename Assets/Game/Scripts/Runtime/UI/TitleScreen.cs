using System.Collections;
using Sunny.Core;
using Sunny.Input;
using UnityEngine;
using UnityEngine.UI;

namespace Sunny.UI
{
    /// <summary>Title: bouncing logo, "press any button", then the main menu with the best record.</summary>
    public sealed class TitleScreen : MonoBehaviour
    {
        [SerializeField] UiSkin skin;

        RectTransform root;
        PixelText logo, press;
        RectTransform menuGroup, controls;
        MenuList menu;
        bool started;
        bool showingControls;
        SettingsPanel settings;

        void Start()
        {
            root = PixelCanvas.Create("TitleCanvas", 20, transform).Root;
            logo = Ui.Place(Ui.Text("Logo", root, "SUNNY QUEST", UiSkin.Orange, UiSkin.Gold, 4), new Vector2(0.5f, 1), new Vector2(0, -24));
            Ui.Place(Ui.Text("Subtitle", root, "A FOXY ADVENTURE", UiSkin.Cream, UiSkin.Muted), new Vector2(0.5f, 1), new Vector2(0, -68));
            press = Ui.Place(Ui.Text("Press", root, "PRESS ANY BUTTON", UiSkin.Gold, UiSkin.Orange), new Vector2(0.5f, 0), new Vector2(0, 40));

            menuGroup = Ui.Node("MenuGroup", root);
            Ui.Stretch(menuGroup);
            var panel = Ui.Image("Panel", menuGroup, skin.panel, new Vector2(120, 76), true);
            Ui.Place(panel, new Vector2(0.5f, 0), new Vector2(0, 30));
            menu = MenuList.Create(panel.transform, skin, new Vector2(0.5f, 1), new Vector2(0, -10), 14,
                ("PLAY", () => { menu.Interactable = false; GameFlow.Load(GameFlow.FirstLevel); }),
                ("SETTINGS", OpenSettings),
                ("CONTROLS", ShowControls),
                ("QUIT", Quit));
            BuildRecord();
            menuGroup.gameObject.SetActive(false);
            BuildControls();
            settings = SettingsPanel.Create(root, skin);
        }

        void OpenSettings()
        {
            menu.Interactable = false;
            settings.Open(() => StartCoroutine(EnableMenuNextFrame()));
        }

        void BuildRecord()
        {
            var store = new ProgressStore(new PlayerPrefsStore());
            var r = store.Get(GameFlow.FirstLevel.ToLowerInvariant());
            if (!r.completed) return;
            var group = Ui.Node("Record", menuGroup);
            Ui.Place(group, new Vector2(1, 0), new Vector2(-8, 8));
            group.sizeDelta = new Vector2(120, 18);
            var cup = Ui.Image("Cup", group, skin.trophies[(int)r.trophy], new Vector2(18, 18));
            Ui.Place(cup, new Vector2(0, 0.5f), Vector2.zero);
            for (int i = 0; i < 3; i++)
            {
                var st = Ui.Image("Star" + i, group, (r.starMask & (1 << i)) != 0 ? skin.star : skin.starSlot, Vector2.zero);
                Ui.Place(st, new Vector2(0, 0.5f), new Vector2(22 + i * 15, 0));
            }
            Ui.Place(Ui.Text("Best", group, "BEST " + r.bestGems, UiSkin.Cream, UiSkin.Muted), new Vector2(0, 0.5f), new Vector2(70, 0));
        }

        void BuildControls()
        {
            controls = Ui.Node("Controls", root);
            Ui.Stretch(controls);
            Ui.Overlay(controls, skin.white, new Color(0.05f, 0.03f, 0.08f, 0.6f));
            var panel = Ui.Image("Panel", controls, skin.panel, new Vector2(210, 128), true);
            Ui.Place(panel, new Vector2(0.5f, 0.5f), Vector2.zero);
            Ui.Place(Ui.Text("Title", panel.transform, "CONTROLS", UiSkin.Gold, UiSkin.Orange, 2), new Vector2(0.5f, 1), new Vector2(0, -9));
            string[] lines =
            {
                "MOVE      ARROWS / WASD / STICK",
                "JUMP      Z / SPACE / A",
                "DASH      X / SHIFT / X",
                "CLIMB     UP / DOWN ON LADDERS",
                "DROP      DOWN + JUMP",
                "PAUSE     ESC / START",
            };
            for (int i = 0; i < lines.Length; i++)
                Ui.Place(Ui.Text("Line" + i, panel.transform, lines[i], UiSkin.Cream, UiSkin.Muted), new Vector2(0, 1), new Vector2(14, -34 - i * 12));
            Ui.Place(Ui.Text("Back", panel.transform, "PRESS ANY BUTTON", UiSkin.Gold, UiSkin.Orange), new Vector2(0.5f, 0), new Vector2(0, 8));
            controls.gameObject.SetActive(false);
        }

        void ShowControls()
        {
            showingControls = true;
            menu.Interactable = false;
            controls.gameObject.SetActive(true);
        }

        static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        void Update()
        {
            float t = Time.unscaledTime;
            logo.Rect.anchoredPosition = new Vector2(0, -24 + Mathf.Round(Mathf.Sin(t * 2.2f) * 2f));
            if (!started)
            {
                press.gameObject.SetActive(Mathf.Repeat(t * 1.6f, 1f) < 0.65f);
                if (GameInput.AnyPressed && (ScreenTransition.Instance == null || !ScreenTransition.Instance.IsBusy))
                {
                    started = true;
                    press.gameObject.SetActive(false);
                    menuGroup.gameObject.SetActive(true);
                    menu.Select(0, false);
                    GameEvents.Raise(GameEvent.UiSelect);
                    StartCoroutine(EnableMenuNextFrame());
                }
                return;
            }
            if (showingControls && (GameInput.AnyPressed || GameInput.BackPressed))
            {
                showingControls = false;
                controls.gameObject.SetActive(false);
                GameEvents.Raise(GameEvent.UiBack);
                StartCoroutine(EnableMenuNextFrame());
            }
        }

        IEnumerator EnableMenuNextFrame()
        {
            menu.Interactable = false;
            yield return null;
            menu.Interactable = true;
        }
    }
}
