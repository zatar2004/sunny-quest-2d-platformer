using UnityEditor;
using UnityEngine;

namespace Sunny.EditorTools
{
    public static partial class LevelSceneBuilder
    {
        static partial void RegisterGameplaySpawners()
        {
            PrefabFactory.BuildCombatPrefabs();
            Spawners['o'] = (c, s) => Place("Opossum", c.Feet(s), c);
            Spawners['e'] = (c, s) => Place("Eagle", c.Center(s), c);
            Spawners['f'] = (c, s) => Place("Frog", c.Feet(s), c);
            Spawners['p'] = (c, s) => Place("Piranha", c.Feet(s), c);
            Spawners['^'] = (c, s) => Place("Spikes", c.Feet(s), c);
            PrefabFactory.BuildCreaturePrefabs();
            // Bats hang from the ceiling: their roost is the top of the cell.
            Spawners['v'] = (c, s) => Place("Bat", c.Center(s) + new Vector3(0f, 0.1f, 0f), c);
            Spawners['a'] = (c, s) => Place("Ant", c.Feet(s), c);
            Spawners['l'] = (c, s) => Place("Slug", c.Feet(s), c);
            Spawners['x'] = (c, s) => Place("Beetle", c.Feet(s), c);
            Spawners['q'] = (c, s) => Place("Bee", c.Center(s), c);
            Spawners['g'] = (c, s) => Place("Grasshopper", c.Feet(s), c);
            Spawners['u'] = (c, s) => Place("Bunny", c.Feet(s), c);
            Spawners['w'] = (c, s) => Place("Squirrel", c.Feet(s), c);
            RegisterItemSpawners();
        }

        static partial void RegisterItemSpawners();

        static GameObject Place(string prefabName, Vector3 position, Context c)
        {
            var prefab = PrefabFactory.Prefab(prefabName);
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, c.Spawns);
            go.transform.position = position;
            return go;
        }
    }
}
