using UnityEngine;

/// <summary>
/// Keeps the native pointer visible for the player. The previous custom UI pointer hid the
/// operating-system cursor and could leave its placeholder sprite stuck over the game canvas.
/// </summary>
public class ScreenCursor : MonoBehaviour
{
    private void Awake()
    {
        KeepNativeCursorVisible();

        // Disable the whole placeholder object. Scene instances override its missing sprite,
        // which Unity renders as a solid tinted rectangle even when the prefab Image is off.
        gameObject.SetActive(false);
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus)
        {
            KeepNativeCursorVisible();
        }
    }

    private void OnApplicationPause(bool isPaused)
    {
        if (!isPaused)
        {
            KeepNativeCursorVisible();
        }
    }

    private static void KeepNativeCursorVisible()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
