using Sunny.Level;
using UnityEditor;
using UnityEngine;

namespace Sunny.EditorTools
{
    public static class ThemeFactory
    {
        public const string ThemesFolder = "Assets/Game/Themes/";

        /// <summary>Classic Sunny Land terrain. Tile index = row * 25 + col in tileset.png.</summary>
        public static LevelTheme Classic()
        {
            var t = EditorUtil.LoadOrCreate<LevelTheme>(ThemesFolder + "ClassicTheme.asset");
            string ts = ArtSheets.Tileset;
            int I(int col, int row) => row * 25 + col;
            t.ground = new[]
            {
                EditorUtil.Sprite(ts, I(1, 1)), EditorUtil.Sprite(ts, I(3, 1)), EditorUtil.Sprite(ts, I(5, 1)),
                EditorUtil.Sprite(ts, I(1, 3)), EditorUtil.Sprite(ts, I(3, 3)), EditorUtil.Sprite(ts, I(5, 3)),
                EditorUtil.Sprite(ts, I(1, 5)), EditorUtil.Sprite(ts, I(3, 5)), EditorUtil.Sprite(ts, I(5, 5)),
            };
            t.fillVariants = new[] { EditorUtil.Sprite(ts, I(7, 7)) };
            // SlopeKind order: None, SteepUp, SteepDown, GentleUpLow, GentleUpHigh, GentleDownHigh, GentleDownLow
            t.slopeTops = new[]
            {
                null, EditorUtil.Sprite(ts, I(20, 4)), EditorUtil.Sprite(ts, I(22, 4)),
                EditorUtil.Sprite(ts, I(19, 1)), EditorUtil.Sprite(ts, I(20, 1)),
                EditorUtil.Sprite(ts, I(22, 1)), EditorUtil.Sprite(ts, I(23, 1)),
            };
            t.slopeUnders = new[]
            {
                null, EditorUtil.Sprite(ts, I(20, 5)), EditorUtil.Sprite(ts, I(22, 5)),
                EditorUtil.Sprite(ts, I(19, 2)), EditorUtil.Sprite(ts, I(20, 2)),
                EditorUtil.Sprite(ts, I(22, 2)), EditorUtil.Sprite(ts, I(23, 2)),
            };
            t.oneWayLeft = EditorUtil.Sprite(ts, I(15, 14));
            t.oneWayMid = EditorUtil.Sprite(ts, I(17, 14));
            t.oneWayRight = EditorUtil.Sprite(ts, I(19, 14));
            t.ladder = EditorUtil.Sprite(ts, I(7, 10));
            t.grassTufts = new[] { EditorUtil.Sprite(ts, I(1, 7)), EditorUtil.Sprite(ts, I(3, 7)) };
            string props = ArtSheets.Root + "Props/";
            t.caveBack = EditorUtil.Sprite(ts, I(21, 18));
            t.caveBackVariants = new[] { EditorUtil.Sprite(ts, I(18, 16)), EditorUtil.Sprite(ts, I(19, 16)), EditorUtil.Sprite(ts, I(19, 18)), EditorUtil.Sprite(ts, I(17, 16)) };
            t.caveFloorMoss = new[] { EditorUtil.Sprite(ts, I(10, 18)), EditorUtil.Sprite(ts, I(11, 18)), EditorUtil.Sprite(ts, I(12, 18)) };
            t.stalactite = new[] { EditorUtil.Sprite(ts, I(11, 13)), EditorUtil.Sprite(ts, I(11, 14)) };
            t.hangingVine = new[] { EditorUtil.Sprite(ts, I(9, 13)), EditorUtil.Sprite(ts, I(9, 14)), EditorUtil.Sprite(ts, I(9, 15)) };
            t.torch = EditorUtil.Sprite(ts, I(17, 20));
            t.ruinDoor = new[]
            {
                EditorUtil.Sprite(ts, I(14, 16)), EditorUtil.Sprite(ts, I(15, 16)),
                EditorUtil.Sprite(ts, I(14, 17)), EditorUtil.Sprite(ts, I(15, 17)),
                EditorUtil.Sprite(ts, I(14, 18)), EditorUtil.Sprite(ts, I(15, 18)),
            };
            t.flowers = new[]
            {
                EditorUtil.Sprite(props + "flower-pink.png", 0), EditorUtil.Sprite(props + "flower-yellow.png", 0),
                EditorUtil.Sprite(props + "flower-white.png", 0), EditorUtil.Sprite(props + "flower-violet.png", 0),
                EditorUtil.Sprite(props + "flower-cluster.png", 0),
            };
            t.ferns = new[] { EditorUtil.Sprite(props + "fern-1.png", 0), EditorUtil.Sprite(props + "fern-2.png", 0) };
            t.caveProps = new[] { EditorUtil.Sprite(props + "shrooms.png", 0) };
            t.sky = EditorUtil.Sprite(ArtSheets.Root + "Backgrounds/Classic/back.png", 0);
            t.hills = EditorUtil.Sprite(ArtSheets.Root + "Backgrounds/Classic/middle.png", 0);
            t.skyColor = new Color32(78, 222, 248, 255);
            t.music = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Music/level-loop.ogg");
            EditorUtility.SetDirty(t);
            AssetDatabase.SaveAssets();
            return t;
        }
    }
}
