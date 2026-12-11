using Sunny.Core;
using Sunny.Input;
using UnityEngine;

namespace Sunny.UI
{
    public sealed class PauseMenu : MonoBehaviour
    {
        [SerializeField] UiSkin skin;

        RectTransform root;
        MenuList menu;
        int timeHandle;
        SettingsPanel settings;
        int settingsClosedFrame = -1;
        bool open;

        public static bool IsOpen { get; private set; }

        void Start()
        {
            var canvas = PixelCanvas.Create("PauseCanvas", 50, transform);
            root = canvas.Root;
            Ui.Overlay(root, skin.white, new Color(0.05f, 0.03f, 0.08f, 0.62f));
            var panel = Ui.Image("Panel", root, skin.panel, new Vector2(150, 120), true);
            Ui.Place(panel, new Vector2(0.5f, 0.5f), new Vector2(0, 6));
            Ui.Place(Ui.Text("Title", panel.transform, "PAUSED", UiSkin.Gold, UiSkin.Orange, 2), new Vector2(0.5f, 1), new Vector2(0, -10));
            menu = MenuList.Create(panel.transform, skin, new Vector2(0.5f, 1), new Vector2(0, -42), 14,
                ("RESUME", Close),
                ("SETTINGS", OpenSettings),
                ("RESTART", () => { Close(); GameFlow.Reload(); }),
                ("QUIT TO TITLE", () => { Close(); GameFlow.Load(GameFlow.TitleScene); }));
            var hint = Ui.Text("Hint", root, "MOVE: ARROWS/WASD  JUMP: Z/SPACE  DASH: X/SHIFT", UiSkin.Muted);
            Ui.Place(hint, new Vector2(0.5f, 0), new Vector2(0, 8));
            settings = SettingsPanel.Create(root, skin);
            root.gameObject.SetActive(false);
        }

        void OpenSettings()
        {
            menu.Interactable = false;
            settings.Open(() => { settingsClosedFrame = Time.frameCount; menu.Interactable = true; });
        }

        bool CanPause
        {
            get
            {
                var s = GameSession.Instance;
                return root != null && s != null && !s.IsFinished && (ScreenTransition.Instance == null || !ScreenTransition.Instance.IsBusy);
            }
        }

        // Switching away from the game window pauses it, so nobody dies while away.
        void OnApplicationFocus(bool focused)
        {
            if (!focused && !open && CanPause && !Application.isEditor) Open();
        }

        void Update()
        {
            if ((settings != null && settings.IsOpen) || Time.frameCount == settingsClosedFrame) return;
            bool canPause = CanPause;
            if (!open && canPause && GameInput.PausePressed) Open();
            else if (open && (GameInput.PausePressed || GameInput.BackPressed)) Close();
        }

        void Open()
        {
            open = IsOpen = true;
            timeHandle = TimeControl.Instance.Push(0f);
            root.gameObject.SetActive(true);
            menu.Select(0, false);
            menu.Interactable = true;
            GameEvents.Raise(GameEvent.Pause);
        }

        void Close()
        {
            if (!open) return;
            if (settings != null && settings.IsOpen) settings.Close();
            open = IsOpen = false;
            TimeControl.Instance.Pop(timeHandle);
            root.gameObject.SetActive(false);
            GameEvents.Raise(GameEvent.Unpause);
        }

        void OnDestroy()
        {
            if (open) { IsOpen = false; TimeControl.Instance.Pop(timeHandle); }
        }
    }
}
