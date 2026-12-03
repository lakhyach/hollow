using UnityEngine;

/// <summary>Small in-game badge for the daily challenge seed and share action.</summary>
public sealed class DailyChallengeHUD : MonoBehaviour
{
    private GUIStyle panelStyle;
    private GUIStyle titleStyle;
    private GUIStyle seedStyle;
    private GUIStyle buttonStyle;
    private bool copied;

    private void OnGUI()
    {
        if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "MainGameScene")
        {
            return;
        }

        EnsureStyles();
        float scale = Mathf.Clamp(Screen.height / 720f, 0.85f, 1.25f);
        float width = 204f * scale;
        float height = 78f * scale;
        Rect bounds = new Rect(Screen.width - width - 14f * scale, 14f * scale, width, height);

        GUI.Box(bounds, GUIContent.none, panelStyle);
        GUILayout.BeginArea(new Rect(bounds.x + 10f * scale, bounds.y + 6f * scale, bounds.width - 20f * scale, bounds.height - 12f * scale));
        string challengeTitle = DailyChallengeRun.IsCustomSeed
            ? "CUSTOM CHALLENGE"
            : "DAILY DUNGEON  ·  " + DailyChallengeRun.ChallengeDate;
        GUILayout.Label(challengeTitle, titleStyle);
        GUILayout.Label("SEED  " + DailyChallengeRun.Seed, seedStyle);
        if (GUILayout.Button(copied ? "SEED COPIED" : "COPY SHARE CODE", buttonStyle))
        {
            GUIUtility.systemCopyBuffer = DailyChallengeRun.Seed.ToString();
            copied = true;
        }
        GUILayout.EndArea();
    }

    private void EnsureStyles()
    {
        if (panelStyle != null)
        {
            return;
        }

        panelStyle = new GUIStyle(GUI.skin.box)
        {
            normal = { background = Texture2D.grayTexture, textColor = Color.white },
            border = new RectOffset(6, 6, 6, 6),
            padding = new RectOffset(0, 0, 0, 0)
        };
        titleStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 10,
            fontStyle = FontStyle.Bold,
            normal = { textColor = new Color(0.78f, 0.85f, 0.91f) }
        };
        seedStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 15,
            fontStyle = FontStyle.Bold,
            normal = { textColor = Color.white }
        };
        buttonStyle = new GUIStyle(GUI.skin.button)
        {
            fontSize = 10,
            fontStyle = FontStyle.Bold,
            fixedHeight = 23f
        };
    }
}
