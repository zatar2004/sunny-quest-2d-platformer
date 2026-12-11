using UnityEditor;
using UnityEngine;

namespace Sunny.EditorTools
{
    /// <summary>Any PNG added under Assets/Art gets crisp pixel-art import settings automatically.</summary>
    public sealed class PixelArtPostprocessor : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/Art/")) return;
            var imp = (TextureImporter)assetImporter;
            imp.textureType = TextureImporterType.Sprite;
            imp.spritePixelsPerUnit = ArtImporter.PixelsPerUnit;
            imp.filterMode = FilterMode.Point;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.mipmapEnabled = false;
        }
    }
}
