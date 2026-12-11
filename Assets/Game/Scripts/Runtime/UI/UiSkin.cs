using UnityEngine;

namespace Sunny.UI
{
    /// <summary>Every sprite and colour the interface uses, in one editable asset.</summary>
    [CreateAssetMenu(menuName = "Sunny/UI Skin")]
    public sealed class UiSkin : ScriptableObject
    {
        public Sprite panel, button, buttonSelected, cursor, white;
        [Tooltip("HUD LIFE plank: index = hearts left (0..3)")]
        public Sprite[] lifeRows = new Sprite[4];
        [Tooltip("Trophy icons: None, Bronze, Silver, Gold")]
        public Sprite[] trophies = new Sprite[4];
        public Sprite starSlot, star, gem, carrot;
        public Material irisMaterial;

        public static readonly Color Outline = new Color32(34, 20, 24, 255);
        public static readonly Color Cream = new Color32(255, 236, 190, 255);
        public static readonly Color Gold = new Color32(255, 211, 78, 255);
        public static readonly Color Orange = new Color32(255, 122, 31, 255);
        public static readonly Color Muted = new Color32(200, 168, 120, 255);
        public static readonly Color Red = new Color32(255, 90, 80, 255);
    }
}
