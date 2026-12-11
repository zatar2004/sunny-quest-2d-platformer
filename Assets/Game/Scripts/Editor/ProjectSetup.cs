using Sunny.Core;
using UnityEditor;
using UnityEngine;

namespace Sunny.EditorTools
{
    /// <summary>Layers, collision matrix and physics/time settings the game relies on.</summary>
    public static class ProjectSetup
    {
        [MenuItem("Tools/Sunny/Project Setup")]
        public static void Run()
        {
            EnsureLayers();
            ConfigureCollisions();
            Physics2D.gravity = new Vector2(0f, -40f);
            SetFixedTimestep60();
            PlayerSettings.productName = "Sunny Quest";
            PlayerSettings.companyName = "Jihad Games";
            PlayerSettings.defaultScreenWidth = 1920;
            PlayerSettings.defaultScreenHeight = 1080;
            PlayerSettings.runInBackground = true;
            AssetDatabase.SaveAssets();
        }

        /// <summary>Unity 6 stores the physics step as a rational (count / rate); write 1/60 s to the asset.</summary>
        static void SetFixedTimestep60()
        {
            var tm = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TimeManager.asset")[0]);
            long num = tm.FindProperty("Fixed Timestep.m_Rate.m_Numerator").longValue;
            long den = tm.FindProperty("Fixed Timestep.m_Rate.m_Denominator").longValue;
            tm.FindProperty("Fixed Timestep.m_Count").longValue = (long)System.Math.Round(num / (double)den / 60.0);
            tm.ApplyModifiedPropertiesWithoutUndo();
            Time.fixedDeltaTime = 1f / 60f;
        }

        static void EnsureLayers()
        {
            var tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            var layers = tagManager.FindProperty("layers");
            foreach (var name in Layers.All)
            {
                bool exists = false;
                for (int i = 0; i < layers.arraySize; i++)
                    if (layers.GetArrayElementAtIndex(i).stringValue == name) exists = true;
                if (exists) continue;
                for (int i = 8; i < layers.arraySize; i++)
                {
                    var el = layers.GetArrayElementAtIndex(i);
                    if (string.IsNullOrEmpty(el.stringValue)) { el.stringValue = name; break; }
                }
            }
            tagManager.ApplyModifiedPropertiesWithoutUndo();
        }

        static void ConfigureCollisions()
        {
            int ground = Layers.Id(Layers.Ground), oneWay = Layers.Id(Layers.OneWay), player = Layers.Id(Layers.Player);
            int enemy = Layers.Id(Layers.Enemy), pickup = Layers.Id(Layers.Pickup), hazard = Layers.Id(Layers.Hazard);
            int attack = Layers.Id(Layers.PlayerAttack);
            int critter = Layers.Id(Layers.Critter);
            for (int a = 0; a < 32; a++)
            {
                Physics2D.IgnoreLayerCollision(pickup, a, a != player);
                Physics2D.IgnoreLayerCollision(hazard, a, a != player);
                Physics2D.IgnoreLayerCollision(attack, a, a != enemy && a != ground);
                Physics2D.IgnoreLayerCollision(critter, a, a != ground && a != oneWay);
            }
            Physics2D.IgnoreLayerCollision(enemy, enemy, true);
            Physics2D.IgnoreLayerCollision(player, enemy, true); // the player touches enemies through their Hazard-layer hitbox
            Physics2D.IgnoreLayerCollision(player, ground, false);
            Physics2D.IgnoreLayerCollision(player, oneWay, false);
            Physics2D.IgnoreLayerCollision(enemy, ground, false);
            Physics2D.IgnoreLayerCollision(enemy, oneWay, false);
        }
    }
}
