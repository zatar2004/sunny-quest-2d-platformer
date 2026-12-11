using System.Collections.Generic;
using System.IO;
using System.Linq;
using Sunny.Animation;
using UnityEditor;
using UnityEngine;

namespace Sunny.EditorTools
{
    public static class ClipBuilder
    {
        [MenuItem("Tools/Sunny/Build Clips")]
        public static void BuildAll()
        {
            Directory.CreateDirectory(ClipCatalog.Folder);
            var cache = new Dictionary<string, Dictionary<string, Sprite>>();
            foreach (var spec in ClipCatalog.All)
            {
                if (!cache.TryGetValue(spec.Sheet, out var sprites))
                {
                    sprites = AssetDatabase.LoadAllAssetsAtPath(spec.Sheet).OfType<Sprite>().ToDictionary(s => s.name);
                    cache[spec.Sheet] = sprites;
                }
                string baseName = Path.GetFileNameWithoutExtension(spec.Sheet);
                var frames = new List<Sprite>();
                for (int i = spec.First; i < spec.First + spec.Count; i++)
                    if (sprites.TryGetValue($"{baseName}_{i}", out var s)) frames.Add(s);
                if (frames.Count == 0) Debug.LogError($"Clip {spec.Name}: no frames in {spec.Sheet}");

                string path = ClipCatalog.Folder + spec.Name + ".asset";
                var clip = AssetDatabase.LoadAssetAtPath<SpriteClip>(path);
                if (clip == null)
                {
                    clip = ScriptableObject.CreateInstance<SpriteClip>();
                    AssetDatabase.CreateAsset(clip, path);
                }
                clip.frames = frames.ToArray();
                clip.fps = spec.Fps;
                clip.loop = spec.Loop;
                EditorUtility.SetDirty(clip);
            }
            AssetDatabase.SaveAssets();
        }

        public static SpriteClip Load(string name) => AssetDatabase.LoadAssetAtPath<SpriteClip>(ClipCatalog.Folder + name + ".asset");
    }
}
