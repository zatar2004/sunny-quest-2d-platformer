using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Sunny.EditorTools
{
    public static class BuildTools
    {
        public const string WindowsPath = "Builds/Windows/SunnyQuest.exe";

        [MenuItem("Tools/Sunny/Build Windows")]
        public static string BuildWindows()
        {
            var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = WindowsPath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None,
            });
            var s = report.summary;
            string msg = $"{s.result} errors={s.totalErrors} warnings={s.totalWarnings} size={s.totalSize / (1024 * 1024)}MB time={s.totalTime.TotalSeconds:F0}s";
            Debug.Log("Build: " + msg);
            return msg;
        }
    }
}
