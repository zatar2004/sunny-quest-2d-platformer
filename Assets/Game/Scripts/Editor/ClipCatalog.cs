using System.Collections.Generic;

namespace Sunny.EditorTools
{
    public sealed class ClipSpec
    {
        public ClipSpec(string name, string sheet, int first, int count, float fps, bool loop)
        {
            Name = name; Sheet = sheet; First = first; Count = count; Fps = fps; Loop = loop;
        }
        public string Name { get; }
        public string Sheet { get; }
        public int First { get; }
        public int Count { get; }
        public float Fps { get; }
        public bool Loop { get; }
    }

    /// <summary>Which slice indices make each animation. Foxy's sheet is 6 columns: index = row * 6 + col.</summary>
    public static class ClipCatalog
    {
        public const string Folder = "Assets/Game/Clips/";
        const string R = ArtSheets.Root;

        public static readonly IReadOnlyList<ClipSpec> All = new List<ClipSpec>
        {
            new ClipSpec("foxy-idle", R + "Player/foxy.png", 0, 4, 8, true),
            new ClipSpec("foxy-run", R + "Player/foxy.png", 6, 6, 14, true),
            new ClipSpec("foxy-climb", R + "Player/foxy.png", 12, 4, 10, true),
            new ClipSpec("foxy-crouch", R + "Player/foxy.png", 18, 3, 12, false),
            new ClipSpec("foxy-hurt", R + "Player/foxy.png", 24, 2, 10, true),
            new ClipSpec("foxy-jump", R + "Player/foxy.png", 30, 1, 1, true),
            new ClipSpec("foxy-fall", R + "Player/foxy.png", 31, 1, 1, true),
            new ClipSpec("foxy-victory", R + "Player/foxy.png", 48, 6, 10, true),
            new ClipSpec("foxy-roll", R + "Player/foxy.png", 54, 4, 20, true),
            new ClipSpec("foxy-cheer", R + "Player/foxy.png", 66, 1, 1, true),

            new ClipSpec("opossum-run", R + "Enemies/opossum.png", 0, 6, 10, true),
            new ClipSpec("eagle-fly", R + "Enemies/eagle.png", 0, 4, 10, true),
            new ClipSpec("frog-idle", R + "Enemies/frog-idle.png", 0, 4, 6, true),
            new ClipSpec("frog-jump", R + "Enemies/frog-jump.png", 1, 1, 1, true),
            new ClipSpec("frog-fall", R + "Enemies/frog-jump.png", 2, 1, 1, true),
            new ClipSpec("piranha-idle", R + "Enemies/piranha.png", 0, 5, 8, true),
            new ClipSpec("piranha-attack", R + "Enemies/piranha-attack.png", 0, 4, 10, false),
            new ClipSpec("piranha-ball", R + "Enemies/piranha-ball.png", 0, 4, 12, true),

            new ClipSpec("bat-fly", R + "Enemies/bat.png", 0, 3, 12, true),
            new ClipSpec("bat-hang", R + "Enemies/bat.png", 3, 4, 6, true),
            new ClipSpec("ant-walk", R + "Enemies/ant.png", 0, 8, 12, true),
            new ClipSpec("bee-fly", R + "Enemies/bee.png", 0, 8, 14, true),
            new ClipSpec("slug-crawl", R + "Enemies/slug.png", 0, 4, 6, true),
            new ClipSpec("beetle-walk", R + "Enemies/beetle.png", 0, 4, 8, true),
            new ClipSpec("grasshopper-idle", R + "Enemies/grasshopper-idle.png", 0, 4, 6, true),
            new ClipSpec("grasshopper-jump", R + "Enemies/grasshopper-jump.png", 0, 1, 1, true),
            new ClipSpec("grasshopper-fall", R + "Enemies/grasshopper-jump.png", 1, 1, 1, true),

            new ClipSpec("bunny-idle", R + "Animals/bunny.png", 0, 1, 1, true),
            new ClipSpec("bunny-hop", R + "Animals/bunny.png", 1, 2, 8, true),
            new ClipSpec("squirrel-idle", R + "Animals/squirrel-idle.png", 0, 8, 8, true),
            new ClipSpec("squirrel-run", R + "Animals/squirrel-run.png", 0, 6, 14, true),

            new ClipSpec("gem-spin", R + "Items/gem.png", 0, 5, 10, true),
            new ClipSpec("cherry-bob", R + "Items/cherry.png", 0, 5, 8, true),
            new ClipSpec("star-spin", R + "Items/star.png", 0, 6, 10, true),
            new ClipSpec("carrot-bob", R + "Items/carrot.png", 0, 4, 8, true),

            new ClipSpec("fx-enemy-death", R + "VFX/enemy-death.png", 0, 7, 16, false),
            new ClipSpec("fx-item", R + "VFX/item-feedback.png", 0, 5, 16, false),
            new ClipSpec("fx-fireball", R + "VFX/fireball.png", 0, 5, 14, true),
            new ClipSpec("fx-fireball-hit", R + "VFX/fireball-hit.png", 0, 7, 18, false),
        };
    }
}
