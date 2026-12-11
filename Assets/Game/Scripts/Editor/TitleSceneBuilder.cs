using System.IO;
using System.Linq;
using Sunny.Animation;
using Sunny.FX;
using Sunny.Level;
using Sunny.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;

namespace Sunny.EditorTools
{
    /// <summary>Builds Title.unity: a looping Sunny Land meadow scrolling past Foxy, with the title UI on top.</summary>
    public static class TitleSceneBuilder
    {
        public const string ScenePath = "Assets/Scenes/Title.unity";
        const int Period = 48;
        const float Speed = 3.5f;

        [MenuItem("Tools/Sunny/Build Title")]
        public static void Build()
        {
            ProjectSetup.Run();
            ClipBuilder.BuildAll();
            var theme = ThemeFactory.Classic();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var light = new GameObject("Global Light 2D").AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Global;
            light.intensity = 1f;

            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 6.75f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = theme.skyColor;
            cam.transform.position = new Vector3(0f, 6.75f, -10f);
            camGo.AddComponent<AudioListener>();
            var ppc = camGo.AddComponent<PixelPerfectCamera>();
            ppc.assetsPPU = 16;
            ppc.refResolutionX = 384;
            ppc.refResolutionY = 216;

            // Background layers scroll slower than the ground for depth.
            Layer("Sky", theme.sky, -100, new Vector3(0f, 7.5f, 10f), 3, Speed * 0.08f);
            Layer("Hills", theme.hills, -90, new Vector3(0f, 3f + 7f - theme.hills.bounds.size.y * 0.5f, 9f), 6, Speed * 0.4f);

            // Ground strip: 3 periods wide, identical every Period cells so the wrap is invisible.
            var world = new GameObject("World");
            var grid = new GameObject("Grid");
            grid.transform.SetParent(world.transform, false);
            grid.AddComponent<Grid>();
            var tmGo = new GameObject("Ground");
            tmGo.transform.SetParent(grid.transform, false);
            var tm = tmGo.AddComponent<Tilemap>();
            tmGo.AddComponent<TilemapRenderer>();
            int x0 = -30, x1 = x0 + Period * 3;
            for (int x = x0; x < x1; x++)
                for (int y = -4; y < 3; y++)
                {
                    var sprite = y == 2 ? theme.ground[(int)TileSlot.Top] : theme.ground[(int)TileSlot.Fill];
                    var tile = AssetDatabase.LoadAssetAtPath<Tile>($"Assets/Game/Tiles/{sprite.name}.asset");
                    tm.SetTile(new Vector3Int(x, y, 0), tile);
                }
            var decor = new[] { ("tree", 6, -3), ("bush", 15, -3), ("pine", 27, -3), ("bush", 36, -3), ("rock", 42, -3) };
            for (int k = 0; k < 3; k++)
            {
                foreach (var (file, dx, order) in decor)
                    Sprite(world.transform, $"{ArtSheets.Root}Props/{file}.png", new Vector3(x0 + k * Period + dx + 0.5f, 3f, 1f), order);
                for (int i = 0; i < Period; i += 3)
                {
                    int h = (i * 7 + 3) % 5;
                    var flora = h < 3 ? theme.flowers[h % theme.flowers.Length] : theme.ferns[h % theme.ferns.Length];
                    var go = new GameObject(flora.name);
                    go.transform.SetParent(world.transform, false);
                    go.transform.position = new Vector3(x0 + k * Period + i + 0.5f, 3f, 0f);
                    var sr = go.AddComponent<SpriteRenderer>();
                    sr.sprite = flora;
                    sr.sortingOrder = 9;
                }
            }
            world.AddComponent<AutoScroll>().Configure(Speed, Period);

            // Foxy runs in place, slightly left of centre.
            var foxy = new GameObject("Foxy");
            foxy.transform.position = new Vector3(-6f, 3f, 0f);
            var fsr = foxy.AddComponent<SpriteRenderer>();
            fsr.sortingOrder = 10;
            var anim = foxy.AddComponent<SpriteAnimator>();
            EditorUtil.Set(anim, "startClip", ClipBuilder.Load("foxy-run"));
            foxy.transform.localScale = Vector3.one;

            var juice = new GameObject("Juice");
            var particles = juice.AddComponent<PixelParticles>();
            EditorUtil.Set(particles, "litMaterial", LevelSceneBuilder.LitSprite());
            EditorUtil.Set(particles, "glowMaterial", LevelSceneBuilder.GlowSprite());
            juice.AddComponent<AmbientParticles>();

            UiAssets.Systems(UiAssets.Bank().titleMusic, typeof(TitleScreen));

            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            EditorSceneManager.SaveScene(scene, ScenePath);
            var scenes = EditorBuildSettings.scenes.Where(s => s.path != ScenePath && !s.path.EndsWith("SampleScene.unity")).ToList();
            scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
            AssetDatabase.SaveAssets();
        }

        static void Layer(string name, Sprite sprite, int order, Vector3 pos, int tiles, float speed)
        {
            var go = new GameObject(name);
            go.transform.position = pos;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.size = new Vector2(sprite.bounds.size.x * tiles, sprite.bounds.size.y);
            sr.sortingOrder = order;
            go.AddComponent<AutoScroll>().Configure(speed, sprite.bounds.size.x);
        }

        static void Sprite(Transform parent, string path, Vector3 pos, int order)
        {
            var go = new GameObject(Path.GetFileNameWithoutExtension(path));
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = EditorUtil.Sprite(path, 0);
            sr.sortingOrder = order;
        }
    }
}
