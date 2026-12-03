using System.Collections.Generic;

[System.Serializable]
public class HighScores
{
    public const int CurrentSchemaVersion = 1;

    public int schemaVersion = CurrentSchemaVersion;
    public List<Score> scoreList = new List<Score>();
}
