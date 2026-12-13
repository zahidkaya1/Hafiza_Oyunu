using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

// Scene-local pixel tooltip. Original serialized references remain valid.
[DefaultExecutionOrder(1000)]
public class TooltipManager : MonoBehaviour
{
    public static TooltipManager Instance;
    [Header("Tooltip UI")]
    [SerializeField] private GameObject tooltipPanel;
    [SerializeField] private TMP_Text tooltipText;
    [SerializeField] private RectTransform tooltipRect;
    [Header("Position")]
    [SerializeField] private Vector2 offset = new Vector2(0f, -60f);

    private const float Delay = .8f;
    private Canvas owner;
    private PixelGameUI layoutUI;
    private bool lastPhoneLayout;
    private readonly Vector3[] targetCorners = new Vector3[4];

    // Device builds use the actual platform. The Editor can preview touch UI
    // with the same scene-persistent profile used by PixelGameUI.
    private bool PhoneLayout => Application.isEditor && layoutUI
        ? layoutUI.UsesPhoneLayout : Application.isMobilePlatform;
    private RectTransform root, panel;
    private Image background, divider;
    private TMP_Text heading, body;
    private readonly Dictionary<GameObject, PixelTooltipTarget> targets = new Dictionary<GameObject, PixelTooltipTarget>();
    private readonly List<RaycastResult> hits = new List<RaycastResult>();
    private EventSystem cachedEvents;
    private PointerEventData mouseData, touchData;
    private PixelTooltipTarget hovered, blocked, pressed;
    private Vector2 touchStart;
    private float started;
    private bool longPressed, visible;
    private string lastTitle, lastBody;
    private VisualTheme lastTheme;
    private Rect lastBounds;

    private void Awake()
    {
        Instance = this;
        if (!tooltipRect && tooltipPanel) tooltipRect = tooltipPanel.GetComponent<RectTransform>();
        HideLegacy();
    }

    public static TooltipManager Install(Canvas canvas)
    {
        if (!canvas) return null;
        var manager = Instance;
        if (!manager || !manager.isActiveAndEnabled || manager.gameObject.scene != canvas.gameObject.scene)
            manager = canvas.GetComponent<TooltipManager>();
        if (!manager) manager = canvas.gameObject.AddComponent<TooltipManager>();
        Instance = manager;
        manager.Bind(canvas);
        return manager;
    }

    private void HideLegacy()
    {
        if (tooltipPanel && !transform.IsChildOf(tooltipPanel.transform)) tooltipPanel.SetActive(false);
    }

