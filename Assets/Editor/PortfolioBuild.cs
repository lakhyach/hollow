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

            MakeWebGLTemplateResponsive(report.summary.outputPath);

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

    private static void MakeWebGLTemplateResponsive(string buildPath)
    {
        string buildDirectory = Directory.Exists(buildPath)
            ? buildPath
            : Path.GetDirectoryName(buildPath);
        string indexPath = Path.Combine(buildDirectory, "index.html");
        string stylePath = Path.Combine(buildDirectory, "TemplateData", "style.css");

        if (!File.Exists(indexPath) || !File.Exists(stylePath))
        {
            throw new FileNotFoundException(
                "The WebGL template is missing its index or stylesheet.",
                !File.Exists(indexPath) ? indexPath : stylePath);
        }

        string html = File.ReadAllText(indexPath)
            .Replace("canvas.style.width = \"960px\";", "canvas.style.width = \"100%\";")
            .Replace("canvas.style.height = \"600px\";", "canvas.style.height = \"100%\";");
        File.WriteAllText(indexPath, html);

        string css = File.ReadAllText(stylePath);
        string responsiveRules = "html, body { width: 100%; height: 100%; overflow: hidden }\n" +
            "body { padding: 0; margin: 0 }\n" +
            "#unity-container { position: relative; width: 100%; height: 100%; overflow: hidden }\n" +
            "#unity-container.unity-desktop { left: auto; top: auto; transform: none }\n" +
            "#unity-canvas { display: block; width: 100%; height: 100%; background: #231F20 }\n";

        if (!css.Contains("#unity-container { position: relative; width: 100%; height: 100%; overflow: hidden }"))
        {
            css = responsiveRules + css;
            File.WriteAllText(stylePath, css);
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
        return Path.Combine(projectPath, "Build", "HOLLOW.exe");
    }
}
