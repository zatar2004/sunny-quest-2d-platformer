using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Sunny.Core;
using Sunny.FX;
using Sunny.Level;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;
using Object = UnityEngine.Object;

namespace Sunny.EditorTools
{
    /// <summary>Turns a text level (Assets/Game/Levels/*.txt) into a regular, editable Unity scene.</summary>
    public static partial class LevelSceneBuilder
    {
        public const string LevelsFolder = "Assets/Game/Levels/";
        public const string TilesFolder = "Assets/Game/Tiles/";

        public sealed class Context
        {
            public LevelLayout Layout;
            public LevelTheme Theme;
            public Transform Spawns;
            public GameObject Player;
            public Tilemap CaveBack;
            public Light2D Sun;
            public readonly Dictionary<char, int> KindIndex = new Dictionary<char, int>();

            /// <summary>World position of a cell's bottom-centre (where a sprite with feet pivot stands).</summary>
            public Vector3 Feet(Spawn s) => new Vector3(s.X + 0.5f, s.Y, 0f);
            public Vector3 Center(Spawn s) => new Vector3(s.X + 0.5f, s.Y + 0.5f, 0f);

            /// <summary>0-based index of this spawn among spawns of the same kind (left to right).</summary>
            public int NextIndex(char kind)
            {
                KindIndex.TryGetValue(kind, out int i);
                KindIndex[kind] = i + 1;
                return i;
            }
        }

        static readonly Dictionary<char, Action<Context, Spawn>> Spawners = new Dictionary<char, Action<Context, Spawn>>();

        [MenuItem("Tools/Sunny/Build Level 01")]
        public static void BuildLevel01() => Build("level01", "Sunny Meadow", "Assets/Scenes/Level01.unity", ThemeFactory.Classic(), "Title");

        public static void Build(string levelId, string displayName, string scenePath, LevelTheme theme, string nextScene)
        {
            ProjectSetup.Run();
            ClipBuilder.BuildAll();
            RegisterSpawners();

            var layout = LevelLayout.Parse(File.ReadAllText(LevelsFolder + levelId + ".txt"));
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var ctx = new Context { Layout = layout, Theme = theme };

            var root = new GameObject("Level");
            var info = root.AddComponent<LevelInfo>();
            info.levelId = levelId;
            info.displayName = displayName;
            info.width = layout.Width;
            info.height = layout.Height;
            info.nextScene = nextScene;
            info.totalGems = layout.Spawns.Count(s => s.Kind == 'G') + layout.Spawns.Count(s => s.Kind == 'B') * CrateGemCount;

            ctx.Sun = BuildLight();
            BuildTerrain(ctx, root.transform);
            BuildCaves(ctx, root.transform);
            BuildWalls(ctx, root.transform);

            ctx.Spawns = new GameObject("Spawns").transform;
            ctx.Spawns.SetParent(root.transform, false);
            var player = layout.Spawns.Single(s => s.Kind == LevelLayout.PlayerStart);
            Spawners['P'](ctx, player);
            var missing = new HashSet<char>();
            foreach (var s in layout.Spawns)
            {
                if (s.Kind == 'P') continue;
                if (Spawners.TryGetValue(s.Kind, out var make)) make(ctx, s);
                else missing.Add(s.Kind);
            }
            if (missing.Count > 0) Debug.LogWarning($"Level {levelId}: no builder yet for '{string.Join("', '", missing)}'");

            BuildFlora(ctx, root.transform);
            var cam = BuildCamera(ctx);
            BuildBackground(ctx, cam.transform);
            BuildAmbience(ctx, root.transform);
            BuildJuice(ctx, cam);
            BuildSystems(ctx, info);

            Directory.CreateDirectory(Path.GetDirectoryName(scenePath));
            EditorSceneManager.SaveScene(scene, scenePath);
            AddToBuildSettings(scenePath);
            AssetDatabase.SaveAssets();
            Debug.Log($"Built {scenePath}: {layout.Width}x{layout.Height}, {layout.Spawns.Count} spawns, {info.totalGems} gems");
        }

        /// <summary>Extra scene systems (session, HUD, audio) added by later features.</summary>
        static partial void BuildSystems(Context ctx, LevelInfo info);

