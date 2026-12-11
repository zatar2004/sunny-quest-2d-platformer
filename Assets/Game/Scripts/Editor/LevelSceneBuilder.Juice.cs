using Sunny.FX;
using UnityEditor;
using UnityEngine;

namespace Sunny.EditorTools
{
    public static partial class LevelSceneBuilder
    {
        static Material SpriteMaterial(string file, string shader)
        {
            string path = PrefabFactory.SettingsFolder + file;
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m != null) return m;
            m = new Material(Shader.Find(shader));
            AssetDatabase.CreateAsset(m, path);
            return m;
        }

        public static Material LitSprite() => SpriteMaterial("PixelLit.mat", "Universal Render Pipeline/2D/Sprite-Lit-Default");
        public static Material GlowSprite() => SpriteMaterial("PixelGlow.mat", "Universal Render Pipeline/2D/Sprite-Unlit-Default");

        static void BuildJuice(Context ctx, Camera cam)
        {
            cam.gameObject.AddComponent<ScreenShake>();
            var go = new GameObject("Juice");
            var particles = go.AddComponent<PixelParticles>();
            EditorUtil.Set(particles, "litMaterial", LitSprite());
            EditorUtil.Set(particles, "glowMaterial", GlowSprite());
            go.AddComponent<Juice>();
            go.AddComponent<AmbientParticles>();
        }
    }
}
