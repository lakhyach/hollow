using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Touch-only, floating twin-stick controls for HOLLOW's mobile builds.</summary>
public sealed class MobileTouchControls
{
    private const float StickRadius = 64f;
    private const float DeadZone = 0.16f;
    private const float SafeInset = 14f;
    private static MobileTouchControls instance;
    private static Font touchFont;
    private static Sprite stickSprite;
    private static Sprite knobSprite;

    private readonly Canvas canvas;
    private readonly RectTransform canvasRect;
    private readonly RectTransform moveBase;
    private readonly RectTransform moveKnob;
    private readonly RectTransform aimBase;
    private readonly RectTransform aimKnob;
    private readonly GameObject portraitHint;
    private readonly GameObject useButton;
    private readonly GameObject reloadButton;
    private readonly GameObject previousWeaponButton;
    private readonly GameObject nextWeaponButton;
    private readonly GameObject rollButton;
    private readonly GameObject mapButton;
    private readonly GameObject pauseButton;
    private readonly Dictionary<int, TouchAction> fingers = new Dictionary<int, TouchAction>();
    private readonly Dictionary<TouchAction, GameObject> actionButtons = new Dictionary<TouchAction, GameObject>();

    private int moveFinger = -1;
    private int aimFinger = -1;
    private Vector2 moveOrigin;
    private Vector2 aimOrigin;
    private Vector2 move;
    private Vector2 aim = Vector2.right;
    private bool fireHeld;
    private bool landscapeRequestApplied;
    private bool mapMode;

    public Vector2 Move => move;
    public Vector2 Aim => aim;
    public bool HasAim { get; private set; } = true;
    public bool FireHeld => fireHeld;
    public bool RollPressed { get; private set; }
    public bool ReloadPressed { get; private set; }
    public bool UsePressed { get; private set; }
    public bool PausePressed { get; private set; }
    public bool MapPressed { get; private set; }
    public bool FullscreenPressed { get; private set; }
    public bool NextWeaponPressed { get; private set; }
    public bool PreviousWeaponPressed { get; private set; }

    private enum TouchAction { None, Move, Aim, Roll, Reload, Use, Pause, Map, Fullscreen, NextWeapon, PreviousWeapon }

    private MobileTouchControls()
    {
        GameObject root = new GameObject("HOLLOW Touch HUD", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        canvasRect = root.GetComponent<RectTransform>();

        CanvasScaler scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(960f, 540f);
        scaler.matchWidthOrHeight = 0.5f;

        moveBase = MakeStick(root.transform, "Move ring", new Color(0.70f, 0.94f, 0.34f, 0.98f));
        moveKnob = MakeStickKnob(moveBase, new Color(0.68f, 0.91f, 0.27f, 0.58f));
        aimBase = MakeStick(root.transform, "Aim ring", new Color(1f, 0.43f, 0.33f, 0.98f));
        aimKnob = MakeStickKnob(aimBase, new Color(1f, 0.43f, 0.33f, 0.82f));
        moveBase.gameObject.SetActive(false);
        aimBase.gameObject.SetActive(false);

        // Use the side gutters in landscape, away from the in-game HUD and thumb sticks.
        pauseButton = MakeActionButton(root.transform, "PAUSE", new Vector2(0.055f, 0.50f), new Vector2(66f, 36f), false, TouchAction.Pause);
        mapButton = MakeActionButton(root.transform, "MAP", new Vector2(0.94f, 0.56f), new Vector2(60f, 36f), false, TouchAction.Map);

        rollButton = MakeActionButton(root.transform, "ROLL", new Vector2(0.93f, 0.12f), new Vector2(66f, 58f), true, TouchAction.Roll);
        useButton = MakeActionButton(root.transform, "USE", new Vector2(0.78f, 0.28f), new Vector2(58f, 40f), false, TouchAction.Use);
        reloadButton = MakeActionButton(root.transform, "RELOAD", new Vector2(0.92f, 0.28f), new Vector2(68f, 40f), false, TouchAction.Reload);
        previousWeaponButton = MakeActionButton(root.transform, "−", new Vector2(0.79f, 0.44f), new Vector2(40f, 40f), false, TouchAction.PreviousWeapon);
        nextWeaponButton = MakeActionButton(root.transform, "+", new Vector2(0.91f, 0.44f), new Vector2(40f, 40f), false, TouchAction.NextWeapon);

        string portraitLabel = CanLockLandscape() ? "LANDSCAPE\nTAP TO EXPAND" : "ROTATE TO\nLANDSCAPE";
        portraitHint = MakeActionButton(root.transform, portraitLabel, new Vector2(0.5f, 0.5f), new Vector2(270f, 66f), false, TouchAction.Fullscreen);
        portraitHint.SetActive(Screen.height > Screen.width);

        SetUseAvailable(false);
        SetReloadAvailable(false);
        SetWeaponCyclingAvailable(false);
    }

    public static MobileTouchControls CreateIfSupported()
    {
        bool handheld = Application.isMobilePlatform;
#if UNITY_WEBGL && !UNITY_EDITOR
        handheld = HOLLOWIsMobileOrTablet();
#endif
        if (!handheld || !Input.touchSupported) return null;
        if (instance == null || instance.canvas == null) instance = new MobileTouchControls();
        return instance;
    }

    public static void SetVisible(bool visible)
    {
        if (instance != null && instance.canvas != null) instance.canvas.enabled = visible;
    }

    public static void SetMapMode(bool enabled)
    {
        if (instance == null || instance.canvas == null) return;
        if (instance.mapMode == enabled) return;
        instance.mapMode = enabled;
        instance.SetGameplayControlsVisible(!enabled);
    }

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern bool HOLLOWIsMobileOrTablet();

    [DllImport("__Internal")]
    private static extern bool HOLLOWCanLockLandscape();

    [DllImport("__Internal")]
    private static extern void HOLLOWRequestLandscape();
#endif

    public static void RequestLandscape()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        HOLLOWRequestLandscape();
#endif
    }

