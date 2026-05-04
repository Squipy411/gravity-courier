using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GravityCourier.EditorTools
{
    public static class ProjectSetup
    {
        [MenuItem("Tools/Gravity Courier/Setup Project")]
        public static void SetupProject()
        {
            CreateFolders();
            ConfigureProject();
            CreateMaterialAssets();
            CreateBootScene();
            CreateMainMenuScene();
            CreateGameScene();
            ConfigureBuildScenes();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Gravity Courier setup complete.");
        }

        private static void CreateFolders()
        {
            string[] folders =
            {
                "Assets/Scenes", "Assets/Materials", "Assets/Prefabs", "Assets/Art", "Assets/Audio", "Assets/UI", "Assets/Resources", "Assets/Settings"
            };

            foreach (string folder in folders)
            {
                if (!AssetDatabase.IsValidFolder(folder))
                {
                    string parent = Path.GetDirectoryName(folder)?.Replace("\\", "/");
                    string name = Path.GetFileName(folder);
                    AssetDatabase.CreateFolder(parent, name);
                }
            }
        }

        private static void ConfigureProject()
        {
            PlayerSettings.companyName = "Squiby Generated";
            PlayerSettings.productName = BuildInfo.GameTitle;
            PlayerSettings.bundleVersion = BuildInfo.Version;
            PlayerSettings.runInBackground = true;
            PlayerSettings.colorSpace = ColorSpace.Gamma;
            QualitySettings.vSyncCount = 0;
            QualitySettings.antiAliasing = 2;
            Application.targetFrameRate = 60;
            ConfigureWebGLCompression();
        }

        private static void ConfigureWebGLCompression()
        {
            System.Type webglType = typeof(PlayerSettings).GetNestedType("WebGL");
            if (webglType == null)
            {
                return;
            }

            System.Reflection.BindingFlags flags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static;
            System.Reflection.PropertyInfo compression = webglType.GetProperty("compressionFormat", flags);
            if (compression != null && compression.PropertyType.IsEnum)
            {
                object disabled = System.Enum.Parse(compression.PropertyType, "Disabled");
                compression.SetValue(null, disabled, null);
            }

            System.Reflection.PropertyInfo fallback = webglType.GetProperty("decompressionFallback", flags);
            if (fallback != null && fallback.PropertyType == typeof(bool))
            {
                fallback.SetValue(null, true, null);
            }
        }

        private static void CreateMaterialAssets()
        {
            string[] keys =
            {
                "PlayerBody", "PlayerTrim", "PlayerEyeGlow", "Platform", "PlatformEdge", "Route", "Optional", "Danger", "CoreGlow", "GateGlow", "LaserGlow", "StormGlow", "BoostGlow", "LaunchGlow", "Wind", "Gravity", "Chip", "Memory", "Cloud", "SkyIsland"
            };

            foreach (string key in keys)
            {
                string path = "Assets/Materials/GC_" + key + ".mat";
                if (!File.Exists(path))
                {
                    Material material = new Material(Shader.Find("Standard"));
                    material.CopyPropertiesFromMaterial(MaterialLibrary.Get(key));
                    AssetDatabase.CreateAsset(material, path);
                }
            }
        }

        private static void CreateBootScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var loader = new GameObject("Boot Loader");
            loader.AddComponent<SceneLoader>();
            var manager = new GameObject("GameManager");
            manager.AddComponent<GameManager>();
            EditorSceneManager.SaveScene(scene, "Assets/Scenes/Boot.unity");
        }

        private static void CreateMainMenuScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("Main Menu");
            root.AddComponent<MainMenuUI>();
            EditorSceneManager.SaveScene(scene, "Assets/Scenes/MainMenu.unity");
        }

        private static void CreateGameScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var level = new GameObject("Level Manager");
            level.AddComponent<LevelManager>();
            EditorSceneManager.SaveScene(scene, "Assets/Scenes/Game.unity");
        }

        private static void ConfigureBuildScenes()
        {
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene("Assets/Scenes/Boot.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/Game.unity", true)
            };
        }
    }
}
