using Sunny.Animation;
using Sunny.Combat;
using Sunny.Core;
using Sunny.Enemies;
using UnityEditor;
using UnityEngine;

namespace Sunny.EditorTools
{
    public static partial class PrefabFactory
    {
        static partial void ExtendPlayer(GameObject go)
        {
            var visual = go.transform.Find("Visual").GetComponent<SpriteRenderer>();
            var health = go.AddComponent<PlayerHealth>();
            EditorUtil.Set(health, "visual", visual);
            var combat = go.AddComponent<PlayerCombat>();
            EditorUtil.Set(combat, "fireballPrefab", Load<Fireball>("Fireball"));
            ExtendPlayerItems(go);
        }

        static partial void ExtendPlayerItems(GameObject go);

        static T Load<T>(string name) where T : Component =>
            AssetDatabase.LoadAssetAtPath<GameObject>(Folder + name + ".prefab")?.GetComponent<T>();

        public static GameObject Prefab(string name) => AssetDatabase.LoadAssetAtPath<GameObject>(Folder + name + ".prefab");

        /// <summary>Builds every gameplay prefab in dependency order.</summary>
        public static void BuildCombatPrefabs()
        {
            Fireball();
            PiranhaSeed();
            Spikes();
            Opossum();
            Eagle();
            Frog();
            Piranha();
        }

        static BoxCollider2D Box(GameObject go, Vector2 size, Vector2 offset, bool trigger)
        {
            var b = go.AddComponent<BoxCollider2D>();
            b.size = size;
            b.offset = offset;
            b.isTrigger = trigger;
            return b;
        }

        static Collider2D Hitbox(GameObject root, Vector2 size, Vector2 offset)
        {
            var hb = EditorUtil.Child(root, "Hitbox");
            hb.layer = Layers.Id(Layers.Hazard);
            return Box(hb, size, offset, true);
        }

        static void EnemyCommon(Enemy e, SpriteAnimator visual, Collider2D hitbox, bool facesLeft)
        {
            EditorUtil.Set(e, "visual", visual);
            EditorUtil.Set(e, "hitbox", hitbox);
            EditorUtil.Set(e, "deathFx", ClipBuilder.Load("fx-enemy-death"));
            EditorUtil.Set(e, "spriteFacesLeft", facesLeft);
        }

        static Rigidbody2D Body(GameObject go, RigidbodyType2D type)
        {
            var rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = type;
            rb.freezeRotation = true;
            // Kinematic enemies are moved through their transform; interpolation would fight that.
            rb.interpolation = type == RigidbodyType2D.Dynamic ? RigidbodyInterpolation2D.Interpolate : RigidbodyInterpolation2D.None;
            if (type == RigidbodyType2D.Dynamic) rb.gravityScale = 1f;
            return rb;
        }

        public static GameObject Fireball()
        {
            var go = new GameObject("Fireball") { layer = Layers.Id(Layers.PlayerAttack) };
            AddVisual(go, "fx-fireball", 15);
            var rb = Body(go, RigidbodyType2D.Dynamic);
            rb.gravityScale = 0f;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            var c = go.AddComponent<CircleCollider2D>();
            c.radius = 0.35f;
            c.isTrigger = true;
            var fb = go.AddComponent<Fireball>();
            EditorUtil.Set(fb, "hitFx", ClipBuilder.Load("fx-fireball-hit"));
            return EditorUtil.SavePrefab(go, Folder + "Fireball.prefab");
        }

        public static GameObject PiranhaSeed()
        {
            var go = new GameObject("PiranhaSeed") { layer = Layers.Id(Layers.Hazard) };
            AddVisual(go, "piranha-ball", 14);
            Body(go, RigidbodyType2D.Kinematic);
            var c = go.AddComponent<CircleCollider2D>();
            c.radius = 0.28f;
            c.isTrigger = true;
            var hz = go.AddComponent<Hazard>();
            hz.destroyOnHit = true;
            go.AddComponent<EnemyProjectile>();
            return EditorUtil.SavePrefab(go, Folder + "PiranhaSeed.prefab");
        }

