using Sunny.Animation;
using Sunny.Core;
using Sunny.Player;
using UnityEditor;
using UnityEngine;

namespace Sunny.EditorTools
{
    /// <summary>Builds the game's prefabs from code so they can be regenerated at any time.</summary>
    public static partial class PrefabFactory
    {
        public const string Folder = "Assets/Game/Prefabs/";
        public const string SettingsFolder = "Assets/Game/Settings/";

        public static PhysicsMaterial2D NoFriction()
        {
            string path = SettingsFolder + "NoFriction.physicsMaterial2D";
            var m = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(path);
            if (m != null) return m;
            System.IO.Directory.CreateDirectory(SettingsFolder);
            m = new PhysicsMaterial2D("NoFriction") { friction = 0f, bounciness = 0f };
            AssetDatabase.CreateAsset(m, path);
            return m;
        }

        public static MotorSettings Motor() => EditorUtil.LoadOrCreate<MotorSettings>(SettingsFolder + "MotorSettings.asset");

        public static SpriteAnimator AddVisual(GameObject parent, string clip, int order)
        {
            var vis = EditorUtil.Child(parent, "Visual");
            var sr = vis.AddComponent<SpriteRenderer>();
            sr.sortingOrder = order;
            var anim = vis.AddComponent<SpriteAnimator>();
            var c = ClipBuilder.Load(clip);
            EditorUtil.Set(anim, "startClip", c);
            if (c != null && c.Count > 0) sr.sprite = c.frames[0];
            return anim;
        }

        public static GameObject Player()
        {
            var go = new GameObject("Player") { layer = Layers.Id(Layers.Player), tag = "Player" };
            var rb = go.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.sleepMode = RigidbodySleepMode2D.NeverSleep;
            var col = go.AddComponent<CapsuleCollider2D>();
            col.direction = CapsuleDirection2D.Vertical;
            col.size = new Vector2(0.75f, 1.35f);
            col.offset = new Vector2(0f, 0.675f);
            col.sharedMaterial = NoFriction();

            var anim = AddVisual(go, "foxy-idle", 10);
            var pc = go.AddComponent<PlayerController>();
            EditorUtil.Set(pc, "settings", Motor());
            EditorUtil.Set(pc, "visual", anim);
            foreach (var (field, clip) in new[]
            {
                ("idle", "foxy-idle"), ("run", "foxy-run"), ("jump", "foxy-jump"), ("fall", "foxy-fall"),
                ("roll", "foxy-roll"), ("climb", "foxy-climb"), ("crouch", "foxy-crouch"), ("hurt", "foxy-hurt"),
                ("victory", "foxy-victory"),
            })
                EditorUtil.Set(pc, field, ClipBuilder.Load(clip));

            // A warm lantern glow; Ambience fades it in inside caves.
            var lantern = EditorUtil.Child(go, "Lantern");
            lantern.transform.localPosition = new Vector3(0f, 0.8f, 0f);
            var light = lantern.AddComponent<UnityEngine.Rendering.Universal.Light2D>();
            light.lightType = UnityEngine.Rendering.Universal.Light2D.LightType.Point;
            light.pointLightOuterRadius = 7.5f;
            light.pointLightInnerRadius = 1.5f;
            light.falloffIntensity = 0.55f;
            light.color = new Color(1f, 0.88f, 0.68f);
            light.intensity = 0f;
            light.enabled = false;

            ExtendPlayer(go);
            return EditorUtil.SavePrefab(go, Folder + "Player.prefab");
        }

        /// <summary>Later systems (health, combat) add their components here.</summary>
        static partial void ExtendPlayer(GameObject go);
    }
}
