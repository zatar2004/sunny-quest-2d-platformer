using UnityEngine;
using UnityEngine.UI;

namespace Sunny.UI
{
    /// <summary>
    /// Overlay canvas whose unit is one art pixel: the scale factor is the largest whole number that fits
    /// 384x216 on screen, so every UI pixel is a clean square at any resolution.
    /// </summary>
    [RequireComponent(typeof(Canvas), typeof(CanvasScaler))]
    public sealed class PixelCanvas : MonoBehaviour
    {
        public const int RefWidth = 384;
        public const int RefHeight = 216;

        CanvasScaler scaler;

        public static PixelCanvas Create(string name, int sortingOrder, Transform parent = null)
        {
            var go = new GameObject(name, typeof(RectTransform));
            if (parent != null) go.transform.SetParent(parent, false);
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;
            canvas.pixelPerfect = true;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            scaler.referencePixelsPerUnit = 16f;
            return go.AddComponent<PixelCanvas>();
        }

        public RectTransform Root => (RectTransform)transform;

        void Awake()
        {
            scaler = GetComponent<CanvasScaler>();
            Apply();
        }

        void Update() => Apply();

        void Apply()
        {
            float s = PixelScale.For(Screen.width, Screen.height, RefWidth, RefHeight);
            if (!Mathf.Approximately(scaler.scaleFactor, s)) scaler.scaleFactor = s;
        }
    }
}