    public void SetUseAvailable(bool available)
    {
        if (useButton != null) useButton.SetActive(available && !mapMode);
    }

    public void SetReloadAvailable(bool available)
    {
        if (reloadButton != null) reloadButton.SetActive(available && !mapMode);
    }

    public void SetWeaponCyclingAvailable(bool available)
    {
        if (previousWeaponButton != null) previousWeaponButton.SetActive(available && !mapMode);
        if (nextWeaponButton != null) nextWeaponButton.SetActive(available && !mapMode);
    }

    public void ReadTouches()
    {
        RollPressed = ReloadPressed = UsePressed = PausePressed = MapPressed = FullscreenPressed = false;
        NextWeaponPressed = PreviousWeaponPressed = false;
        if (canvas == null) return;

        bool portrait = Screen.height > Screen.width;
        portraitHint.SetActive(portrait);
        fireHeld = false;

        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);
            Vector2 point = touch.position;

            if (touch.phase == TouchPhase.Began)
            {
                TouchAction action = Classify(point);
                fingers[touch.fingerId] = action;
                BeginAction(action, touch.fingerId, point);
            }

            if (!fingers.TryGetValue(touch.fingerId, out TouchAction activeAction)) continue;
            if (activeAction == TouchAction.Move && moveFinger == touch.fingerId)
            {
                UpdateStick(point, moveOrigin, moveBase, moveKnob, ref move, false);
                // Movement sets the default facing direction. A live right stick always wins.
                if (aimFinger < 0 && move.sqrMagnitude > DeadZone * DeadZone)
                {
                    aim = move.normalized;
                    HasAim = true;
                }
            }
            else if (activeAction == TouchAction.Aim && aimFinger == touch.fingerId)
            {
                UpdateStick(point, aimOrigin, aimBase, aimKnob, ref aim, true);
                float aimTravel = Vector2.Distance(point, aimOrigin) / (StickRadius * canvas.scaleFactor);
                fireHeld = aimTravel >= DeadZone;
            }

