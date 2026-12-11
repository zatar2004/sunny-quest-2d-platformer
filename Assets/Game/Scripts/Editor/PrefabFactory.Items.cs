using Sunny.Core;
using Sunny.Items;
using Sunny.Level;
using UnityEngine;

namespace Sunny.EditorTools
{
    public static partial class PrefabFactory
    {
        public static void BuildItemPrefabs()
        {
            Pickup("Gem", ItemKind.Gem, "gem-spin", 0.4f, 1f);
            Pickup("Cherry", ItemKind.Cherry, "cherry-bob", 0.5f, 1f);
            Pickup("Star", ItemKind.Star, "star-spin", 0.65f, 1.5f);
            Pickup("FirePowerUp", ItemKind.Fire, "carrot-bob", 0.5f, 1.2f);
            Crate();
            Checkpoint();
            Goal();
        }

        static GameObject Pickup(string name, ItemKind kind, string clip, float radius, float scale)
        {
            var go = new GameObject(name) { layer = Layers.Id(Layers.Pickup) };
            var anim = AddVisual(go, clip, 5);
            anim.transform.localScale = Vector3.one * scale;
            var c = go.AddComponent<CircleCollider2D>();
            c.radius = radius;
            c.isTrigger = true;
            var col = go.AddComponent<Collectible>();
            col.kind = kind;
            EditorUtil.Set(col, "visual", anim.transform);
            EditorUtil.Set(col, "pickupFx", ClipBuilder.Load("fx-item"));
            return EditorUtil.SavePrefab(go, Folder + name + ".prefab");
        }

        static GameObject Crate()
        {
            var go = new GameObject("Crate") { layer = Layers.Id(Layers.Pickup) };
            var sensor = Box(go, new Vector2(2.3f, 2.3f), new Vector2(0f, 1.1f), true);
            var solid = EditorUtil.Child(go, "Solid");
            solid.layer = Layers.Id(Layers.Ground);
            Box(solid, new Vector2(2f, 2f), new Vector2(0f, 1f), false);
            var sr = solid.AddComponent<SpriteRenderer>();
            sr.sprite = EditorUtil.Sprite(ArtSheets.Root + "Props/big-crate.png", 0);
            sr.sortingOrder = 3;
            var crate = go.AddComponent<Crate>();
            EditorUtil.Set(crate, "gemPrefab", Load<Collectible>("Gem"));
            EditorUtil.Set(crate, "breakFx", ClipBuilder.Load("fx-item"));
            return EditorUtil.SavePrefab(go, Folder + "Crate.prefab");
        }

        static GameObject Checkpoint()
        {
            var go = new GameObject("Checkpoint") { layer = Layers.Id(Layers.Pickup) };
            Box(go, new Vector2(1.2f, 2.5f), new Vector2(0f, 1.25f), true);
            var lever = EditorUtil.Child(go, "Lever");
            var sr = lever.AddComponent<SpriteRenderer>();
            sr.sprite = EditorUtil.Sprite(ArtSheets.Root + "Props/crank-down.png", 0);
            sr.sortingOrder = 2;
            lever.transform.localScale = Vector3.one * 1.5f;
            var cp = go.AddComponent<Checkpoint>();
            EditorUtil.Set(cp, "lever", sr);
            EditorUtil.Set(cp, "activeSprite", EditorUtil.Sprite(ArtSheets.Root + "Props/crank-up.png", 0));
            EditorUtil.Set(cp, "activateFx", ClipBuilder.Load("fx-item"));
            return EditorUtil.SavePrefab(go, Folder + "Checkpoint.prefab");
        }

        /// <summary>The goal is a house; its own door (about 0.58 units left of the house centre) is the trigger.</summary>
        static GameObject Goal()
        {
            var go = new GameObject("Goal") { layer = Layers.Id(Layers.Pickup) };
            Box(go, new Vector2(1.4f, 2f), new Vector2(0f, 1f), true);
            var house = EditorUtil.Child(go, "House");
            var sr = house.AddComponent<SpriteRenderer>();
            sr.sprite = EditorUtil.Sprite(ArtSheets.Root + "Props/house.png", 0);
            sr.sortingOrder = -6;
            house.transform.localPosition = new Vector3(0.58f, 0f, 0f);
            var goal = go.AddComponent<Goal>();
            EditorUtil.Set(goal, "celebrateFx", ClipBuilder.Load("fx-item"));
            return EditorUtil.SavePrefab(go, Folder + "Goal.prefab");
        }
    }
}
