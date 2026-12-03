using System;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class PortfolioBranding
{
    private const string ProductName = "HOLLOW";
    private const string PortfolioVersion = "1.2.2";
    private const string IconPath = "Assets/_Branding/HollowIcon.png";
    private const string OriginalTitlePath = "Assets/_Resources/Textures/Sprites/UI/2D UI Pack/Sprites/TitleBG.png";
    private const string HollowTitlePath = "Assets/_Branding/HollowTitleBG.png";
    private const string CharacterSelectorScenePath = "Assets/_Scenes/CharacterSelectorScene.unity";
    private const string CurrentPlayerPath = "Assets/ScriptableObjects/Player/PlayerDetails/CurrentPlayer.asset";

    [MenuItem("Tools/Portfolio/Apply HOLLOW branding")]
    public static void ApplyHollowBranding()
    {
        PlayerSettings.companyName = "Lakhya Portfolio";
        PlayerSettings.productName = ProductName;
        PlayerSettings.bundleVersion = PortfolioVersion;

        ApplyStandaloneIcon();
        ReplacePlayerFacingLabels();
        UpdateCharacterSelectorScene();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("HOLLOW branding applied.");
    }

    private static void ApplyStandaloneIcon()
    {
        Texture2D icon = AssetDatabase.LoadAssetAtPath<Texture2D>(IconPath);
        if (icon == null)
        {
            throw new InvalidOperationException($"Could not load the HOLLOW icon at {IconPath}.");
        }

        int[] iconSizes = PlayerSettings.GetIconSizesForTargetGroup(BuildTargetGroup.Standalone);
        if (iconSizes == null || iconSizes.Length == 0)
        {
            Debug.LogWarning("This Editor does not expose Standalone application icon sizes; leaving the current application icon unchanged.");
            return;
        }

        Texture2D[] icons = Enumerable.Repeat(icon, iconSizes.Length).ToArray();
        PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Standalone, icons);
    }

    private static void ReplacePlayerFacingLabels()
    {
        var currentPlayer = AssetDatabase.LoadMainAssetAtPath(CurrentPlayerPath);
        if (currentPlayer == null)
        {
            throw new InvalidOperationException($"Could not load the current player data at {CurrentPlayerPath}.");
        }

        var serializedPlayer = new SerializedObject(currentPlayer);
        SerializedProperty playerName = serializedPlayer.FindProperty("playerName");
        if (playerName == null)
        {
            throw new InvalidOperationException("The current player asset no longer has a playerName field.");
        }

        playerName.stringValue = "ROOK";
        serializedPlayer.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(currentPlayer);
    }

    private static void UpdateCharacterSelectorScene()
    {
        Sprite originalTitle = AssetDatabase.LoadAssetAtPath<Sprite>(OriginalTitlePath);
        Sprite hollowTitle = AssetDatabase.LoadAssetAtPath<Sprite>(HollowTitlePath);
        if (originalTitle == null || hollowTitle == null)
        {
            throw new InvalidOperationException("The original title background or HOLLOW title artwork could not be loaded.");
        }

        var scene = EditorSceneManager.OpenScene(CharacterSelectorScenePath, OpenSceneMode.Single);
        int titleImageCount = 0;
        int characterNameCount = 0;
        int creditsCount = 0;

        foreach (var root in scene.GetRootGameObjects())
        {
            foreach (SpriteRenderer renderer in root.GetComponentsInChildren<SpriteRenderer>(true))
            {
                if (renderer.sprite == originalTitle || renderer.sprite == hollowTitle ||
                    (renderer.sprite != null &&
                     (AssetDatabase.GetAssetPath(renderer.sprite) == OriginalTitlePath ||
                      AssetDatabase.GetAssetPath(renderer.sprite) == HollowTitlePath)))
                {
                    renderer.sprite = hollowTitle;
                    EditorUtility.SetDirty(renderer);
                    titleImageCount++;
                }
            }

            foreach (Image image in root.GetComponentsInChildren<Image>(true))
            {
                if (image.sprite == originalTitle || image.sprite == hollowTitle ||
                    (image.sprite != null &&
                     (AssetDatabase.GetAssetPath(image.sprite) == OriginalTitlePath ||
                      AssetDatabase.GetAssetPath(image.sprite) == HollowTitlePath)))
                {
                    image.sprite = hollowTitle;
                    EditorUtility.SetDirty(image);
                    titleImageCount++;
                }
            }

            foreach (TMP_Text text in root.GetComponentsInChildren<TMP_Text>(true))
            {
                string label = text.text.Trim();
                if (string.Equals(label, "The Chad", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(label, "The Vanguard", StringComparison.OrdinalIgnoreCase))
                {
                    text.text = "The Vanguard";
                    EditorUtility.SetDirty(text);
                    characterNameCount++;
                }
                else if (label.StartsWith("Game by ", StringComparison.OrdinalIgnoreCase) ||
                         label.StartsWith("Original team:", StringComparison.OrdinalIgnoreCase) ||
                         label.StartsWith("Based on an existing student project", StringComparison.OrdinalIgnoreCase) ||
                         label.StartsWith("An independent extension of an existing student game", StringComparison.OrdinalIgnoreCase) ||
                         label.StartsWith("FIVE FLOORS BELOW", StringComparison.OrdinalIgnoreCase))
                {
                    text.text = "FIVE FLOORS BELOW. ONE SIGNAL LEFT.\nDescend, survive, and trace the source.";
                    EditorUtility.SetDirty(text);
                    creditsCount++;
                }
            }
        }

        if (titleImageCount == 0)
        {
            throw new InvalidOperationException("No Character Selector image referenced the original title artwork; scene was not saved.");
        }

        if (creditsCount == 0)
        {
            throw new InvalidOperationException("The attribution notice was not found; scene was not saved.");
        }

        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene))
        {
            throw new InvalidOperationException("Unity could not save the updated Character Selector scene.");
        }

        Debug.Log($"Updated {titleImageCount} title image(s), {characterNameCount} class label(s), and the title copy.");
    }
}
