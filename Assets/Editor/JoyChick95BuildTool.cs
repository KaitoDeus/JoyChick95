using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace JoyChick95.Editor
{
    /// <summary>Automated CLI Build entrypoints for Windows Desktop and WebGL Brotli (.br) packages.</summary>
    public static class JoyChick95BuildTool
    {
        [MenuItem("JoyChick95/2. Build Windows (.exe)")]
        public static void BuildWindows()
        {
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Standalone, BuildTarget.StandaloneWindows64);
            JoyChick95SetupTool.RunFullSetup();
            string outDir = "Build/Windows";
            Directory.CreateDirectory(outDir);
            var opts = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/MainStoreScene.unity" },
                locationPathName = Path.Combine(outDir, "JoyChick95.exe"),
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };
            var rep = BuildPipeline.BuildPlayer(opts);
            if (rep.summary.result != BuildResult.Succeeded)
                throw new System.Exception($"Windows build failed: {rep.summary.result}");
            Debug.Log($"[JoyChick95] Windows Build Succeeded: {rep.summary.totalSize / (1024f * 1024f):F2} MB");
        }

        [MenuItem("JoyChick95/3. Build WebGL (Brotli .br)")]
        public static void BuildWebGL()
        {
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WebGL, BuildTarget.WebGL);
            JoyChick95SetupTool.RunFullSetup();
            string outDir = "Build/WebGL";
            Directory.CreateDirectory(outDir);
            var opts = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/MainStoreScene.unity" },
                locationPathName = outDir,
                target = BuildTarget.WebGL,
                options = BuildOptions.None
            };
            var rep = BuildPipeline.BuildPlayer(opts);
            if (rep.summary.result != BuildResult.Succeeded)
                throw new System.Exception($"WebGL build failed: {rep.summary.result}");
            Debug.Log($"[JoyChick95] WebGL Build Succeeded: {rep.summary.totalSize / (1024f * 1024f):F2} MB");
        }
    }
}
