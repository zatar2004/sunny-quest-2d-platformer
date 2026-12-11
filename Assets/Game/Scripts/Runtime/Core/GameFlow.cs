using Sunny.UI;
using UnityEngine.SceneManagement;

namespace Sunny.Core
{
    public static class GameFlow
    {
        public const string TitleScene = "Title";
        public const string FirstLevel = "Level01";

        public static void Load(string scene)
        {
            if (ScreenTransition.Instance != null) ScreenTransition.Instance.LoadScene(scene);
            else SceneManager.LoadScene(scene);
        }

        public static void Reload() => Load(SceneManager.GetActiveScene().name);
    }
}
