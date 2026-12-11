using System.Collections.Generic;
using UnityEngine;

namespace Sunny.EditorTools
{
    /// <summary>How one PNG is cut into sprites. FrameW/FrameH of 0 means "the whole image is one sprite".</summary>
    public sealed class SheetSpec
    {
        public SheetSpec(string assetPath, int frameW, int frameH, Vector2 pivot, Vector4 border = default)
        {
            AssetPath = assetPath;
            FrameW = frameW;
            FrameH = frameH;
            Pivot = pivot;
            Border = border;
        }

        /// <summary>9-slice border in pixels (left, bottom, right, top); zero for none.</summary>
        public Vector4 Border { get; }

        public string AssetPath { get; }
        public int FrameW { get; }
        public int FrameH { get; }
        public Vector2 Pivot { get; }
        public bool IsSingle => FrameW == 0 || FrameH == 0;
    }

    /// <summary>
    /// Every Sunny Land sheet the game uses, with its frame size. Slices are named "&lt;file&gt;_&lt;row*cols+col&gt;",
    /// so an image redrawn in Aseprite with the same frame size keeps every name and reference.
    /// </summary>
    public static class ArtSheets
    {
        public const string Root = "Assets/Art/SunnyLand/";
        public const string Foxy = Root + "Player/foxy.png";
        public const string Tileset = Root + "Tiles/Classic/tileset.png";

        static readonly Vector2 Feet = new Vector2(0.5f, 0f);
        static readonly Vector2 Center = new Vector2(0.5f, 0.5f);

        static SheetSpec Grid(string path, int w, int h, Vector2 pivot) => new SheetSpec(Root + path, w, h, pivot);
        static SheetSpec Single(string path, Vector2 pivot) => new SheetSpec(Root + path, 0, 0, pivot);
        static SheetSpec Sliced(string path, int border) => new SheetSpec(Root + path, 0, 0, new Vector2(0.5f, 0.5f), new Vector4(border, border, border, border));

        public static readonly IReadOnlyList<SheetSpec> All = new List<SheetSpec>
        {
            Grid("Player/foxy.png", 33, 32, Feet),

            Grid("Enemies/opossum.png", 36, 28, Feet),
            Grid("Enemies/eagle.png", 40, 41, Center),
            Grid("Enemies/frog-idle.png", 35, 32, Feet),
            Grid("Enemies/frog-jump.png", 35, 32, Feet),
            Grid("Enemies/piranha.png", 61, 45, Feet),
            Grid("Enemies/piranha-attack.png", 61, 45, Feet),
            Grid("Enemies/piranha-ball.png", 16, 16, Center),
            Grid("Enemies/bat.png", 53, 57, Center),
            Grid("Enemies/ant.png", 37, 31, Feet),
            Grid("Enemies/bee.png", 37, 39, Center),
            Grid("Enemies/slug.png", 32, 21, Feet),
            Grid("Enemies/beetle.png", 36, 39, Feet),
            Grid("Enemies/grasshopper-idle.png", 52, 45, Feet),
            Grid("Enemies/grasshopper-jump.png", 52, 45, Feet),

            Grid("Animals/bunny.png", 50, 48, Feet),
            Grid("Animals/squirrel-run.png", 90, 58, Feet),
            Grid("Animals/squirrel-idle.png", 90, 58, Feet),

            Grid("Items/gem.png", 15, 13, Center),
            Grid("Items/cherry.png", 21, 21, Center),
            Grid("Items/star.png", 13, 13, Center),
            Grid("Items/carrot.png", 17, 19, Center),

            Grid("Tiles/Classic/tileset.png", 16, 16, Center),
            Single("Backgrounds/Classic/back.png", Center),
            Single("Backgrounds/Classic/middle.png", Center),

            Single("Props/crate.png", Feet),
            Single("Props/big-crate.png", Feet),
            Single("Props/spikes.png", Feet),
            Single("Props/door.png", Feet),
            Single("Props/door-opened.png", Feet),
            Single("Props/bush.png", Feet),
            Single("Props/tree.png", Feet),
            Single("Props/pine.png", Feet),
            Single("Props/shrooms.png", Feet),
            Single("Props/rock.png", Feet),
            Single("Props/house.png", Feet),
            Single("Props/crank-down.png", Feet),
            Single("Props/crank-up.png", Feet),
            Single("Props/fern-1.png", Feet),
            Single("Props/fern-2.png", Feet),
            Single("Props/flower-pink.png", Feet),
            Single("Props/flower-yellow.png", Feet),
            Single("Props/flower-white.png", Feet),
            Single("Props/flower-violet.png", Feet),
            Single("Props/flower-cluster.png", Feet),

            Grid("VFX/enemy-death.png", 64, 58, Center),
            Grid("VFX/item-feedback.png", 32, 32, Center),
            Grid("VFX/fireball.png", 29, 27, Center),
            Grid("VFX/fireball-hit.png", 29, 27, Center),

            Grid("UI/hud.png", 56, 11, Center),
            Single("UI/title-screen.png", Center),
            Single("UI/press-enter-text.png", Center),
            Sliced("UI/panel.png", 6),
            Sliced("UI/button.png", 4),
            Sliced("UI/button-selected.png", 4),
            Single("UI/cursor.png", Center),
            Single("UI/trophy-none.png", Center),
            Single("UI/trophy-bronze.png", Center),
            Single("UI/trophy-silver.png", Center),
            Single("UI/trophy-gold.png", Center),
            Single("UI/star-slot.png", Center),
            Sliced("UI/white.png", 1),
        };
    }
}
