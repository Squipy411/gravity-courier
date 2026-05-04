using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace GravityCourier.EditorTools
{
    public static class WebGLBuild
    {
        [MenuItem("Tools/Gravity Courier/Build WebGL")]
        public static void Build()
        {
            ProjectSetup.SetupProject();
            string output = Path.Combine(Directory.GetCurrentDirectory(), BuildInfo.WebGLBuildPath);
            if (!Directory.Exists(output))
            {
                Directory.CreateDirectory(output);
            }

            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WebGL, BuildTarget.WebGL);
            var options = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/Boot.unity", "Assets/Scenes/MainMenu.unity", "Assets/Scenes/Game.unity" },
                locationPathName = output,
                target = BuildTarget.WebGL,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;
            if (summary.result != BuildResult.Succeeded)
            {
                throw new System.Exception("WebGL build failed: " + summary.result);
            }

            string index = Path.Combine(output, "index.html");
            string buildFolder = Path.Combine(output, "Build");
            string templateData = Path.Combine(output, "TemplateData");
            if (!File.Exists(index) || !Directory.Exists(buildFolder) || !Directory.Exists(templateData))
            {
                throw new System.Exception("WebGL build missing required itch.io files.");
            }

            Debug.Log("Gravity Courier WebGL build succeeded at " + output);
        }
    }
}
