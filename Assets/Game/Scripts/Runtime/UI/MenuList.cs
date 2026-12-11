using System;
using System.Collections.Generic;
using Sunny.Core;
using Sunny.Input;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Sunny.UI
{
    /// <summary>Vertical text menu driven by keyboard, gamepad or mouse, with a bobbing cursor.</summary>
    public sealed class MenuList : MonoBehaviour
    {
        readonly List<PixelText> labels = new List<PixelText>();
        readonly List<Action> actions = new List<Action>();
        Image cursor;
        int index;
        float repeat;
        float lastY;
        Vector2 lastMouse;

        public bool Interactable { get; set; } = true;
        public int Index => index;

        public static MenuList Create(Transform parent, UiSkin skin, Vector2 anchor, Vector2 offset, int spacing, params (string label, Action action)[] items)
        {
            var root = Ui.Node("Menu", parent);
            Ui.Place(root, anchor, offset);
            root.sizeDelta = new Vector2(10, spacing * items.Length);
            var menu = root.gameObject.AddComponent<MenuList>();
            for (int i = 0; i < items.Length; i++)
            {
                var t = Ui.Text(items[i].label, root, items[i].label, UiSkin.Cream, UiSkin.Muted);
                var rt = t.Rect;
                rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
                rt.pivot = new Vector2(0.5f, 1f);
                rt.anchoredPosition = new Vector2(0, -i * spacing);
                menu.labels.Add(t);
                menu.actions.Add(items[i].action);
            }
            menu.cursor = Ui.Image("Cursor", root, skin.cursor, Vector2.zero);
            menu.cursor.rectTransform.anchorMin = menu.cursor.rectTransform.anchorMax = new Vector2(0.5f, 1f);
            menu.cursor.rectTransform.pivot = new Vector2(1f, 0.5f);
            menu.Select(0, false);
            return menu;
        }

        public void SetLabel(int i, string text) => labels[i].Text = text;

        public void Select(int i, bool sound = true)
        {
            int next = (i + labels.Count) % labels.Count;
            if (sound && next != index) GameEvents.Raise(GameEvent.UiMove);
            index = next;
            for (int k = 0; k < labels.Count; k++)
            {
                if (k == index) labels[k].SetColors(UiSkin.Gold, UiSkin.Orange);
                else labels[k].SetColors(UiSkin.Cream, UiSkin.Muted);
            }
        }

        void Update()
        {
            if (labels.Count == 0) return;
            var sel = labels[index].Rect;
            float bob = Mathf.Round(Mathf.Sin(Time.unscaledTime * 8f) * 1.5f);
            cursor.rectTransform.anchoredPosition = new Vector2(-sel.sizeDelta.x * 0.5f - 4 + bob, sel.anchoredPosition.y - sel.sizeDelta.y * 0.5f);
            if (!Interactable) return;

            float y = GameInput.Move.y;
            repeat -= Time.unscaledDeltaTime;
            bool fresh = Mathf.Abs(lastY) < 0.5f;
            if (Mathf.Abs(y) > 0.5f && (fresh || repeat <= 0f))
            {
                Select(index + (y > 0f ? -1 : 1));
                repeat = fresh ? 0.35f : 0.12f;
            }
            lastY = y;

            var mouse = Mouse.current;
            if (mouse != null)
            {
                Vector2 mp = mouse.position.ReadValue();
                bool moved = (mp - lastMouse).sqrMagnitude > 1f;
                lastMouse = mp;
                for (int k = 0; k < labels.Count; k++)
                {
                    var rt = labels[k].Rect;
                    var hit = RectTransformUtility.RectangleContainsScreenPoint(rt, mp, null);
                    if (!hit) continue;
                    if (moved && k != index) Select(k);
                    if (mouse.leftButton.wasPressedThisFrame) { Select(k, false); Activate(); return; }
                }
            }

            if (GameInput.SubmitPressed) Activate();
        }

        void Activate()
        {
            GameEvents.Raise(GameEvent.UiSelect);
            actions[index]?.Invoke();
        }
    }
}