        public static GameObject Spikes()
        {
            var go = new GameObject("Spikes") { layer = Layers.Id(Layers.Hazard) };
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = EditorUtil.Sprite(ArtSheets.Root + "Props/spikes.png", 0);
            sr.sortingOrder = 4;
            Box(go, new Vector2(0.8f, 0.35f), new Vector2(0f, 0.2f), true);
            go.AddComponent<Hazard>();
            return EditorUtil.SavePrefab(go, Folder + "Spikes.prefab");
        }

        public static GameObject Opossum()
        {
            var go = new GameObject("Opossum") { layer = Layers.Id(Layers.Enemy) };
            var anim = AddVisual(go, "opossum-run", 8);
            Body(go, RigidbodyType2D.Dynamic);
            // Head on the left (sprite faces left), tail on the right: centre the box on head + body.
            var body = Box(go, new Vector2(1.5f, 0.85f), new Vector2(-0.28f, 0.43f), false);
            body.sharedMaterial = NoFriction();
            var hit = Hitbox(go, new Vector2(1.5f, 0.9f), new Vector2(-0.28f, 0.45f));
            var w = go.AddComponent<Walker>();
            EnemyCommon(w, anim, hit, true);
            EditorUtil.Set(w, "body", body);
            return EditorUtil.SavePrefab(go, Folder + "Opossum.prefab");
        }

        public static GameObject Eagle()
        {
            var go = new GameObject("Eagle") { layer = Layers.Id(Layers.Enemy) };
            var anim = AddVisual(go, "eagle-fly", 8);
            Body(go, RigidbodyType2D.Kinematic);
            var body = go.AddComponent<CircleCollider2D>();
            body.radius = 0.75f;
            body.isTrigger = true;
            var hb = EditorUtil.Child(go, "Hitbox");
            hb.layer = Layers.Id(Layers.Hazard);
            var hit = hb.AddComponent<CircleCollider2D>();
            hit.radius = 0.7f;
            hit.isTrigger = true;
            var f = go.AddComponent<Flyer>();
            EnemyCommon(f, anim, hit, true);
            return EditorUtil.SavePrefab(go, Folder + "Eagle.prefab");
        }

        public static GameObject Frog()
        {
            var go = new GameObject("Frog") { layer = Layers.Id(Layers.Enemy) };
            var anim = AddVisual(go, "frog-idle", 8);
            Body(go, RigidbodyType2D.Dynamic);
            var body = Box(go, new Vector2(1.1f, 0.9f), new Vector2(0f, 0.45f), false);
            body.sharedMaterial = NoFriction();
            var hit = Hitbox(go, new Vector2(1.15f, 0.95f), new Vector2(0f, 0.5f));
            var h = go.AddComponent<Hopper>();
            EnemyCommon(h, anim, hit, true);
            EditorUtil.Set(h, "body", body);
            EditorUtil.Set(h, "idle", ClipBuilder.Load("frog-idle"));
            EditorUtil.Set(h, "jump", ClipBuilder.Load("frog-jump"));
            EditorUtil.Set(h, "fall", ClipBuilder.Load("frog-fall"));
            return EditorUtil.SavePrefab(go, Folder + "Frog.prefab");
        }

        public static GameObject Piranha()
        {
            var go = new GameObject("Piranha") { layer = Layers.Id(Layers.Enemy) };
            var anim = AddVisual(go, "piranha-idle", 7);
            anim.transform.localPosition = new Vector3(0.25f, 0f, 0f);
            var body = Box(go, new Vector2(1.2f, 2.2f), new Vector2(0f, 1.1f), true);
            var hit = Hitbox(go, new Vector2(1.2f, 2.2f), new Vector2(0f, 1.1f));
            var s = go.AddComponent<Shooter>();
            EnemyCommon(s, anim, hit, false);
            EditorUtil.Set(s, "projectile", Load<EnemyProjectile>("PiranhaSeed"));
            EditorUtil.Set(s, "idle", ClipBuilder.Load("piranha-idle"));
            EditorUtil.Set(s, "attack", ClipBuilder.Load("piranha-attack"));
            EditorUtil.Set(s, "muzzle", new Vector2(1.3f, 1.5f));
            return EditorUtil.SavePrefab(go, Folder + "Piranha.prefab");
        }
    }
}