            if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
            {
                if (moveFinger == touch.fingerId)
                {
                    moveFinger = -1;
                    move = Vector2.zero;
                    moveBase.gameObject.SetActive(false);
                }
                if (aimFinger == touch.fingerId)
                {
                    aimFinger = -1;
                    aimBase.gameObject.SetActive(false);
                }
                fingers.Remove(touch.fingerId);
            }
        }

        if (portrait && Screen.fullScreen && !landscapeRequestApplied && CanLockLandscape())
        {
            Screen.autorotateToPortrait = false;
            Screen.autorotateToPortraitUpsideDown = false;
            Screen.autorotateToLandscapeLeft = true;
            Screen.autorotateToLandscapeRight = true;
            Screen.orientation = ScreenOrientation.AutoRotation;
            landscapeRequestApplied = true;
        }
    }

    private void BeginAction(TouchAction action, int fingerId, Vector2 point)
    {
        switch (action)
        {
            case TouchAction.Move:
                if (moveFinger < 0)
                {
                    moveFinger = fingerId;
                    moveOrigin = ClampStickOrigin(point);
                    PlaceStick(moveBase, moveKnob, moveOrigin);
                    moveBase.gameObject.SetActive(true);
                }
                break;
            case TouchAction.Aim:
                if (aimFinger < 0)
                {
                    aimFinger = fingerId;
                    aimOrigin = ClampStickOrigin(point);
                    PlaceStick(aimBase, aimKnob, aimOrigin);
                    aimBase.gameObject.SetActive(true);
                    HasAim = true;
                }
                break;
            case TouchAction.Roll: RollPressed = true; break;
            case TouchAction.Reload: ReloadPressed = true; break;
            case TouchAction.Use: UsePressed = true; break;
            case TouchAction.Pause: PausePressed = true; break;
            case TouchAction.Map: MapPressed = true; break;
            case TouchAction.Fullscreen: FullscreenPressed = true; break;
            case TouchAction.NextWeapon: NextWeaponPressed = true; break;
            case TouchAction.PreviousWeapon: PreviousWeaponPressed = true; break;
        }
    }

    private TouchAction Classify(Vector2 point)
    {
        TouchAction[] actions =
        {
            TouchAction.Pause, TouchAction.Map, TouchAction.Roll, TouchAction.Use,
            TouchAction.Reload, TouchAction.PreviousWeapon, TouchAction.NextWeapon, TouchAction.Fullscreen
        };
        for (int i = 0; i < actions.Length; i++)
        {
            if (actionButtons.TryGetValue(actions[i], out GameObject button) && button.activeSelf &&
                RectTransformUtility.RectangleContainsScreenPoint(button.GetComponent<RectTransform>(), point, null))
            {
                return actions[i];
            }
        }

        if (mapMode || point.y > Screen.height * 0.84f) return TouchAction.None;
        return point.x < Screen.width * 0.5f ? TouchAction.Move : TouchAction.Aim;
    }

    private Vector2 ClampStickOrigin(Vector2 point)
    {
        float radius = StickRadius * canvas.scaleFactor;
        Rect safeArea = Screen.safeArea;
        float minX = safeArea.xMin + radius + SafeInset;
        float maxX = safeArea.xMax - radius - SafeInset;
        float minY = safeArea.yMin + radius + SafeInset;
        float maxY = safeArea.yMax - radius - SafeInset;
        return new Vector2(
            minX <= maxX ? Mathf.Clamp(point.x, minX, maxX) : Screen.width * 0.5f,
            minY <= maxY ? Mathf.Clamp(point.y, minY, maxY) : Screen.height * 0.5f);
    }

    private void PlaceStick(RectTransform baseRect, RectTransform knob, Vector2 screenPoint)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPoint, null, out Vector2 localPoint);
        baseRect.anchoredPosition = localPoint;
        knob.anchoredPosition = Vector2.zero;
    }

    private void UpdateStick(Vector2 screenPoint, Vector2 origin, RectTransform baseRect, RectTransform knob, ref Vector2 value, bool aimStick)
    {
        Vector2 delta = screenPoint - origin;
        float radiusPixels = StickRadius * canvas.scaleFactor;
        Vector2 clampedPixels = Vector2.ClampMagnitude(delta, radiusPixels);
        knob.anchoredPosition = clampedPixels / canvas.scaleFactor;

        Vector2 next = clampedPixels / radiusPixels;
        if (next.magnitude < DeadZone)
        {
            if (!aimStick) value = Vector2.zero;
        }
        else
        {
            value = aimStick ? next.normalized : next;
        }
    }

    private void SetGameplayControlsVisible(bool visible)
    {
        if (rollButton != null) rollButton.SetActive(visible);
        if (mapButton != null) mapButton.SetActive(true);
        if (pauseButton != null) pauseButton.SetActive(true);
        if (visible)
        {
            if (useButton != null) useButton.SetActive(false);
            if (reloadButton != null) reloadButton.SetActive(false);
            if (previousWeaponButton != null) previousWeaponButton.SetActive(false);
            if (nextWeaponButton != null) nextWeaponButton.SetActive(false);
        }
    }

    private static bool CanLockLandscape()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        return HOLLOWCanLockLandscape();
