using UnityEngine;
using UnityEngine.UI;

namespace Sunny.UI
{
    /// <summary>A UI label drawn with <see cref="PixelFont"/>: crisp, outlined, sized in art pixels.</summary>
    [RequireComponent(typeof(RawImage))]
    public sealed class PixelText : MonoBehaviour
    {
        [SerializeField] string text = "";
        [SerializeField] Color top = Color.white;
        [SerializeField] Color bottom = Color.white;
        [SerializeField] Color outline = new Color32(34, 20, 24, 255);
        [SerializeField] bool shadow = true;
        [SerializeField, Min(1)] int scale = 1;
        [Tooltip("Thicker strokes; used automatically from scale 3 up")]
        [SerializeField] bool bold;

        RawImage image;
        Texture2D texture;
        bool dirty = true;

        public string Text { get => text; set { if (value == text) return; text = value; dirty = true; Refresh(); } }
        public int Scale { get => scale; set { scale = Mathf.Max(1, value); dirty = true; Refresh(); } }
        public RectTransform Rect => (RectTransform)transform;

        public void SetColors(Color topColor, Color bottomColor)
        {
            if (topColor == top && bottomColor == bottom) return;
            top = topColor;
            bottom = bottomColor;
            dirty = true;
            Refresh();
        }

        public void SetColor(Color c) => SetColors(c, c);

        public void Configure(string value, Color topColor, Color bottomColor, int textScale, bool withShadow = true)
        {
            text = value;
            top = topColor;
            bottom = bottomColor;
            scale = Mathf.Max(1, textScale);
            shadow = withShadow;
            bold = scale >= 3;
            dirty = true;
            Refresh();
        }

        void Awake() => Refresh();

        void OnDestroy()
        {
            if (texture != null) Destroy(texture);
        }

        void Refresh()
        {
            if (!dirty) return;
            if (image == null) image = GetComponent<RawImage>();
            if (texture != null) Destroy(texture);
            texture = PixelFont.Render(text, top, bottom, outline, shadow, bold);
            image.texture = texture;
            image.raycastTarget = false;
            Rect.sizeDelta = new Vector2(texture.width, texture.height) * scale;
            dirty = false;
        }
    }
}
