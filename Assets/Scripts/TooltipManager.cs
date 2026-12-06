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
        root = canvas.transform as RectTransform;
        var go = new GameObject("PixelTooltipOverlay", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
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
        var label = new GameObject(labelName, typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        label.transform.SetParent(panel,false);
        label.raycastTarget = false;
        label.richText = false;
        label.fontSize = size;
        label.alignment = TextAlignmentOptions.TopLeft;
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
        if (!owner || !target.AllowTouch || data.button != PointerEventData.InputButton.Left ||
            (!Application.isMobilePlatform && !IsTouchPointer(data)) || pressed) return;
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

    private void LateUpdate()
    {
        if (!owner || !panel)
        {
            var legacyMouse = Mouse.current;
            if (tooltipPanel && tooltipPanel.activeSelf && tooltipRect && legacyMouse != null)
                tooltipRect.position = (Vector3)legacyMouse.position.ReadValue() + (Vector3)offset;
            return;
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
        if (Application.isMobilePlatform || HasActiveTouch() || mouse == null)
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
        string title = target.Title() ?? "", message = target.Message() ?? "";
        Rect bounds = Bounds();
        if (string.IsNullOrWhiteSpace(message) || bounds.width < 60 || bounds.height < 60)
        { HideOverlay(); return; }
        bool dark = GameSettings.SelectedVisualTheme == VisualTheme.Dark;
        if (!visible || lastTitle != title || lastBody != message || lastTheme != GameSettings.SelectedVisualTheme || lastBounds != bounds)
        {
            lastTitle = title; lastBody = message; lastTheme = GameSettings.SelectedVisualTheme; lastBounds = bounds;
            PixelUiSkin.Panel(background,dark ? new Color32(51,37,87,255) : new Color32(245,235,255,255));
            heading.color = dark ? PixelUiSkin.Gold : new Color32(128,84,10,255);
            body.color = dark ? new Color32(249,243,255,255) : PixelUiSkin.Ink;
            divider.color = dark ? new Color32(143,122,191,160) : new Color32(111,86,163,135);
            PixelUiSkin.SetFont(heading,PixelUiSkin.TextWeight.Bold);
            PixelUiSkin.SetFont(body,PixelUiSkin.TextWeight.Regular);
            heading.text = title; body.text = message;
            heading.enableAutoSizing = body.enableAutoSizing = false;
            heading.fontSize = 23; body.fontSize = 20;
            float width = Mathf.Min(390,bounds.width), inner = Mathf.Max(1,width-32);
            float th = string.IsNullOrEmpty(title) ? 0 : Mathf.Ceil(heading.GetPreferredValues(title,inner,0).y)+4;
            float bh = Mathf.Ceil(body.GetPreferredValues(message,inner,0).y)+4;
            float gap = th > 0 ? 12 : 0;
            float height = Mathf.Min(bounds.height,28+th+gap+bh);
            th = Mathf.Min(th,Mathf.Max(1,height*.42f));
            panel.sizeDelta = new Vector2(width,height);
            heading.gameObject.SetActive(th>0); divider.gameObject.SetActive(th>0);
            SetRect(heading.rectTransform,16,12,inner,th);
            SetRect(divider.rectTransform,16,12+th+4,inner,2);
            SetRect(body.rectTransform,16,12+th+gap,inner,Mathf.Max(1,height-24-th-gap));
            heading.fontSizeMin = 13; heading.fontSizeMax = 23; heading.enableAutoSizing = true;
            body.fontSizeMin = 13; body.fontSizeMax = 20; body.enableAutoSizing = true;
            panel.gameObject.SetActive(true); visible = true;
        }
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(root,pointer,CanvasCamera,out var p))
        { HideOverlay(); return; }
        float w = panel.rect.width, h = panel.rect.height;
        float x = p.x+18, y = p.y-18;
        if (x+w > bounds.xMax) x = p.x-w-18;
        if (y-h < bounds.yMin) y = p.y+h+18;
        panel.localPosition = new Vector3(Mathf.Clamp(x,bounds.xMin,bounds.xMax-w),Mathf.Clamp(y,bounds.yMin+h,bounds.yMax),0);
        if (panel.GetSiblingIndex() != root.childCount-1) panel.SetAsLastSibling();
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
        if (owner || !tooltipPanel) return;
        if (tooltipText) tooltipText.text = message;
        tooltipPanel.SetActive(true);
    }
    public void HideTooltip() { if (!owner) HideLegacy(); }
}
