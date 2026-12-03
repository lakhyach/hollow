using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine.EventSystems;
using UnityEngine;

public static class PortfolioBuild
{
    [MenuItem("Tools/Portfolio/Build Windows (Mono)")]
    public static void BuildWindowsMono()
    {
        RemoveAdditiveMenuEventSystemDuplicate();

        string outputPath = GetBuildOutputPath();
        string outputDirectory = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(outputDirectory))
        {
            Directory.CreateDirectory(outputDirectory);
        }

        string[] scenes = EditorBuildSettings.scenes
            .Where(scene => scene.enabled)
            .Select(scene => scene.path)
            .ToArray();

        if (scenes.Length == 0)
        {
            throw new InvalidOperationException("No enabled scenes are configured in Build Settings.");
        }

        ScriptingImplementation originalBackend =
            PlayerSettings.GetScriptingBackend(BuildTargetGroup.Standalone);

        try
        {
            PlayerSettings.SetScriptingBackend(
                BuildTargetGroup.Standalone,
                ScriptingImplementation.Mono2x);

            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = outputPath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            });

            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Windows build failed with result {report.summary.result}.");
            }

            Debug.Log($"Windows build completed: {report.summary.outputPath}");
        }
        finally
        {
            PlayerSettings.SetScriptingBackend(
                BuildTargetGroup.Standalone,
                originalBackend);
        }
    }

    [MenuItem("Tools/Portfolio/Build WebGL")]
    public static void BuildWebGL()
    {
        string outputPath = GetBuildOutputPath();
        string[] scenes = EditorBuildSettings.scenes
            .Where(scene => scene.enabled)
            .Select(scene => scene.path)
            .ToArray();

        if (scenes.Length == 0)
        {
            throw new InvalidOperationException("No enabled scenes are configured in Build Settings.");
        }

        bool originalDecompressionFallback = PlayerSettings.WebGL.decompressionFallback;
        try
        {
            // Static hosts such as GitHub Pages cannot configure Content-Encoding headers.
            PlayerSettings.WebGL.decompressionFallback = true;
            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = outputPath,
                target = BuildTarget.WebGL,
                options = BuildOptions.None
            });

            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"WebGL build failed with result {report.summary.result}.");
            }

            Debug.Log($"WebGL build completed: {report.summary.outputPath}");
        }
        finally
        {
            PlayerSettings.WebGL.decompressionFallback = originalDecompressionFallback;
        }
    }

    private static void RemoveAdditiveMenuEventSystemDuplicate()
    {
        const string scenePath = "Assets/_Scenes/CharacterSelectorScene.unity";
        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        var duplicate = GameObject.Find("EventSystem");

        if (duplicate != null && duplicate.scene == scene &&
            duplicate.GetComponent<EventSystem>() != null)
        {
            UnityEngine.Object.DestroyImmediate(duplicate);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("Removed the extra EventSystem from the additive character selector scene.");
        }
    }

    private static string GetBuildOutputPath()
    {
        string[] arguments = System.Environment.GetCommandLineArgs();
        for (int index = 0; index < arguments.Length - 1; index++)
        {
            if (string.Equals(arguments[index], "-buildOutput", StringComparison.OrdinalIgnoreCase))
            {
                return arguments[index + 1];
            }
        }

        string projectPath = Directory.GetParent(Application.dataPath).FullName;
        return Path.Combine(projectPath, "Build", "DescentIntoMadness.exe");
    }
}