    private void Bind(Canvas canvas)
    {
        if (owner == canvas && panel) return;
        Clear();
        HideLegacy();
        if (panel) Destroy(panel.gameObject);
        targets.Clear();
        owner = canvas;
        layoutUI = canvas.GetComponent<PixelGameUI>();
        lastPhoneLayout = PhoneLayout;
        root = canvas.transform as RectTransform;
        var go = new GameObject("PixelTooltipOverlay", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
        go.SetActive(false);
        panel = go.GetComponent<RectTransform>();
        panel.SetParent(root, false);
        panel.anchorMin = panel.anchorMax = new Vector2(.5f,.5f);
        panel.pivot = new Vector2(0,1);
        background = go.GetComponent<Image>();
        background.raycastTarget = false;
        var group = go.GetComponent<CanvasGroup>();
        group.blocksRaycasts = false;
        group.interactable = false;
        group.ignoreParentGroups = true;
        heading = CreateLabel("TooltipHeading", 23, PixelUiSkin.TextWeight.Bold);
        body = CreateLabel("TooltipDescription", 20, PixelUiSkin.TextWeight.Regular);
        divider = new GameObject("Divider", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        divider.transform.SetParent(panel,false);
        divider.raycastTarget = false;
        panel.gameObject.SetActive(false);
    }

    private TMP_Text CreateLabel(string labelName, int size, PixelUiSkin.TextWeight weight)
    {
        var go = new GameObject(labelName, typeof(RectTransform));
        go.transform.SetParent(panel,false);
        var label = go.AddComponent<TextMeshProUGUI>();
        label.raycastTarget = false;
        label.richText = false;
        label.fontSize = size;
        label.alignment = TextAlignmentOptions.TopLeft;
        // Do not inherit the global TMP wrapping default for tooltip text.
#pragma warning disable CS0618
        label.enableWordWrapping = true;
#pragma warning restore CS0618
        label.overflowMode = TextOverflowModes.Overflow;
        label.margin = Vector4.zero;
        label.enableAutoSizing = false;
        PixelUiSkin.SetFont(label,weight);
        return label;
    }

    public static string Translate(string key)
    {
        var lang = LanguageManager.Instance;
        return lang ? lang.GetText(key) : key;
    }

    public void Register(GameObject target, string titleKey, string messageKey, bool allowTouch = true)
    {
        Register(target, () => Translate(titleKey), () => Translate(messageKey), allowTouch);
    }

    public void Register(GameObject target, Func<string> title, Func<string> message, bool allowTouch = true)
    {
        if (!target) return;
        var relay = target.GetComponent<PixelTooltipTarget>();
        if (!relay) relay = target.AddComponent<PixelTooltipTarget>();
        relay.Configure(this,title,message,allowTouch);
        targets[target] = relay;
        relay.EnsureRaycast();
    }

    public void RefreshRaycasts()
    {
        foreach (var pair in targets) if (pair.Value) pair.Value.EnsureRaycast();
        // Global skin refresh may have changed these labels' color/font.
        if (panel && panel.gameObject.activeSelf) HideOverlay();
    }

    private PixelTooltipTarget Hit(Vector2 position, PointerEventData data = null)
    {
        var events = EventSystem.current;
        if (!events || !owner) return null;
        if (data == null)
        {
            if (mouseData == null || cachedEvents != events)
            { cachedEvents = events; mouseData = new PointerEventData(events); }
            mouseData.position = position;
            data = mouseData;
        }
        hits.Clear();
        events.RaycastAll(data,hits);
        if (hits.Count == 0) return null;
        // Only foremost raycast hit is considered: modal blocks underlying controls.
        for (Transform t = hits[0].gameObject.transform; t; t = t.parent)
            if (targets.TryGetValue(t.gameObject,out var target) && target && target.isActiveAndEnabled)
                return target;
        return null;
    }

    private static bool HasActiveTouch()
    {
        var touchscreen = Touchscreen.current;
        if (touchscreen == null) return false;
        foreach (var touch in touchscreen.touches)
            if (touch.press.isPressed) return true;
        return false;
    }

    private static bool IsTouchPointer(PointerEventData data)
    {
        return (data is ExtendedPointerEventData extended &&
                extended.pointerType == UIPointerType.Touch) || HasActiveTouch();
    }

    internal void BeginTouch(PixelTooltipTarget target, PointerEventData data)
    {
        if (!GameSettings.TooltipsEnabled || !owner || !target.AllowTouch || data.button != PointerEventData.InputButton.Left ||
            (!PhoneLayout && !Application.isMobilePlatform && !IsTouchPointer(data)) || pressed) return;
        HideOverlay();
        hovered = blocked = null;
        pressed = target; touchData = data; touchStart = data.position;
        started = Time.unscaledTime; longPressed = false;
    }

    internal void EndTouch(PixelTooltipTarget target, PointerEventData data)
    {
        if (pressed == target && touchData != null && data.pointerId == touchData.pointerId)
        {
            if (longPressed) data.eligibleForClick = false;
            CancelTouch();
        }
    }

    internal void TargetDisabled(PixelTooltipTarget target)
    {
        if (pressed == target) CancelTouch();
        if (hovered == target) { hovered = null; HideOverlay(); }
        if (blocked == target) blocked = null;
    }

    private void CancelTouch()
    {
        if (longPressed && touchData != null) touchData.eligibleForClick = false;
        pressed = null; touchData = null; longPressed = false;
        HideOverlay();
    }

    public void ApplyPreference()
    {
        if (!GameSettings.TooltipsEnabled)
        {
            Clear();
            HideLegacy();
        }
    }

    private void LateUpdate()
    {
        if (!GameSettings.TooltipsEnabled)
        {
            ApplyPreference();
            return;
        }
        if (!owner || !panel)
        {
            var legacyMouse = Mouse.current;
            if (tooltipPanel && tooltipPanel.activeSelf && tooltipRect && legacyMouse != null)
                tooltipRect.position = (Vector3)legacyMouse.position.ReadValue() + (Vector3)offset;
            return;
        }
        // Reset hover/press state when the preview switches platform.
        bool phone = PhoneLayout;
        if (lastPhoneLayout != phone)
        {
            lastPhoneLayout = phone;
            Clear();
        }
        if (pressed)
        {
            if (touchData == null || !pressed.isActiveAndEnabled || touchData.dragging ||
                (!longPressed && !touchData.eligibleForClick) ||
                (touchData.position-touchStart).sqrMagnitude > 196f || Hit(touchData.position,touchData) != pressed)
            { CancelTouch(); return; }
            if (Time.unscaledTime-started >= Delay)
            {
                // Unity's pointer-click dispatch checks this flag after pointer-up.
                longPressed = true;
                touchData.eligibleForClick = false;
                ShowTarget(pressed,touchData.position);
            }
            return;
        }
        var mouse = Mouse.current;
        if (phone || Application.isMobilePlatform || HasActiveTouch() || mouse == null)
        { hovered = blocked = null; HideOverlay(); return; }
        Vector2 p = mouse.position.ReadValue();
        var target = Hit(p);
        if (target != hovered)
        { hovered = target; blocked = null; started = Time.unscaledTime; HideOverlay(); }
        if (mouse.leftButton.isPressed || mouse.rightButton.isPressed || mouse.middleButton.isPressed ||
            mouse.leftButton.wasReleasedThisFrame || mouse.scroll.ReadValue().sqrMagnitude > 0)
        { blocked = target; HideOverlay(); return; }
        if (target && target != blocked && Time.unscaledTime-started >= Delay)
            ShowTarget(target,p);
        else if (!target || target == blocked)
            HideOverlay();
    }

    private Camera CanvasCamera => owner.renderMode == RenderMode.ScreenSpaceOverlay ? null : owner.worldCamera;

    private Rect Bounds()
    {
        Rect r = root.rect, safe = Screen.safeArea;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(root,safe.min,CanvasCamera,out var a) &&
            RectTransformUtility.ScreenPointToLocalPointInRectangle(root,safe.max,CanvasCamera,out var b))
            r = Rect.MinMaxRect(Mathf.Max(r.xMin,a.x),Mathf.Max(r.yMin,a.y),Mathf.Min(r.xMax,b.x),Mathf.Min(r.yMax,b.y));
        return Rect.MinMaxRect(r.xMin+8,r.yMin+8,r.xMax-8,r.yMax-8);
    }

    private void ShowTarget(PixelTooltipTarget target, Vector2 pointer)
    {
        bool phone = PhoneLayout;
        string title = target.Title() ?? "", message = target.Message() ?? "";
        Rect bounds = Bounds();
        if (string.IsNullOrWhiteSpace(message) || bounds.width < 60 || bounds.height < 60)
        { HideOverlay(); return; }
        bool dark = GameSettings.SelectedVisualTheme == VisualTheme.Dark;
        if (!visible || lastTitle != title || lastBody != message || lastTheme != GameSettings.SelectedVisualTheme || lastBounds != bounds)
        {
            lastTitle = title; lastBody = message; lastTheme = GameSettings.SelectedVisualTheme; lastBounds = bounds;
            // Initialize TMP on an active hierarchy before measuring in Player builds.
            // Keep the overlay invisible until its final geometry is ready.
            var group = panel.GetComponent<CanvasGroup>();
            group.alpha = 0f;
            panel.gameObject.SetActive(true);
            heading.gameObject.SetActive(true);
            body.gameObject.SetActive(true);
            PixelUiSkin.Panel(background,dark ? new Color32(51,37,87,255) : new Color32(245,235,255,255));
            heading.color = dark ? PixelUiSkin.Gold : (Color)new Color32(128,84,10,255);
            body.color = dark ? (Color)new Color32(249,243,255,255) : PixelUiSkin.Ink;
            divider.color = dark ? new Color32(143,122,191,160) : new Color32(111,86,163,135);
            PixelUiSkin.SetFont(heading,PixelUiSkin.TextWeight.Bold);
            PixelUiSkin.SetFont(body,PixelUiSkin.TextWeight.Regular);
            heading.text = title; body.text = message;
            // Measure and render with the same fixed font size and wrapping width.
            // Only shrink when the available safe-area height cannot fit the text.
            heading.enableAutoSizing = body.enableAutoSizing = false;
            float titleSize = phone ? 26f : 23f;
            float bodySize = phone ? 23f : 20f;
            float minSize = phone ? 16f : 13f;
            float width = Mathf.Min(phone ? 440f : 390f,bounds.width);
            const float paddingX = 16f, top = 12f, bottom = 16f;
            float inner = Mathf.Max(1,width-2*paddingX);
            bool hasTitle = !string.IsNullOrEmpty(title);
            float gap = hasTitle ? 12f : 0f;
            // Ellipsis depends on the current rect and must not constrain measurement.
            heading.overflowMode = body.overflowMode = TextOverflowModes.Overflow;
            float measureHeight = Mathf.Max(2048f,bounds.height);
            SetRect(heading.rectTransform,paddingX,top,inner,measureHeight);
            SetRect(body.rectTransform,paddingX,top,inner,measureHeight);
            float th, bh, required;
            while (true)
            {
                heading.fontSize = titleSize; body.fontSize = bodySize;
                // Force the first mesh while active, and use a finite measuring height.
                // A minimum line height also guards against a transient zero measurement.
                heading.ForceMeshUpdate(true,true);
                body.ForceMeshUpdate(true,true);
                th = hasTitle ? Mathf.Ceil(Mathf.Max(titleSize*1.35f,heading.GetPreferredValues(title,inner,measureHeight).y))+4f : 0f;
                bh = Mathf.Ceil(Mathf.Max(bodySize*1.35f,body.GetPreferredValues(message,inner,measureHeight).y))+4f;
                required = top+th+gap+bh+bottom;
                if (required <= bounds.height || (titleSize <= minSize && bodySize <= minSize)) break;
                titleSize = Mathf.Max(minSize,titleSize-1f);
                bodySize = Mathf.Max(minSize,bodySize-1f);
            }
            float height = Mathf.Min(bounds.height,required);
            // Extreme viewport fallback: reserve room for both labels. Ellipsis
            // prevents text escaping the frame if even the minimum size cannot fit.
            float available = Mathf.Max(2f,height-top-bottom-gap);
            if (th+bh > available && hasTitle)
                th = Mathf.Min(th,available*.42f);
            panel.sizeDelta = new Vector2(width,height);
            heading.gameObject.SetActive(hasTitle); divider.gameObject.SetActive(hasTitle);
            SetRect(heading.rectTransform,paddingX,top,inner,th);
            SetRect(divider.rectTransform,paddingX,top+th+4f,inner,2f);
            float bodyHeight = Mathf.Max(1f,available-th);
            SetRect(body.rectTransform,paddingX,top+th+gap,inner,bodyHeight);
            // Normal-sized tooltips use their measured dimensions. Only use
            // ellipsis if the safe area genuinely limits the available height.
            if (required > height)
                heading.overflowMode = body.overflowMode = TextOverflowModes.Ellipsis;
            heading.ForceMeshUpdate(true,true);
            body.ForceMeshUpdate(true,true);
            group.alpha = 1f;
            visible = true;
        }
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(root,pointer,CanvasCamera,out var p))
        { HideOverlay(); return; }
        float w = panel.rect.width, h = panel.rect.height;
        if (phone)
        {
            Vector2 position = MobilePosition(target,p,bounds,w,h);
            panel.localPosition = new Vector3(
                Mathf.Clamp(position.x,bounds.xMin,bounds.xMax-w),
                Mathf.Clamp(position.y,bounds.yMin+h,bounds.yMax),0);
        }
        else
        {
            // Keep the original mouse-following desktop placement.
            float x = p.x+18, y = p.y-18;
            if (x+w > bounds.xMax) x = p.x-w-18;
            if (y-h < bounds.yMin) y = p.y+h+18;
            panel.localPosition = new Vector3(Mathf.Clamp(x,bounds.xMin,bounds.xMax-w),Mathf.Clamp(y,bounds.yMin+h,bounds.yMax),0);
        }
        if (panel.GetSiblingIndex() != root.childCount-1) panel.SetAsLastSibling();
    }