        const int CrateGemCount = 5;

        // ---------------------------------------------------------------- terrain

        static void BuildTerrain(Context ctx, Transform root)
        {
            var layout = ctx.Layout;
            var gridGo = new GameObject("Grid");
            gridGo.transform.SetParent(root, false);
            gridGo.AddComponent<Grid>();

            var ground = MakeTilemap(gridGo.transform, "Ground", Layers.Ground, 0);
            var oneWay = MakeTilemap(gridGo.transform, "OneWay", Layers.OneWay, 0);
            var decor = MakeTilemap(gridGo.transform, "Decor", "Default", 11);

            bool Solid(int x, int y) => x < 0 || x >= layout.Width || y < 0 || layout.IsSolid(x, y);
            bool Terrain(int x, int y) => Solid(x, y) || layout.SlopeAt(x, y) != SlopeKind.None;
            var occupied = new HashSet<(int, int)>(layout.Spawns.Select(s => (s.X, s.Y)));
            var slopePaths = new List<Vector2[]>();

            for (int y = 0; y < layout.Height; y++)
            {
                for (int x = 0; x < layout.Width; x++)
                {
                    var cell = new Vector3Int(x, y, 0);
                    var slope = layout.SlopeAt(x, y);
                    if (slope != SlopeKind.None)
                    {
                        ground.SetTile(cell, TileFor(ctx.Theme.slopeTops[(int)slope], Tile.ColliderType.None));
                        slopePaths.Add(SlopeShapes.Outline(slope).Select(p => new Vector2(x + p.x, y + p.y)).ToArray());
                    }
                    else if (layout.IsSolid(x, y))
                    {
                        var above = layout.SlopeAt(x, y + 1);
                        Sprite sprite;
                        if (above != SlopeKind.None)
                        {
                            sprite = ctx.Theme.slopeUnders[(int)above];
                        }
                        else
                        {
                            var slot = AutoTile.Pick(Terrain(x, y + 1), Solid(x, y - 1), Terrain(x - 1, y), Terrain(x + 1, y));
                            sprite = ctx.Theme.ground[(int)slot];
                            var variants = ctx.Theme.fillVariants;
                            if (slot == TileSlot.Fill && variants.Length > 0 && Solid(x, y + 2) && Hash(x * 3, y * 7) < 0.14f)
                                sprite = variants[(int)(Hash(y, x * 5) * variants.Length) % variants.Length];
                        }
                        ground.SetTile(cell, TileFor(sprite, Tile.ColliderType.Grid));
                        bool surface = !Terrain(x, y + 1) && y + 1 < layout.Height && !layout.IsOneWay(x, y + 1) && !layout.IsCaveBack(x, y + 1);
                        if (surface && !occupied.Contains((x, y + 1)) && ctx.Theme.grassTufts.Length > 0 && Hash(x, y) < 0.4f)
                        {
                            var tuft = ctx.Theme.grassTufts[(int)(Hash(y, x) * ctx.Theme.grassTufts.Length) % ctx.Theme.grassTufts.Length];
                            decor.SetTile(new Vector3Int(x, y + 1, 0), TileFor(tuft, Tile.ColliderType.None));
                        }
                    }
                    else if (layout.IsOneWay(x, y))
                    {
                        bool l = layout.IsOneWay(x - 1, y), r = layout.IsOneWay(x + 1, y);
                        var sprite = l && r ? ctx.Theme.oneWayMid : !l && r ? ctx.Theme.oneWayLeft : l && !r ? ctx.Theme.oneWayRight : ctx.Theme.oneWayMid;
                        oneWay.SetTile(cell, TileFor(sprite, Tile.ColliderType.Grid));
                    }
                }
            }

            if (slopePaths.Count > 0)
            {
                // Slope triangles merge into the ground's composite collider, so the surface is seamless.
                var slopes = new GameObject("Slopes") { layer = ground.gameObject.layer };
                slopes.transform.SetParent(ground.transform, false);
                var poly = slopes.AddComponent<PolygonCollider2D>();
                poly.pathCount = slopePaths.Count;
                for (int i = 0; i < slopePaths.Count; i++) poly.SetPath(i, slopePaths[i]);
                poly.compositeOperation = Collider2D.CompositeOperation.Merge;
            }

            AddSolidCollider(ground.gameObject, false);
            AddSolidCollider(oneWay.gameObject, true);
        }

