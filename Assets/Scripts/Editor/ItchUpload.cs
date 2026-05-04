using System.Diagnostics;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace GravityCourier.EditorTools
{
    public static class ItchUpload
    {
        [MenuItem("Tools/Gravity Courier/Upload to itch.io")]
        public static void Upload()
        {
            string buildPath = Path.Combine(Directory.GetCurrentDirectory(), BuildInfo.WebGLBuildPath);
            VerifyBuild(buildPath);
            string butler = ResolveButler();
            string args = "push \"" + buildPath + "\" " + BuildInfo.ItchTarget + " --userversion " + BuildInfo.Version;
            var start = new ProcessStartInfo
            {
                FileName = butler,
                Arguments = args,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                WorkingDirectory = Directory.GetCurrentDirectory()
            };

            using (Process process = Process.Start(start))
            {
                string stdout = process.StandardOutput.ReadToEnd();
                string stderr = process.StandardError.ReadToEnd();
                process.WaitForExit();
                UnityEngine.Debug.Log(stdout);
                if (process.ExitCode != 0)
                {
                    throw new System.Exception("butler upload failed: " + stderr);
                }
            }

            UnityEngine.Debug.Log("Uploaded Gravity Courier to " + BuildInfo.ItchUrl);
        }

        private static void VerifyBuild(string path)
        {
            if (!Directory.Exists(path)) throw new DirectoryNotFoundException(path);
            if (!File.Exists(Path.Combine(path, "index.html"))) throw new FileNotFoundException("Missing index.html");
            if (!Directory.Exists(Path.Combine(path, "Build"))) throw new DirectoryNotFoundException("Missing Build folder");
            if (!Directory.Exists(Path.Combine(path, "TemplateData"))) throw new DirectoryNotFoundException("Missing TemplateData folder");
        }

        private static string ResolveButler()
        {
            string bundled = "/Users/levismith/Library/Application Support/itch/broth/butler/versions/15.26.1/butler";
            if (File.Exists(bundled))
            {
                return bundled;
            }

            return "butler";
        }
    }
}
