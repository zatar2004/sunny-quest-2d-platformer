using Sunny.Level;
using Sunny.UI;

namespace Sunny.EditorTools
{
    public static partial class LevelSceneBuilder
    {
        static partial void BuildPresentation(Context ctx, LevelInfo info)
        {
            var music = ctx.Theme.music != null ? ctx.Theme.music : UiAssets.Bank().levelMusic;
            UiAssets.Systems(music, typeof(Hud), typeof(PauseMenu), typeof(ResultsScreen));
        }
    }
}
