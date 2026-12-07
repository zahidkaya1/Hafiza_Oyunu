using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Persistent, input-transparent FPS overlay on an independent Canvas.</summary>
public sealed class FPSCounter : MonoBehaviour
{
    private static FPSCounter instance;
    private static bool mobileLayout, menuLayout;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetLayoutContext()
    {
        mobileLayout = false;
        menuLayout = false;
    }

    // Called only when the scene UI is laid out, not during each FPS sample.
    public static void SetLayoutContext(bool phone, bool menu)
    {
        if (mobileLayout == phone && menuLayout == menu) return;
        mobileLayout = phone;
        menuLayout = menu;
        if (instance && instance.gameObject.activeSelf) instance.UpdatePlacement();
    }
    private RectTransform safeRoot, badge;
    private TMP_Text label;
    private PerformanceManager.FpsCorner corner;
    private Rect lastSafe;
    private int lastWidth, lastHeight;
    private float averageFrameTime;
    private float displayElapsed;
    private const float DisplayInterval = 1f;
    private int lastFps = -1;
    private const float SmoothingSeconds = .25f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Initialize()
    {
        ApplyPreferences();
    }

    public static void ApplyPreferences()
    {
        if (!PerformanceManager.ShowFps)
        {
            if (instance) instance.gameObject.SetActive(false);
            return;
        }
        if (!instance)
        {
            var root = new GameObject("PixelFPSCounter", typeof(RectTransform));
            root.SetActive(false);
            DontDestroyOnLoad(root);
            instance = root.AddComponent<FPSCounter>();
            instance.Build();
        }
        instance.corner = PerformanceManager.CounterCorner;
        if (!instance.gameObject.activeSelf) instance.gameObject.SetActive(true);
        instance.UpdatePlacement();
    }

    private void Build()
    {
        var canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 32760;
        var scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 1f;
        // No GraphicRaycaster: this Canvas cannot intercept pointer input.
        safeRoot = new GameObject("SafeArea", typeof(RectTransform)).GetComponent<RectTransform>();
        safeRoot.SetParent(transform, false);
        badge = new GameObject("FpsBadge", typeof(RectTransform), typeof(Image)).GetComponent<RectTransform>();
        badge.SetParent(safeRoot, false);
        badge.sizeDelta = new Vector2(112f, 26f);
        var bg = badge.GetComponent<Image>();
        bg.color = new Color32(20, 14, 39, 205);
        bg.raycastTarget = false;
        var text = new GameObject("FpsText", typeof(RectTransform));
        text.transform.SetParent(badge, false);
        label = text.AddComponent<TextMeshProUGUI>();
        label.raycastTarget = false;
        label.richText = false;
        label.alignment = TextAlignmentOptions.Center;
        label.fontSize = 19f;
        label.color = new Color32(139, 235, 164, 255);
        PixelUiSkin.SetFont(label, PixelUiSkin.TextWeight.SemiBold);
        label.rectTransform.anchorMin = Vector2.zero;
        label.rectTransform.anchorMax = Vector2.one;
        label.rectTransform.offsetMin = new Vector2(3, 1);
        label.rectTransform.offsetMax = new Vector2(-3, -1);
        label.text = "-- FPS";
    }

    private void OnEnable()
    {
        ResetSample();
    }

    private void ResetSample()
    {
        averageFrameTime = 0f;
        displayElapsed = 0f;
        lastFps = -1;
        if (label) label.text = "-- FPS";
    }

    private void UpdatePlacement()
    {
        if (!safeRoot || !badge || Screen.width <= 0 || Screen.height <= 0) return;
        lastWidth = Screen.width;
        lastHeight = Screen.height;
        lastSafe = Screen.safeArea;
        safeRoot.anchorMin = new Vector2(lastSafe.xMin / lastWidth, lastSafe.yMin / lastHeight);
        safeRoot.anchorMax = new Vector2(lastSafe.xMax / lastWidth, lastSafe.yMax / lastHeight);
        safeRoot.offsetMin = safeRoot.offsetMax = Vector2.zero;
        bool right = corner == PerformanceManager.FpsCorner.TopRight || corner == PerformanceManager.FpsCorner.BottomRight;
        bool top = corner == PerformanceManager.FpsCorner.TopLeft || corner == PerformanceManager.FpsCorner.TopRight;
        var anchor = new Vector2(right ? 1f : 0f, top ? 1f : 0f);
        badge.anchorMin = badge.anchorMax = badge.pivot = anchor;
        // Some rounded display corners extend beyond the reported Safe Area.
        // Extra padding uses the same 720-reference-height units as the scene UI.
        bool mobile = Application.isMobilePlatform || (Application.isEditor && mobileLayout);
        float insetX = mobile ? 60f : 5f;
        float insetY = mobile ? 12f : 3f;
        // Keep the top-right counter clear of the mobile menu's settings gear.
        if (mobile && menuLayout && right && top) insetX = 110f;
        badge.anchoredPosition = new Vector2(right ? -insetX : insetX, top ? -insetY : insetY);
    }

    private void Update()
    {
        if (lastWidth != Screen.width || lastHeight != Screen.height || lastSafe != Screen.safeArea)
            UpdatePlacement();
        float dt = Time.unscaledDeltaTime;
        if (dt <= 0f || float.IsNaN(dt) || float.IsInfinity(dt)) return;
        // Sample every frame, smooth frame duration over a short time constant.
        // The displayed number is measured, not the selected FPS target.
        averageFrameTime = averageFrameTime <= 0f ? dt :
            Mathf.Lerp(averageFrameTime, dt, 1f - Mathf.Exp(-dt / SmoothingSeconds));
        // Keep sampling every frame, but refresh the visible number at most once per second.
        displayElapsed += dt;
        if (displayElapsed < DisplayInterval) return;
        displayElapsed = 0f;

        int fps = Mathf.Clamp(Mathf.RoundToInt(1f / averageFrameTime), 0, 99999);
        if (fps == lastFps || !label) return;
        lastFps = fps;
        label.SetText("{0:0} FPS", (float)fps);
    }

    private void OnApplicationFocus(bool focused)
    {
        if (focused) ResetSample();
    }

    private void OnApplicationPause(bool paused)
    {
        if (!paused) ResetSample();
    }

    private void OnDestroy()
    {
        if (instance == this) instance = null;
    }
}