#else
        return false;
#endif
    }

    private static RectTransform MakeStick(Transform parent, string name, Color ring)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(142f, 142f);
        Image image = go.GetComponent<Image>();
        if (stickSprite == null) stickSprite = CreateCircleSprite(true);
        image.sprite = stickSprite;
        image.color = ring;
        image.raycastTarget = false;
        return rect;
    }

    private static RectTransform MakeStickKnob(Transform parent, Color color)
    {
        GameObject go = new GameObject("Thumb", typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(58f, 58f);
        Image image = go.GetComponent<Image>();
        if (knobSprite == null) knobSprite = CreateCircleSprite(false);
        image.sprite = knobSprite;
        image.color = color;
        image.raycastTarget = false;
        return rect;
    }

    private static Sprite CreateCircleSprite(bool outlined)
    {
        const int size = 128;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.name = outlined ? "HOLLOW Touch Stick Ring" : "HOLLOW Touch Stick Knob";
        texture.filterMode = FilterMode.Bilinear;
        texture.wrapMode = TextureWrapMode.Clamp;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x + 0.5f - size * 0.5f) / (size * 0.5f);
                float dy = (y + 0.5f - size * 0.5f) / (size * 0.5f);
                float distance = Mathf.Sqrt(dx * dx + dy * dy);
                float alpha;
                if (outlined)
                {
                    float fill = 1f - SmoothStepEdge(0.77f, 0.83f, distance);
                    float rim = SmoothStepEdge(0.72f, 0.78f, distance) * (1f - SmoothStepEdge(0.91f, 0.96f, distance));
                    alpha = Mathf.Max(fill * 0.18f, rim * 0.98f);
                }
                else
                {
                    alpha = 1f - SmoothStepEdge(0.86f, 0.98f, distance);
                }
                texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }
        texture.Apply(false, false);
        return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), size, 0, SpriteMeshType.FullRect);
    }

    private static float SmoothStepEdge(float edge0, float edge1, float value)
    {
        float t = Mathf.Clamp01((value - edge0) / (edge1 - edge0));
        return t * t * (3f - 2f * t);
    }

    private GameObject MakeActionButton(Transform parent, string label, Vector2 anchor, Vector2 size, bool primary, TouchAction action)
    {
        GameObject go = new GameObject(label + " Control", typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = anchor;
        rect.sizeDelta = size;
        Image image = go.GetComponent<Image>();
        image.color = primary ? new Color(0.96f, 0.34f, 0.25f, 0.82f) : new Color(0.07f, 0.10f, 0.04f, 0.78f);
        image.raycastTarget = false;
        Outline outline = go.AddComponent<Outline>();
        outline.effectColor = primary ? new Color(1f, 0.65f, 0.37f, 0.93f) : new Color(0.69f, 0.91f, 0.29f, 0.88f);
        outline.effectDistance = new Vector2(2f, -2f);
        AddLabel(go.transform, label, primary);
        actionButtons[action] = go;
        return go;
    }

    private static void AddLabel(Transform parent, string label, bool primary = false)
    {
        GameObject go = new GameObject("Label", typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        Text text = go.GetComponent<Text>();
        text.text = label;
        text.alignment = TextAnchor.MiddleCenter;
        if (touchFont == null) touchFont = Resources.Load<Font>("HOLLOWTouchFont");
        text.font = touchFont != null ? touchFont : Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = label.Length > 4 ? 12 : 16;
        text.fontStyle = FontStyle.Bold;
        text.color = primary ? new Color(0.17f, 0.10f, 0.04f, 1f) : new Color(0.85f, 0.97f, 0.53f, 1f);
        text.raycastTarget = false;
    }
}
