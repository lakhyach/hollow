using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Gives everyone the same daily dungeon seed and accepts an explicit share code.
/// This is a portfolio addition; it does not change the original dungeon generator.
/// </summary>
public static class DailyChallengeRun
{
    public static int Seed { get; private set; }
    public static string ChallengeDate { get; private set; }
    public static bool IsCustomSeed { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void InitializeBeforeFirstScene()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        BeginRun();
    }

    public static void BeginRun()
    {
        ChallengeDate = DateTime.UtcNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        IsCustomSeed = TryReadCustomSeed(out int customSeed);
        Seed = IsCustomSeed ? customSeed : int.Parse(DateTime.UtcNow.ToString("yyyyMMdd", CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
        UnityEngine.Random.InitState(Seed);
    }

    private static bool TryReadCustomSeed(out int seed)
    {
        string[] arguments = System.Environment.GetCommandLineArgs();
        for (int index = 0; index < arguments.Length - 1; index++)
        {
            if ((arguments[index] == "-runSeed" || arguments[index] == "--runSeed") &&
                int.TryParse(arguments[index + 1], NumberStyles.Integer, CultureInfo.InvariantCulture, out seed))
            {
                return true;
            }
        }

        string absoluteUrl = Application.absoluteURL;
        if (Uri.TryCreate(absoluteUrl, UriKind.Absolute, out Uri parsedUrl))
        {
            foreach (string part in parsedUrl.Query.TrimStart('?').Split('&'))
            {
                string[] pair = part.Split(new[] { '=' }, 2);
                if (pair.Length == 2 && pair[0] == "seed" &&
                    int.TryParse(Uri.UnescapeDataString(pair[1]), NumberStyles.Integer, CultureInfo.InvariantCulture, out seed))
                {
                    return true;
                }
            }
        }

        seed = 0;
        return false;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != "MainGameScene")
        {
            return;
        }

        GameManager gameManager = UnityEngine.Object.FindObjectOfType<GameManager>();
        if (gameManager != null && gameManager.GetComponent<DailyChallengeHUD>() == null)
        {
            gameManager.gameObject.AddComponent<DailyChallengeHUD>();
        }
    }
}
