using Sunny.Core;
using Sunny.Level;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;

namespace Sunny.EditorTools
{
    public static partial class LevelSceneBuilder
    {
        // ---------------------------------------------------------------- caves

        /// <summary>Back wall behind every cave cell, with stalactites, hanging vines and floor moss.</summary>
        static void BuildCaves(Context ctx, Transform root)
        {
            var layout = ctx.Layout;
            var theme = ctx.Theme;
            var gridGo = new GameObject("CaveGrid");
            gridGo.transform.SetParent(root, false);
            gridGo.AddComponent<Grid>();
            var back = MakeTilemap(gridGo.transform, "CaveBack", "Default", -20);
            back.color = new Color(0.82f, 0.8f, 0.92f);
            ctx.CaveBack = back;
            if (theme.caveBack == null) return;

            // Back wall also sits behind platforms and slope cells that are inside a cave.
            bool Cave(int x, int y) => layout.IsCaveBack(x, y)
                || (layout.IsOneWay(x, y) && (layout.IsCaveBack(x - 1, y) || layout.IsCaveBack(x + 1, y)
                                              || layout.IsCaveBack(x, y + 1) || layout.IsCaveBack(x, y - 1)))
                || (layout.SlopeAt(x, y) != SlopeKind.None && layout.IsCaveBack(x, y + 1));
            bool Solid(int x, int y) => layout.IsSolid(x, y) || layout.SlopeAt(x, y) != SlopeKind.None;

            for (int y = layout.Height - 1; y >= 0; y--)
            {
                for (int x = 0; x < layout.Width; x++)
                {
                    if (!Cave(x, y) || back.HasTile(new Vector3Int(x, y, 0))) continue;
                    Sprite sprite = theme.caveBack;
                    float h = Hash(x * 7, y * 13);
                    if (Solid(x, y + 1) && theme.stalactite.Length == 2 && h < 0.16f && Cave(x, y - 1))
                    {
                        back.SetTile(new Vector3Int(x, y, 0), TileFor(theme.stalactite[0], Tile.ColliderType.None));
                        back.SetTile(new Vector3Int(x, y - 1, 0), TileFor(theme.stalactite[1], Tile.ColliderType.None));
                        continue;
                    }
                    if (Solid(x, y + 1) && theme.hangingVine.Length == 3 && h < 0.3f && Cave(x, y - 1) && Cave(x, y - 2))
                    {
                        for (int i = 0; i < 3; i++)
                            back.SetTile(new Vector3Int(x, y - i, 0), TileFor(theme.hangingVine[i], Tile.ColliderType.None));
                        continue;
                    }
                    if (Solid(x, y - 1) && theme.caveFloorMoss.Length > 0 && h < 0.45f)
                        sprite = theme.caveFloorMoss[(int)(Hash(y, x) * theme.caveFloorMoss.Length) % theme.caveFloorMoss.Length];
                    else if (theme.caveBackVariants.Length > 0 && Hash(x * 3 + 1, y * 5 + 2) < 0.12f)
                        sprite = theme.caveBackVariants[(int)(Hash(x, y * 3) * theme.caveBackVariants.Length) % theme.caveBackVariants.Length];
                    back.SetTile(new Vector3Int(x, y, 0), TileFor(sprite, Tile.ColliderType.None));
                }
            }
        }

        static void RegisterCaveSpawners()
        {
            Spawners['T'] = (c, s) =>
            {
                if (c.CaveBack != null && c.Theme.torch != null)
                    c.CaveBack.SetTile(new Vector3Int(s.X, s.Y, 0), TileFor(c.Theme.torch, Tile.ColliderType.None));
                var go = new GameObject("TorchLight");
                go.transform.SetParent(c.Spawns, false);
                go.transform.position = c.Center(s);
                var light = go.AddComponent<Light2D>();
                light.lightType = Light2D.LightType.Point;
                light.pointLightOuterRadius = 5.5f;
                light.pointLightInnerRadius = 0.5f;
                light.falloffIntensity = 0.6f;
                light.color = new Color(1f, 0.62f, 0.3f);
                light.intensity = 1.2f;
                go.AddComponent<TorchLight>();
            };
            Spawners['R'] = (c, s) =>
            {
                if (c.CaveBack == null || c.Theme.ruinDoor.Length != 6) return;
                for (int row = 0; row < 3; row++)
                    for (int col = 0; col < 2; col++)
                        c.CaveBack.SetTile(new Vector3Int(s.X + col, s.Y + 2 - row, 0), TileFor(c.Theme.ruinDoor[row * 2 + col], Tile.ColliderType.None));
            };
        }

