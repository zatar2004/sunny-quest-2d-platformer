using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;

namespace Sunny.EditorTools
{
    /// <summary>
    /// Applies pixel-art import settings and grid slicing to every sheet in <see cref="ArtSheets"/>.
    /// Existing sprite IDs are reused by name, so clips, tiles and prefabs keep their references
    /// when a sheet is re-sliced after an Aseprite edit.
    /// </summary>
    public static class ArtImporter
    {
        public const int PixelsPerUnit = 16;

        [MenuItem("Tools/Sunny/Reimport Art")]
        public static void ApplyAll()
        {
            AssetDatabase.StartAssetEditing();
            try
            {
                foreach (var spec in ArtSheets.All) Configure(spec);
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
            }
            foreach (var spec in ArtSheets.All) Slice(spec);
            AssetDatabase.SaveAssets();
        }

        static void Configure(SheetSpec spec)
        {
            var imp = AssetImporter.GetAtPath(spec.AssetPath) as TextureImporter;
            if (imp == null) { Debug.LogError($"Missing art: {spec.AssetPath}"); return; }
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Multiple;
            imp.spritePixelsPerUnit = PixelsPerUnit;
            imp.filterMode = FilterMode.Point;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.mipmapEnabled = false;
            imp.alphaIsTransparency = true;
            imp.wrapMode = TextureWrapMode.Clamp;
            var settings = new TextureImporterSettings();
            imp.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.spriteExtrude = 0;
            settings.spriteGenerateFallbackPhysicsShape = false;
            imp.SetTextureSettings(settings);
            imp.SaveAndReimport();
        }

        static void Slice(SheetSpec spec)
        {
            var imp = AssetImporter.GetAtPath(spec.AssetPath) as TextureImporter;
            if (imp == null) return;

            var pixels = new Texture2D(2, 2);
            pixels.LoadImage(File.ReadAllBytes(spec.AssetPath));
            int texW = pixels.width, texH = pixels.height;
            int fw = spec.IsSingle ? texW : spec.FrameW;
            int fh = spec.IsSingle ? texH : spec.FrameH;
            int cols = texW / fw, rows = texH / fh;
            var colors = pixels.GetPixels32();
            Object.DestroyImmediate(pixels);

            var factory = new SpriteDataProviderFactories();
            factory.Init();
            var dp = factory.GetSpriteEditorDataProviderFromObject(imp);
            dp.InitSpriteEditorDataProvider();
            var existingIds = new Dictionary<string, GUID>();
            foreach (var r in dp.GetSpriteRects()) existingIds[r.name] = r.spriteID;

            string baseName = Path.GetFileNameWithoutExtension(spec.AssetPath);
            var rects = new List<SpriteRect>();
            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < cols; col++)
                {
                    int x = col * fw, y = texH - (row + 1) * fh;
                    if (!spec.IsSingle && IsEmpty(colors, texW, x, y, fw, fh)) continue;
                    string name = $"{baseName}_{row * cols + col}";
                    rects.Add(new SpriteRect
                    {
                        name = name,
                        rect = new Rect(x, y, fw, fh),
                        alignment = SpriteAlignment.Custom,
                        pivot = spec.Pivot,
                        border = spec.IsSingle ? spec.Border : Vector4.zero,
                        spriteID = existingIds.TryGetValue(name, out var id) ? id : GUID.Generate(),
                    });
                }
            }

            dp.SetSpriteRects(rects.ToArray());
            var names = dp.GetDataProvider<ISpriteNameFileIdDataProvider>();
            names?.SetNameFileIdPairs(rects.Select(r => new SpriteNameFileIdPair(r.name, r.spriteID)).ToList());
            dp.Apply();
            imp.SaveAndReimport();
        }

        static bool IsEmpty(Color32[] colors, int texW, int x, int y, int w, int h)
        {
            for (int py = y; py < y + h; py++)
                for (int px = x; px < x + w; px++)
                    if (colors[py * texW + px].a != 0) return false;
            return true;
        }
    }
}
