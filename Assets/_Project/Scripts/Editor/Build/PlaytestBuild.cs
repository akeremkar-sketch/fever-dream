using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace FeverDream.EditorTools.Build
{
    /// <summary>Windows build of every scene in the build list, for handing to playtesters. Goes to Builds/ (not in git).</summary>
    public static class PlaytestBuild
    {
        private const string OutputFolder = "Builds/FeverDream_Playtest";

        [MenuItem("Fever Dream/Build/Windows Playtest", priority = 100)]
        public static void BuildWindows()
        {
            Directory.CreateDirectory(OutputFolder);
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
                locationPathName = OutputFolder + "/FeverDream.exe",
                target = BuildTarget.StandaloneWindows64,
                targetGroup = BuildTargetGroup.Standalone,
                options = BuildOptions.None,
            });
            Debug.Log($"Playtest build: {report.summary.result}, {report.summary.totalErrors} errors, {report.summary.outputPath}");
        }
    }
}
