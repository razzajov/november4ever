using System.Collections.Generic;
using System.IO;
using NovemberForever.Game;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace NovemberForever.EditorTools
{
    /// <summary>
    /// Run from the command line:
    ///   Unity -batchmode -quit -projectPath . -executeMethod NovemberForever.EditorTools.BuildTools.BuildWindows
    /// </summary>
    public static class BuildTools
    {
        const string MainScene = "Assets/NovemberForever/Scenes/Main.unity";
        const string TownScene = "Assets/Town/Scenes/CoreStrip.unity";
        const string GreyBox = "Assets/NovemberForever/Resources/GreyBox.mat";

        /// <summary>Creates the bootstrap scene if it is missing and sets the build's scene list.</summary>
        [MenuItem("November Forever/Set Up Scenes")]
        public static void Setup()
        {
            if (!File.Exists(MainScene))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(MainScene));
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                new GameObject("Game").AddComponent<GameRoot>();
                EditorSceneManager.SaveScene(scene, MainScene);
            }

            // Runtime-made capsules need a material that is in the build.
            if (!File.Exists(GreyBox))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(GreyBox));
                var material = new Material(Shader.Find("Universal Render Pipeline/Simple Lit"));
                material.SetFloat("_Smoothness", 0f);
                AssetDatabase.CreateAsset(material, GreyBox);
            }

            var scenes = new List<EditorBuildSettingsScene> { new EditorBuildSettingsScene(MainScene, true) };
            if (File.Exists(TownScene)) scenes.Add(new EditorBuildSettingsScene(TownScene, true));
            else Debug.LogWarning("Town scene not found at " + TownScene + ". The game will use the plain fallback ground.");
            EditorBuildSettings.scenes = scenes.ToArray();

            PlayerSettings.productName = "November Forever";
            PlayerSettings.runInBackground = true;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.defaultScreenWidth = 1600;
            PlayerSettings.defaultScreenHeight = 900;
            PlayerSettings.resizableWindow = true;
            AssetDatabase.SaveAssets();
        }

        [MenuItem("November Forever/Build Windows Player")]
        public static void BuildWindows()
        {
            Setup();
            // -nfOut <folder> builds somewhere else, for when the usual build is open and cannot be replaced.
            string folder = "Builds/M2";
            var args = System.Environment.GetCommandLineArgs();
            for (int i = 0; i + 1 < args.Length; i++) if (args[i] == "-nfOut") folder = args[i + 1];
            var options = new BuildPlayerOptions
            {
                scenes = System.Array.ConvertAll(EditorBuildSettings.scenes, s => s.path),
                locationPathName = folder + "/NovemberForever.exe",
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.Development,
            };
            var report = BuildPipeline.BuildPlayer(options);
            Debug.Log("Build result: " + report.summary.result + ", errors " + report.summary.totalErrors);
            if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded && Application.isBatchMode)
                EditorApplication.Exit(1);
        }
    }
}