        static Tilemap MakeTilemap(Transform parent, string name, string layer, int order)
        {
            var go = new GameObject(name) { layer = LayerMask.NameToLayer(layer) };
            go.transform.SetParent(parent, false);
            var tm = go.AddComponent<Tilemap>();
            var r = go.AddComponent<TilemapRenderer>();
            r.sortingOrder = order;
            r.mode = TilemapRenderer.Mode.Chunk;
            return tm;
        }

        static void AddSolidCollider(GameObject go, bool oneWay)
        {
            var rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Static;
            var tc = go.AddComponent<TilemapCollider2D>();
            tc.compositeOperation = Collider2D.CompositeOperation.Merge;
            var comp = go.AddComponent<CompositeCollider2D>();
            comp.geometryType = CompositeCollider2D.GeometryType.Polygons;
            comp.generationType = CompositeCollider2D.GenerationType.Synchronous;
            if (oneWay)
            {
                comp.usedByEffector = true;
                var eff = go.AddComponent<PlatformEffector2D>();
                eff.useOneWay = true;
                eff.surfaceArc = 160f;
                eff.useSideFriction = false;
            }
        }

        static Tile TileFor(Sprite sprite, Tile.ColliderType collider)
        {
            Directory.CreateDirectory(TilesFolder);
            string path = $"{TilesFolder}{sprite.name}{(collider == Tile.ColliderType.None ? "_deco" : "")}.asset";
            var tile = AssetDatabase.LoadAssetAtPath<Tile>(path);
            if (tile == null)
            {
                tile = ScriptableObject.CreateInstance<Tile>();
                AssetDatabase.CreateAsset(tile, path);
            }
            tile.sprite = sprite;
            tile.colliderType = collider;
            EditorUtility.SetDirty(tile);
            return tile;
        }

        static float Hash(int a, int b)
        {
            unchecked
            {
                uint h = (uint)(a * 73856093) ^ (uint)(b * 19349663) ^ 0x9E3779B9u;
                h ^= h >> 13; h *= 0x5bd1e995; h ^= h >> 15;
                return (h & 0xFFFF) / 65536f;
            }
        }

        static void BuildWalls(Context ctx, Transform root)
        {
            var walls = new GameObject("Walls") { layer = Layers.Id(Layers.Ground) };
            walls.transform.SetParent(root, false);
            float h = ctx.Layout.Height + 30f;
            foreach (float x in new[] { -0.5f, ctx.Layout.Width + 0.5f })
            {
                var box = walls.AddComponent<BoxCollider2D>();
                box.offset = new Vector2(x, h * 0.5f - 5f);
                box.size = new Vector2(1f, h);
            }
        }

        // ---------------------------------------------------------------- scene pieces

        static Light2D BuildLight()
        {
            var go = new GameObject("Global Light 2D");
            var light = go.AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Global;
            light.intensity = 1f;
            light.color = Color.white;
            return light;
        }

        static Camera BuildCamera(Context ctx)
        {
            var go = new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = go.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 6.75f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = ctx.Theme.skyColor;
            cam.nearClipPlane = -50f;
            cam.farClipPlane = 50f;
            go.AddComponent<AudioListener>();
            var ppc = go.AddComponent<PixelPerfectCamera>();
            ppc.assetsPPU = ArtImporter.PixelsPerUnit;
            ppc.refResolutionX = 384;
            ppc.refResolutionY = 216;
            ppc.gridSnapping = PixelPerfectCamera.GridSnapping.None;
            ppc.cropFrame = PixelPerfectCamera.CropFrame.None;
            var rig = go.AddComponent<CameraRig>();
            EditorUtil.Set(rig, "target", ctx.Player != null ? ctx.Player.transform : null);
            EditorUtil.Set(rig, "levelMin", new Vector2(0f, 0f));
            EditorUtil.Set(rig, "levelMax", new Vector2(ctx.Layout.Width, ctx.Layout.Height + 3f));
            if (ctx.Player != null)
                go.transform.position = new Vector3(ctx.Player.transform.position.x, ctx.Player.transform.position.y + 1.5f, -10f);
            return cam;
        }

