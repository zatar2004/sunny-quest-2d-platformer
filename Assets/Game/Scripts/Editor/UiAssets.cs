using System;
using Sunny.Audio;
using Sunny.UI;
using UnityEditor;
using UnityEngine;

namespace Sunny.EditorTools
{
    /// <summary>Creates the UI skin, iris material and audio bank assets.</summary>
    public static class UiAssets
    {
        const string UiFolder = "Assets/Game/UI/";
        const string AudioFolder = "Assets/Game/Audio/";

        public static UiSkin Skin()
        {
            var s = EditorUtil.LoadOrCreate<UiSkin>(UiFolder + "UiSkin.asset");
            string ui = ArtSheets.Root + "UI/";
            s.panel = EditorUtil.Sprite(ui + "panel.png", 0);
            s.button = EditorUtil.Sprite(ui + "button.png", 0);
            s.buttonSelected = EditorUtil.Sprite(ui + "button-selected.png", 0);
            s.cursor = EditorUtil.Sprite(ui + "cursor.png", 0);
            s.white = EditorUtil.Sprite(ui + "white.png", 0);
            // hud.png rows (top to bottom) are 3, 2, 1, 0 hearts; index = hearts left.
            s.lifeRows = new[] { EditorUtil.Sprite(ui + "hud.png", 3), EditorUtil.Sprite(ui + "hud.png", 2), EditorUtil.Sprite(ui + "hud.png", 1), EditorUtil.Sprite(ui + "hud.png", 0) };
            s.trophies = new[] { EditorUtil.Sprite(ui + "trophy-none.png", 0), EditorUtil.Sprite(ui + "trophy-bronze.png", 0), EditorUtil.Sprite(ui + "trophy-silver.png", 0), EditorUtil.Sprite(ui + "trophy-gold.png", 0) };
            s.starSlot = EditorUtil.Sprite(ui + "star-slot.png", 0);
            s.star = EditorUtil.Sprite(ArtSheets.Root + "Items/star.png", 0);
            s.gem = EditorUtil.Sprite(ArtSheets.Root + "Items/gem.png", 0);
            s.carrot = EditorUtil.Sprite(ArtSheets.Root + "Items/carrot.png", 0);
            s.irisMaterial = IrisMaterial();
            EditorUtility.SetDirty(s);
            AssetDatabase.SaveAssets();
            return s;
        }

        static Material IrisMaterial()
        {
            string path = PrefabFactory.SettingsFolder + "Iris.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m != null) return m;
            m = new Material(Shader.Find("Sunny/UI/Iris"));
            AssetDatabase.CreateAsset(m, path);
            return m;
        }

        public static AudioBank Bank()
        {
            SfxSynth.WriteAll();
            var b = EditorUtil.LoadOrCreate<AudioBank>(AudioFolder + "AudioBank.asset");
            var ids = (SfxId[])Enum.GetValues(typeof(SfxId));
            b.sfx = new AudioClip[ids.Length];
            foreach (var id in ids)
            {
                var path = SfxSynth.PathFor(id);
                var imp = AssetImporter.GetAtPath(path) as AudioImporter;
                if (imp != null)
                {
                    var st = imp.defaultSampleSettings;
                    st.loadType = AudioClipLoadType.DecompressOnLoad;
                    st.compressionFormat = AudioCompressionFormat.PCM;
                    imp.defaultSampleSettings = st;
                    imp.SaveAndReimport();
                }
                b.sfx[(int)id] = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            }
            b.titleMusic = Music("Assets/Audio/Music/level-loop.ogg");
            b.levelMusic = Music("Assets/Audio/Music/level-loop.ogg");
            b.winMusic = null; // no win jingle: the Win sound effect plays instead
            EditorUtility.SetDirty(b);
            AssetDatabase.SaveAssets();
            return b;
        }

        static AudioClip Music(string path)
        {
            var imp = AssetImporter.GetAtPath(path) as AudioImporter;
            if (imp != null)
            {
                var st = imp.defaultSampleSettings;
                st.loadType = AudioClipLoadType.Streaming;
                st.compressionFormat = AudioCompressionFormat.Vorbis;
                st.quality = 0.7f;
                imp.defaultSampleSettings = st;
                imp.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
        }

        /// <summary>Audio, iris transition and the given UI screens, on one "Systems" object.</summary>
        public static GameObject Systems(AudioClip music, params Type[] screens)
        {
            var skin = Skin();
            var go = new GameObject("Systems");
            var audio = new GameObject("AudioManager").AddComponent<AudioManager>();
            EditorUtil.Set(audio, "bank", Bank());
            EditorUtil.Set(audio, "sceneMusic", music);
            var transition = new GameObject("ScreenTransition").AddComponent<ScreenTransition>();
            EditorUtil.Set(transition, "irisMaterial", skin.irisMaterial);
            foreach (var t in screens)
            {
                var c = go.AddComponent(t);
                EditorUtil.Set(c, "skin", skin);
            }
            return go;
        }
    }
}
