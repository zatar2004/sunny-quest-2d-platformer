using UnityEngine;

namespace Sunny.Level
{
    /// <summary>The look of a level: terrain tiles, platforms, backgrounds and music.</summary>
    [CreateAssetMenu(menuName = "Sunny/Level Theme")]
    public sealed class LevelTheme : ScriptableObject
    {
        [Tooltip("3x3 terrain block in TileSlot order: TL, T, TR, L, Fill, R, BL, B, BR")]
        public Sprite[] ground = new Sprite[9];
        [Tooltip("Occasional replacements for the Fill slot, for texture")]
        public Sprite[] fillVariants = new Sprite[0];
        [Tooltip("Slope surface tiles, indexed by SlopeKind (index 0 unused)")]
        public Sprite[] slopeTops = new Sprite[7];
        [Tooltip("Tiles drawn under each slope cell, indexed by SlopeKind (index 0 unused)")]
        public Sprite[] slopeUnders = new Sprite[7];
        public Sprite oneWayLeft, oneWayMid, oneWayRight;
        public Sprite ladder;
        public Sprite[] grassTufts = new Sprite[0];
        public Sprite sky, hills;

        [Header("Caves")]
        public Sprite caveBack;
        public Sprite[] caveBackVariants = new Sprite[0];
        public Sprite[] caveFloorMoss = new Sprite[0];
        [Tooltip("Stalactite: ceiling piece, tip below it")]
        public Sprite[] stalactite = new Sprite[0];
        [Tooltip("Hanging vine, top to bottom")]
        public Sprite[] hangingVine = new Sprite[0];
        public Sprite torch;
        [Tooltip("2 wide x 3 tall ruin doorway, rows top to bottom")]
        public Sprite[] ruinDoor = new Sprite[0];

        [Header("Flora")]
        public Sprite[] flowers = new Sprite[0];
        public Sprite[] ferns = new Sprite[0];
        public Sprite[] caveProps = new Sprite[0];
        public Color skyColor = new Color(0.32f, 0.85f, 0.97f);
        public AudioClip music;
    }
}
