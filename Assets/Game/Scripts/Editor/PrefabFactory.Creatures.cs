using Sunny.Animation;
using Sunny.Core;
using Sunny.Enemies;
using UnityEngine;

namespace Sunny.EditorTools
{
    public static partial class PrefabFactory
    {
        public static void BuildCreaturePrefabs()
        {
            Bat();
            WalkerEnemy("Ant", "ant-walk", new Vector2(1.45f, 0.9f), new Vector2(-0.12f, 0.45f), 3.2f, true, true);
            WalkerEnemy("Slug", "slug-crawl", new Vector2(1.6f, 0.75f), new Vector2(0f, 0.38f), 1.2f, false, true);
            WalkerEnemy("Beetle", "beetle-walk", new Vector2(1.35f, 1.25f), new Vector2(0f, 0.63f), 1.8f, true, false);
            Bee();
            Grasshopper();
            CritterPrefab("Bunny", "bunny-idle", "bunny-hop", new Vector2(0.9f, 1.1f), true, false, 1.2f, 6f);
            CritterPrefab("Squirrel", "squirrel-idle", "squirrel-run", new Vector2(1.4f, 0.9f), false, false, 2f, 8f);
        }

        static GameObject WalkerEnemy(string name, string clip, Vector2 size, Vector2 offset, float speed, bool facesLeft, bool stompable)
        {
            var go = new GameObject(name) { layer = Layers.Id(Layers.Enemy) };
            var anim = AddVisual(go, clip, 8);
            Body(go, RigidbodyType2D.Dynamic);
            var body = Box(go, size, offset, false);
            body.sharedMaterial = NoFriction();
            var hit = Hitbox(go, size + new Vector2(0.05f, 0.05f), offset + new Vector2(0f, 0.03f));
            var w = go.AddComponent<Walker>();
            EnemyCommon(w, anim, hit, facesLeft);
            EditorUtil.Set(w, "body", body);
            EditorUtil.Set(w, "speed", speed);
            EditorUtil.Set(w, "stompable", stompable);
            return EditorUtil.SavePrefab(go, Folder + name + ".prefab");
        }

        static GameObject Bat()
        {
            var go = new GameObject("Bat") { layer = Layers.Id(Layers.Enemy) };
            var anim = AddVisual(go, "bat-hang", 8);
            Body(go, RigidbodyType2D.Kinematic);
            var body = go.AddComponent<CircleCollider2D>();
            body.radius = 0.65f;
            body.isTrigger = true;
            var hb = EditorUtil.Child(go, "Hitbox");
            hb.layer = Layers.Id(Layers.Hazard);
            var hit = hb.AddComponent<CircleCollider2D>();
            hit.radius = 0.6f;
            hit.isTrigger = true;
            var b = go.AddComponent<Bat>();
            EnemyCommon(b, anim, hit, true);
            EditorUtil.Set(b, "hang", ClipBuilder.Load("bat-hang"));
            EditorUtil.Set(b, "fly", ClipBuilder.Load("bat-fly"));
            return EditorUtil.SavePrefab(go, Folder + "Bat.prefab");
        }

        static GameObject Bee()
        {
            var go = new GameObject("Bee") { layer = Layers.Id(Layers.Enemy) };
            var anim = AddVisual(go, "bee-fly", 8);
            Body(go, RigidbodyType2D.Kinematic);
            var body = go.AddComponent<CircleCollider2D>();
            body.radius = 0.6f;
            body.isTrigger = true;
            var hb = EditorUtil.Child(go, "Hitbox");
            hb.layer = Layers.Id(Layers.Hazard);
            var hit = hb.AddComponent<CircleCollider2D>();
            hit.radius = 0.6f;
            hit.isTrigger = true;
            var f = go.AddComponent<Flyer>();
            EnemyCommon(f, anim, hit, true);
            EditorUtil.Set(f, "hoverRadius", 1.6f);
            EditorUtil.Set(f, "hoverSpeed", 2f);
            EditorUtil.Set(f, "detectRange", 4f);
            EditorUtil.Set(f, "swoopSpeed", 8f);
            return EditorUtil.SavePrefab(go, Folder + "Bee.prefab");
        }

        static GameObject Grasshopper()
        {
            var go = new GameObject("Grasshopper") { layer = Layers.Id(Layers.Enemy) };
            var anim = AddVisual(go, "grasshopper-idle", 8);
            Body(go, RigidbodyType2D.Dynamic);
            var body = Box(go, new Vector2(1.5f, 1.2f), new Vector2(0f, 0.6f), false);
            body.sharedMaterial = NoFriction();
            var hit = Hitbox(go, new Vector2(1.5f, 1.25f), new Vector2(0f, 0.63f));
            var h = go.AddComponent<Hopper>();
            EnemyCommon(h, anim, hit, true);
            EditorUtil.Set(h, "body", body);
            EditorUtil.Set(h, "idle", ClipBuilder.Load("grasshopper-idle"));
            EditorUtil.Set(h, "jump", ClipBuilder.Load("grasshopper-jump"));
            EditorUtil.Set(h, "fall", ClipBuilder.Load("grasshopper-fall"));
            EditorUtil.Set(h, "interval", 1.3f);
            EditorUtil.Set(h, "hop", new Vector2(6f, 15f));
            EditorUtil.Set(h, "sitSize", new Vector2(1.5f, 1.25f));
            EditorUtil.Set(h, "sitOffset", new Vector2(0f, 0.63f));
            EditorUtil.Set(h, "leapSize", new Vector2(1.6f, 1.9f));
            EditorUtil.Set(h, "leapOffset", new Vector2(0f, 0.95f));
            return EditorUtil.SavePrefab(go, Folder + "Grasshopper.prefab");
        }

        static GameObject CritterPrefab(string name, string idle, string move, Vector2 size, bool hops, bool facesLeft, float wander, float flee)
        {
            var go = new GameObject(name) { layer = Layers.Id(Layers.Critter) };
            var anim = AddVisual(go, idle, 7);
            Body(go, RigidbodyType2D.Dynamic);
            var body = Box(go, size, new Vector2(0f, size.y * 0.5f), false);
            body.sharedMaterial = NoFriction();
            var c = go.AddComponent<Critter>();
            EditorUtil.Set(c, "visual", anim);
            EditorUtil.Set(c, "idle", ClipBuilder.Load(idle));
            EditorUtil.Set(c, "move", ClipBuilder.Load(move));
            EditorUtil.Set(c, "body", body);
            EditorUtil.Set(c, "hops", hops);
            EditorUtil.Set(c, "spriteFacesLeft", facesLeft);
            EditorUtil.Set(c, "wanderSpeed", wander);
            EditorUtil.Set(c, "fleeSpeed", flee);
            return EditorUtil.SavePrefab(go, Folder + name + ".prefab");
        }
    }
}
