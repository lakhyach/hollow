using System;
using System.IO;
using UnityEngine;

public class HighScoreManager : SingletonMonobehaviour<HighScoreManager>
{
    private const string SaveFileName = "HollowHighScores.json";
    private const string PreviousSaveFileName = "DescentIntoMadnessHighScores.json";
    private const string LegacySaveFileName = "DungeonGunnerHighScores.dat";

    private HighScores highScores = new HighScores();

    private string SaveFilePath => Path.Combine(Application.persistentDataPath, SaveFileName);
    private string LegacySaveFilePath => Path.Combine(Application.persistentDataPath, LegacySaveFileName);
    private string PreviousSaveFilePath => GetPreviousSaveFilePath();

    protected override void Awake()
    {
        base.Awake();
        LoadScores();
    }

    private void LoadScores()
    {
        highScores = new HighScores();

        if (!File.Exists(SaveFilePath))
        {
            MigratePreviousPortfolioSave();

            if (File.Exists(SaveFilePath))
            {
                LoadScores();
                return;
            }

            if (File.Exists(LegacySaveFilePath))
            {
                Debug.LogWarning(
                    "A legacy leaderboard save was found but was not loaded. " +
                    "It is preserved on disk; binary deserialization is disabled for safety.");
            }

            return;
        }

        try
        {
            string json = File.ReadAllText(SaveFilePath);
            HighScores loadedScores = JsonUtility.FromJson<HighScores>(json);

            if (loadedScores == null || loadedScores.schemaVersion != HighScores.CurrentSchemaVersion || loadedScores.scoreList == null)
            {
                throw new InvalidDataException("The leaderboard file has an unsupported or invalid format.");
            }

            loadedScores.scoreList.RemoveAll(score => score == null);
            loadedScores.scoreList.Sort((first, second) => second.playerScore.CompareTo(first.playerScore));

            int maximumScoreCount = Mathf.Max(0, Settings.numberOfHighScoresToSave);
            if (loadedScores.scoreList.Count > maximumScoreCount)
            {
                loadedScores.scoreList.RemoveRange(
                    maximumScoreCount,
                    loadedScores.scoreList.Count - maximumScoreCount);
            }

            highScores = loadedScores;
        }
        catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException || exception is ArgumentException || exception is InvalidDataException)
        {
            Debug.LogWarning("Could not load the leaderboard. A fresh leaderboard will be used. " + exception.Message);
            highScores = new HighScores();
        }
    }

    private string GetPreviousSaveFilePath()
    {
        DirectoryInfo companyDirectory = Directory.GetParent(Application.persistentDataPath);
        DirectoryInfo localLowDirectory = companyDirectory?.Parent;
        if (localLowDirectory == null)
        {
            return null;
        }

        return Path.Combine(
            localLowDirectory.FullName,
            "UWO2024",
            "Descent into Madness",
            PreviousSaveFileName);
    }

    private void MigratePreviousPortfolioSave()
    {
        string previousPath = PreviousSaveFilePath;
        if (string.IsNullOrEmpty(previousPath) || !File.Exists(previousPath))
        {
            return;
        }

        try
        {
            string destinationDirectory = Path.GetDirectoryName(SaveFilePath);
            if (!string.IsNullOrEmpty(destinationDirectory))
            {
                Directory.CreateDirectory(destinationDirectory);
            }

            File.Copy(previousPath, SaveFilePath, false);
            Debug.Log("Migrated the portfolio edition leaderboard to the HOLLOW save location.");
        }
        catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException || exception is ArgumentException)
        {
            Debug.LogWarning("The previous leaderboard could not be migrated. The original file was left in place. " + exception.Message);
        }
    }

    public void AddScore(Score score, int rank)
    {
        if (score == null || Settings.numberOfHighScoresToSave <= 0 || rank <= 0)
        {
            return;
        }

        if (highScores == null || highScores.scoreList == null)
        {
            highScores = new HighScores();
        }

        int insertIndex = Mathf.Clamp(rank - 1, 0, highScores.scoreList.Count);
        if (insertIndex >= Settings.numberOfHighScoresToSave)
        {
            return;
        }

        highScores.scoreList.Insert(insertIndex, score);
        if (highScores.scoreList.Count > Settings.numberOfHighScoresToSave)
        {
            highScores.scoreList.RemoveAt(Settings.numberOfHighScoresToSave);
        }

        SaveScores();
    }

    private void SaveScores()
    {
        try
        {
            string json = JsonUtility.ToJson(highScores);
            File.WriteAllText(SaveFilePath, json);
        }
        catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException || exception is ArgumentException)
        {
            Debug.LogError("Could not save the leaderboard. " + exception.Message);
        }
    }

    public HighScores GetHighScores()
    {
        return highScores;
    }

    public int GetRank(long playerScore)
    {
        int maximumScoreCount = Mathf.Max(0, Settings.numberOfHighScoresToSave);
        if (maximumScoreCount == 0)
        {
            return 0;
        }

        if (highScores == null || highScores.scoreList == null || highScores.scoreList.Count == 0)
        {
            return 1;
        }

        for (int i = 0; i < highScores.scoreList.Count; i++)
        {
            if (playerScore >= highScores.scoreList[i].playerScore)
            {
                return i + 1;
            }
        }

        return highScores.scoreList.Count < maximumScoreCount
            ? highScores.scoreList.Count + 1
            : 0;
    }
}