    // Coordinates are in the owning Canvas, with the tooltip pivot at top-left.
    // Prefer a full placement outside both the control and the touch area.
    private Vector2 MobilePosition(PixelTooltipTarget target, Vector2 p, Rect bounds, float w, float h)
    {
        const float fingerGap = 48f;
        const float controlGap = 12f;
        Rect control = new Rect(p.x,p.y,0,0);
        if (target.transform is RectTransform rect)
        {
            rect.GetWorldCorners(targetCorners);
            Vector3 first = root.InverseTransformPoint(targetCorners[0]);
            float minX = first.x, maxX = first.x, minY = first.y, maxY = first.y;
            for (int i=1; i<4; i++)
            {
                Vector3 corner = root.InverseTransformPoint(targetCorners[i]);
                minX = Mathf.Min(minX,corner.x); maxX = Mathf.Max(maxX,corner.x);
                minY = Mathf.Min(minY,corner.y); maxY = Mathf.Max(maxY,corner.y);
            }
            control = Rect.MinMaxRect(minX,minY,maxX,maxY);
        }
        float above = Mathf.Max(control.yMax+controlGap,p.y+fingerGap);
        float below = Mathf.Min(control.yMin-controlGap,p.y-fingerGap);
        float left = Mathf.Min(control.xMin-controlGap,p.x-fingerGap);
        float right = Mathf.Max(control.xMax+controlGap,p.x+fingerGap);
        float centeredX = Mathf.Clamp(control.center.x-w*.5f,bounds.xMin,bounds.xMax-w);
        float centeredY = Mathf.Clamp(control.center.y+h*.5f,bounds.yMin+h,bounds.yMax);
        if (above+h <= bounds.yMax) return new Vector2(centeredX,above+h);
        if (left-w >= bounds.xMin && (left-bounds.xMin >= bounds.xMax-right || right+w > bounds.xMax))
            return new Vector2(left-w,centeredY);
        if (right+w <= bounds.xMax) return new Vector2(right,centeredY);
        if (below-h >= bounds.yMin) return new Vector2(centeredX,below);

        // On very small screens the full target may not fit beside the tooltip.
        // Try again relative to the finger alone before clamping to a safe edge.
        if (p.y+fingerGap+h <= bounds.yMax) return new Vector2(centeredX,p.y+fingerGap+h);
        if (p.x-fingerGap-w >= bounds.xMin) return new Vector2(p.x-fingerGap-w,centeredY);
        if (p.x+fingerGap+w <= bounds.xMax) return new Vector2(p.x+fingerGap,centeredY);
        if (p.y-fingerGap-h >= bounds.yMin) return new Vector2(centeredX,p.y-fingerGap);
        float topY = bounds.yMax, bottomY = bounds.yMin+h;
        float leftX = bounds.xMin, rightX = bounds.xMax-w;
        // Maximize separation between finger and tooltip center when overlap is unavoidable.
        float x = p.x < bounds.center.x ? rightX : leftX;
        float y = p.y < bounds.center.y ? topY : bottomY;
        return new Vector2(x,y);
    }

    private static void SetRect(RectTransform rect,float x,float y,float w,float h)
    {
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0,1);
        rect.anchoredPosition = new Vector2(x,-y);
        rect.sizeDelta = new Vector2(w,h);
    }
    private void HideOverlay() { visible = false; if (panel && panel.gameObject.activeSelf) panel.gameObject.SetActive(false); }
    private void Clear() { CancelTouch(); hovered = blocked = null; }
    private void OnApplicationFocus(bool focus) { if (!focus) Clear(); }
    private void OnDisable() { Clear(); HideLegacy(); }
    private void OnDestroy() { Clear(); if (panel) Destroy(panel.gameObject); if (Instance == this) Instance = null; }

    // Old immediate callbacks are superseded only in the new PixelGameUI scenes.
    public void ShowTooltip(string message)
    {
        if (!GameSettings.TooltipsEnabled || owner || !tooltipPanel) return;
        if (tooltipText) tooltipText.text = message;
        tooltipPanel.SetActive(true);
    }
    public void HideTooltip() { if (!owner) HideLegacy(); }
}
