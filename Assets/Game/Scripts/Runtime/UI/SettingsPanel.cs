using System;
using Sunny.Audio;
using Sunny.Core;
using Sunny.Input;
using UnityEngine;

namespace Sunny.UI
{
    /// <summary>
    /// Settings overlay with music and sound-effect volume. LEFT/RIGHT changes the value in 10% steps,
    /// SUBMIT on a volume line also steps it up (wrapping to 0), BACK or ESC closes. Values are saved.
    /// </summary>
    public sealed class SettingsPanel : MonoBehaviour
    {
        const float Step = 0.1f;

        RectTransform root;
        MenuList menu;
        Action onClose;
        float repeat;
        float lastX;
        int openedFrame;

        public bool IsOpen { get; private set; }

        public static SettingsPanel Create(Transform parent, UiSkin skin)
        {
            var root = Ui.Node("Settings", parent);
            Ui.Stretch(root);
            var panel = root.gameObject.AddComponent<SettingsPanel>();
            panel.root = root;
            Ui.Overlay(root, skin.white, new Color(0.05f, 0.03f, 0.08f, 0.6f));
            var box = Ui.Image("Panel", root, skin.panel, new Vector2(170, 96), true);
            Ui.Place(box, new Vector2(0.5f, 0.5f), Vector2.zero);
            Ui.Place(Ui.Text("Title", box.transform, "SETTINGS", UiSkin.Gold, UiSkin.Orange, 2), new Vector2(0.5f, 1), new Vector2(0, -9));
            panel.menu = MenuList.Create(box.transform, skin, new Vector2(0.5f, 1), new Vector2(0, -36), 14,
                ("MUSIC", () => panel.Bump(0, Step, true)),
                ("SOUND", () => panel.Bump(1, Step, true)),
                ("BACK", panel.Close));
            Ui.Place(Ui.Text("Hint", box.transform, "LEFT / RIGHT TO CHANGE", UiSkin.Muted), new Vector2(0.5f, 0), new Vector2(0, 7));
            panel.Refresh();
            root.gameObject.SetActive(false);
            return panel;
        }

        public void Open(Action closed)
        {
            onClose = closed;
            IsOpen = true;
            openedFrame = Time.frameCount;
            root.gameObject.SetActive(true);
            root.SetAsLastSibling();
            Refresh();
            menu.Select(0, false);
            menu.Interactable = false; // enabled next frame so the opening press is not reused
        }

        public void Close()
        {
            if (!IsOpen) return;
            IsOpen = false;
            root.gameObject.SetActive(false);
            GameEvents.Raise(GameEvent.UiBack);
            onClose?.Invoke();
        }

        void Update()
        {
            if (!IsOpen) return;
            if (Time.frameCount == openedFrame) return;
            menu.Interactable = true;

            if (GameInput.BackPressed || GameInput.PausePressed) { Close(); return; }

            float x = GameInput.Move.x;
            repeat -= Time.unscaledDeltaTime;
            bool fresh = Mathf.Abs(lastX) < 0.5f;
            if (Mathf.Abs(x) > 0.5f && menu.Index < 2 && (fresh || repeat <= 0f))
            {
                Bump(menu.Index, x > 0f ? Step : -Step, false);
                repeat = fresh ? 0.35f : 0.12f;
            }
            lastX = x;
        }

        void Bump(int line, float delta, bool wrap)
        {
            float v = line == 0 ? AudioManager.MusicVolume : AudioManager.SfxVolume;
            float next = Mathf.Round((v + delta) * 10f) / 10f;
            if (wrap && next > 1.001f) next = 0f;
            next = Mathf.Clamp01(next);
            if (line == 0) AudioManager.MusicVolume = next;
            else AudioManager.SfxVolume = next;
            GameEvents.Raise(GameEvent.UiMove); // plays at the new sound volume, as a preview
            Refresh();
        }

        void Refresh()
        {
            menu.SetLabel(0, "MUSIC  < " + Percent(AudioManager.MusicVolume) + " >");
            menu.SetLabel(1, "SOUND  < " + Percent(AudioManager.SfxVolume) + " >");
        }

        static string Percent(float v) => Mathf.RoundToInt(v * 100f) + "%";
    }
}
