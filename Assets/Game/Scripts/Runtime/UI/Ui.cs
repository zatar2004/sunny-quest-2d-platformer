using UnityEngine;
using UnityEngine.UI;

namespace Sunny.UI
{
    /// <summary>Small helpers to build pixel UI from code. All sizes and offsets are in art pixels.</summary>
    public static class Ui
    {
        public static RectTransform Node(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        /// <summary>Anchor and pivot at the same normalised point, then offset in pixels.</summary>
        public static T Place<T>(T c, Vector2 anchor, Vector2 offset) where T : Component
        {
            var rt = (RectTransform)c.transform;
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = anchor;
            rt.anchoredPosition = new Vector2(Mathf.Round(offset.x), Mathf.Round(offset.y));
            return c;
        }

        public static RectTransform Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            return rt;
        }

        public static Image Image(string name, Transform parent, Sprite sprite, Vector2 size, bool sliced = false)
        {
            var img = Node(name, parent).gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.type = sliced ? UnityEngine.UI.Image.Type.Sliced : UnityEngine.UI.Image.Type.Simple;
            img.pixelsPerUnitMultiplier = 1f;
            img.raycastTarget = false;
            img.preserveAspect = !sliced;
            img.rectTransform.sizeDelta = size == Vector2.zero && sprite != null ? sprite.rect.size : size;
            return img;
        }

        public static Image Overlay(Transform parent, Sprite white, Color color)
        {
            var img = Image("Dim", parent, white, Vector2.zero, true);
            img.color = color;
            Stretch(img.rectTransform);
            return img;
        }

        public static PixelText Text(string name, Transform parent, string text, Color top, Color bottom, int scale = 1)
        {
            var rt = Node(name, parent);
            rt.gameObject.AddComponent<RawImage>();
            var t = rt.gameObject.AddComponent<PixelText>();
            t.Configure(text, top, bottom, scale);
            return t;
        }

        public static PixelText Text(string name, Transform parent, string text, Color color, int scale = 1) =>
            Text(name, parent, text, color, color, scale);
    }
}