        static void BuildBackground(Context ctx, Transform cam)
        {
            var parent = new GameObject("Background").transform;
            Vector3 camPos = cam.position;
            if (ctx.Theme.sky != null)
            {
                float w = ctx.Theme.sky.bounds.size.x, h = ctx.Theme.sky.bounds.size.y;
                var sky = TiledSprite(parent, "Sky", ctx.Theme.sky, new Vector2(w * 3f, h), -100);
                sky.transform.position = new Vector3(camPos.x, camPos.y + 0.5f, 10f);
                sky.AddComponent<Parallax>().Configure(0.92f, 0.9f, w);
            }
            if (ctx.Theme.hills != null)
            {
                float w = ctx.Theme.hills.bounds.size.x, h = ctx.Theme.hills.bounds.size.y;
                var hills = TiledSprite(parent, "Hills", ctx.Theme.hills, new Vector2(w * 6f, h), -90);
                // Hill tops sit a little above the ground the player starts on.
                float groundTop = ctx.Player != null ? ctx.Player.transform.position.y : 4f;
                hills.transform.position = new Vector3(camPos.x, groundTop + 7f - h * 0.5f, 9f);
                hills.AddComponent<Parallax>().Configure(0.6f, 0.35f, w);
            }
        }

        static GameObject TiledSprite(Transform parent, string name, Sprite sprite, Vector2 size, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.tileMode = SpriteTileMode.Continuous;
            sr.size = size;
            sr.sortingOrder = order;
            return go;
        }

        static void AddToBuildSettings(string scenePath)
        {
            var scenes = EditorBuildSettings.scenes.ToList();
            if (scenes.Any(s => s.path == scenePath)) return;
            scenes.Add(new EditorBuildSettingsScene(scenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        // ---------------------------------------------------------------- spawns

        static void RegisterSpawners()
        {
            Spawners.Clear();
            Spawners['P'] = (ctx, s) =>
            {
                var prefab = PrefabFactory.Player();
                var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                go.transform.position = ctx.Feet(s);
                ctx.Player = go;
            };
            Spawners['H'] = BuildLadderSegment;
            foreach (var (ch, file) in new[] { ('t', "tree"), ('n', "pine"), ('b', "bush"), ('r', "rock"), ('m', "shrooms"), ('h', "house") })
                Spawners[ch] = (ctx, s) => Decor(ctx, s, file);
            RegisterCaveSpawners();
            RegisterGameplaySpawners();
        }

        /// <summary>Enemies, pickups and other gameplay spawns registered by later features.</summary>
        static partial void RegisterGameplaySpawners();

        static void Decor(Context ctx, Spawn s, string file)
        {
            var sprite = EditorUtil.Sprite($"{ArtSheets.Root}Props/{file}.png", 0);
            var go = new GameObject($"Decor_{file}");
            go.transform.SetParent(ctx.Spawns, false);
            go.transform.position = ctx.Feet(s) + new Vector3(0f, 0f, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = file == "house" ? -6 : -3;
        }

        /// <summary>A ladder is one object per vertical run of 'H'; its trigger reaches one cell above the run.</summary>
        static void BuildLadderSegment(Context ctx, Spawn s)
        {
            var layout = ctx.Layout;
            bool IsLadder(int x, int y) => layout.Spawns.Any(o => o.Kind == 'H' && o.X == x && o.Y == y);
            if (IsLadder(s.X, s.Y - 1)) return; // only the bottom cell builds the run
            int top = s.Y;
            while (IsLadder(s.X, top + 1)) top++;
            int n = top - s.Y + 1;

            var go = new GameObject("Ladder") { layer = Layers.Id(Layers.Pickup) };
            go.transform.SetParent(ctx.Spawns, false);
            go.transform.position = new Vector3(s.X + 0.5f, s.Y + n * 0.5f, 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = ctx.Theme.ladder;
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.size = new Vector2(1f, n);
            sr.sortingOrder = -1;
            var box = go.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(0.5f, n + 1f);
            box.offset = new Vector2(0f, 0.5f);
            go.AddComponent<Ladder>();
        }
    }
}
