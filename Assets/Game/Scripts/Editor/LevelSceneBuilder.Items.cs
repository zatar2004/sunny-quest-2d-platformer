using Sunny.Core;
using Sunny.Items;
using Sunny.Level;
using UnityEngine;

namespace Sunny.EditorTools
{
    public static partial class LevelSceneBuilder
    {
        static partial void RegisterItemSpawners()
        {
            PrefabFactory.BuildItemPrefabs();
            Spawners['G'] = (c, s) => Place("Gem", c.Center(s), c).GetComponent<Collectible>().id = s.Id;
            Spawners['C'] = (c, s) => Place("Cherry", c.Center(s), c);
            Spawners['F'] = (c, s) => Place("FirePowerUp", c.Center(s), c);
            Spawners['S'] = (c, s) =>
            {
                var star = Place("Star", c.Center(s), c).GetComponent<Collectible>();
                star.starIndex = c.NextIndex('S');
                star.id = s.Id;
            };
            Spawners['B'] = (c, s) => Place("Crate", c.Feet(s), c).GetComponent<Crate>().baseId = 10000 + s.Id * 10;
            Spawners['K'] = (c, s) => Place("Checkpoint", c.Feet(s), c);
            Spawners['E'] = (c, s) => Place("Goal", c.Feet(s), c);
        }

        static partial void BuildSystems(Context ctx, LevelInfo info)
        {
            var session = new GameObject("GameSession").AddComponent<GameSession>();
            EditorUtil.Set(session, "info", info);
            BuildPresentation(ctx, info);
        }

        /// <summary>HUD, menus and audio added by the UI feature.</summary>
        static partial void BuildPresentation(Context ctx, LevelInfo info);
    }
}