        // ---------------------------------------------------------------- flora

        /// <summary>Flowers and ferns on open grass; mushrooms on cave floors. Deterministic per cell.</summary>
        static void BuildFlora(Context ctx, Transform root)
        {
            var layout = ctx.Layout;
            var theme = ctx.Theme;
            var parent = new GameObject("Flora").transform;
            parent.SetParent(root, false);
            var occupied = new System.Collections.Generic.HashSet<(int, int)>();
            // Flowers may grow under floating pickups and around creatures, but not inside solid objects.
            foreach (var s in layout.Spawns)
                if ("^BKEHPR".IndexOf(s.Kind) >= 0) occupied.Add((s.X, s.Y));

            for (int x = 1; x < layout.Width - 1; x++)
            {
                for (int y = 1; y < layout.Height - 1; y++)
                {
                    if (!layout.IsSolid(x, y - 1) || layout.IsSolid(x, y) || layout.SlopeAt(x, y) != SlopeKind.None) continue;
                    if (layout.IsOneWay(x, y) || occupied.Contains((x, y))) continue;
                    bool cave = layout.IsCaveBack(x, y);
                    float h = Hash(x * 11 + 3, y * 17 + 5);
                    Sprite sprite = null;
                    if (cave)
                    {
                        if (theme.caveProps.Length > 0 && h < 0.18f) sprite = theme.caveProps[(int)(Hash(x, y) * theme.caveProps.Length) % theme.caveProps.Length];
                    }
                    else if (theme.flowers.Length > 0 && h < 0.3f)
                        sprite = theme.flowers[(int)(Hash(y * 3, x) * theme.flowers.Length) % theme.flowers.Length];
                    else if (theme.ferns.Length > 0 && h < 0.4f)
                        sprite = theme.ferns[(int)(Hash(y, x * 3) * theme.ferns.Length) % theme.ferns.Length];
                    if (sprite == null) continue;

                    var go = new GameObject(sprite.name);
                    go.transform.SetParent(parent, false);
                    float jitter = (Hash(x * 5, y * 9) - 0.5f) * 0.5f;
                    go.transform.position = new Vector3(x + 0.5f + jitter, y, 0f);
                    var sr = go.AddComponent<SpriteRenderer>();
                    sr.sprite = sprite;
                    sr.flipX = Hash(x * 2, y * 2) < 0.5f;
                    sr.sortingOrder = 9;
                }
            }
        }

        // ---------------------------------------------------------------- lighting

        static void BuildAmbience(Context ctx, Transform root)
        {
            var go = new GameObject("Ambience");
            go.transform.SetParent(root, false);
            var amb = go.AddComponent<Ambience>();
            EditorUtil.Set(amb, "sun", ctx.Sun);
            var lantern = ctx.Player != null ? ctx.Player.transform.Find("Lantern") : null;
            if (lantern != null) EditorUtil.Set(amb, "playerLight", lantern.GetComponent<Light2D>());

            foreach (var zone in CaveZones.Find(ctx.Layout))
            {
                var z = new GameObject("CaveZone") { layer = Layers.Id(Layers.Pickup) };
                z.transform.SetParent(go.transform, false);
                var box = z.AddComponent<BoxCollider2D>();
                box.isTrigger = true;
                box.offset = new Vector2((zone.MinX + zone.MaxX + 1) * 0.5f, (zone.MinY + zone.MaxY + 1) * 0.5f);
                box.size = new Vector2(zone.MaxX - zone.MinX + 1 - 0.6f, zone.MaxY - zone.MinY + 1);
                z.AddComponent<CaveZoneTrigger>();
            }
        }
    }
}
