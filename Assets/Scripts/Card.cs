using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class Card : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    public Image iconBack;
    public Image iconFront;

    public int id;
    public Sprite frontSprite;

    public bool IsFlipped { get; private set; }
    public bool IsMatched { get; private set; }

    [Header("Flip Animation")]
    [SerializeField] private float flipDuration = 0.12f;

    [Header("Match Animation")]
    [SerializeField] private float matchPopScale = 1.15f;
    [SerializeField] private float matchPopDuration = 0.12f;

    private Button btn;
    private GameManager gm;
    private Coroutine flipCoroutine, matchCoroutine;
    // One writer owns the card scale at a time: deal, flip, match, or interaction.
    private bool frontVisible, mouseOver, pointerPressed;
    private int pressedPointerId;
    private float interactionScale = 1f;
    private const float HoverScale = 1.035f;
    private const float PressScale = .96f;
    private const float InteractionSpeed = 1.5f;

    private bool CanInteractVisually => GameSettings.SpatialMotionEnabled && !startPreparing && !IsFlipped && !IsMatched &&
        flipCoroutine == null && matchCoroutine == null && btn && btn.IsInteractable() &&
        gm && gm.CanShowCardInteraction(this);

    private static bool IsMousePointer(PointerEventData eventData)
    {
        if (Application.isMobilePlatform) return false;
#if ENABLE_INPUT_SYSTEM
        if (eventData is UnityEngine.InputSystem.UI.ExtendedPointerEventData extended)
            return extended.device is UnityEngine.InputSystem.Mouse;
#endif
        return eventData.pointerId < 0;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (IsMousePointer(eventData)) mouseOver = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (IsMousePointer(eventData)) mouseOver = false;
        if (pointerPressed && eventData.pointerId == pressedPointerId) pointerPressed = false;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left || !CanInteractVisually) return;
        pointerPressed = true;
        pressedPointerId = eventData.pointerId;
        interactionScale = PressScale;
        transform.localScale = Vector3.one * interactionScale;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (pointerPressed && eventData.pointerId == pressedPointerId) pointerPressed = false;
    }

    private void LateUpdate()
    {
        TickFeedback();
        if (startPreparing || flipCoroutine != null || matchCoroutine != null) return;
        bool allowed = CanInteractVisually;
        if (!allowed) pointerPressed = false;
        float target = allowed ? (pointerPressed ? PressScale : mouseOver ? HoverScale : 1f) : 1f;
        if (interactionScale == target) return;
        interactionScale = allowed ? Mathf.MoveTowards(interactionScale, target, InteractionSpeed * Time.deltaTime) : 1f;
        transform.localScale = Vector3.one * interactionScale;
    }

    private void ResetInteraction()
    {
        pointerPressed = false;
        if (interactionScale != 1f) transform.localScale = Vector3.one;
        interactionScale = 1f;
    }

    private void StopMatchAnimation()
    {
        if (matchCoroutine != null) StopCoroutine(matchCoroutine);
        matchCoroutine = null;
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        ClearFeedback();
        flipCoroutine = matchCoroutine = null;
        mouseOver = pointerPressed = false;
        interactionScale = 1f;
        EndStartPreparation();
        SetFace(IsFlipped || IsMatched);
        transform.localScale = Vector3.one;
    }
    public bool IsFlipAnimating => flipCoroutine != null;

    // B1: fade and scale without changing the GridLayoutGroup's positions.
    private CanvasGroup startGroup;
    private bool startPreparing, startBlocksRaycasts;
    private float startAlpha;
    private Vector3 startScale;

    public void BeginStartPreparation()
    {
        if (startPreparing) return;
        ResetInteraction();
        startGroup = GetComponent<CanvasGroup>();
        if (!startGroup) startGroup = gameObject.AddComponent<CanvasGroup>();
        startAlpha = startGroup.alpha;
        startBlocksRaycasts = startGroup.blocksRaycasts;
        startScale = transform.localScale;
        startPreparing = true;
        startGroup.blocksRaycasts = false;
        SetDealProgress(0f);
    }

    public void SetDealProgress(float progress)
    {
        if (!startPreparing || !startGroup) return;
        float t = GameSettings.SpatialMotionEnabled ? Mathf.Clamp01(progress) : 1f;
        float eased = 1f - (1f - t) * (1f - t);
        startGroup.alpha = startAlpha * eased;
        transform.localScale = startScale * Mathf.Lerp(.86f, 1f, eased);
    }

    public void EndStartPreparation()
    {
        if (!startPreparing) return;
        startPreparing = false;
        if (startGroup)
        {
            startGroup.alpha = startAlpha;
            startGroup.blocksRaycasts = startBlocksRaycasts;
        }
        transform.localScale = startScale;
    }
    // B3: input-transparent, lazily allocated UGUI feedback. No gameplay RNG,
    // layout changes, new waits, or per-frame allocations.
    private enum Feedback { None, Match, Mismatch, Hint }
    private Feedback feedback;
    private RectTransform feedbackRoot;
    private Image[] feedbackEdges, feedbackPixels;
    private float feedbackElapsed;
    private const float MatchFeedbackDuration = .38f;
    private const int PixelCount = 6;

    private Image CreateFeedbackImage(string objectName)
    {
        var go = new GameObject(objectName, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(feedbackRoot, false);
        var image = go.GetComponent<Image>();
        image.raycastTarget = false;
        return image;
    }

    private void EnsureFeedbackRoot()
    {
        if (feedbackRoot) return;
        var go = new GameObject("B3CardFeedback", typeof(RectTransform));
        feedbackRoot = go.GetComponent<RectTransform>();
        feedbackRoot.SetParent(transform, false);
        feedbackRoot.anchorMin = Vector2.zero;
        feedbackRoot.anchorMax = Vector2.one;
        feedbackRoot.offsetMin = feedbackRoot.offsetMax = Vector2.zero;
        feedbackEdges = new Image[4];
        for (int i = 0; i < feedbackEdges.Length; i++)
        {
            var image = CreateFeedbackImage("Edge" + i);
            var r = image.rectTransform;
            if (i < 2)
            {
                float y = i == 0 ? 1f : 0f;
                r.anchorMin = new Vector2(.02f, y);
                r.anchorMax = new Vector2(.98f, y);
                r.offsetMin = new Vector2(0f, i == 0 ? -4f : 1f);
                r.offsetMax = new Vector2(0f, i == 0 ? -1f : 4f);
            }
            else
            {
                float x = i == 2 ? 0f : 1f;
                r.anchorMin = new Vector2(x, .02f);
                r.anchorMax = new Vector2(x, .98f);
                r.offsetMin = new Vector2(i == 2 ? 1f : -4f, 0f);
                r.offsetMax = new Vector2(i == 2 ? 4f : -1f, 0f);
            }
            feedbackEdges[i] = image;
        }
        feedbackRoot.gameObject.SetActive(false);
    }

    private void EnsureFeedbackPixels()
    {
        if (feedbackPixels != null) return;
        feedbackPixels = new Image[PixelCount];
        for (int i = 0; i < PixelCount; i++)
        {
            var image = CreateFeedbackImage("Pixel" + i);
            image.rectTransform.sizeDelta = Vector2.one * (i % 2 == 0 ? 5f : 4f);
            feedbackPixels[i] = image;
        }
    }

    private void BeginFeedback(Feedback kind)
    {
        if (!GameSettings.VisualEffectsEnabled || !isActiveAndEnabled || (gm && gm.HudGameEnded)) return;
        EnsureFeedbackRoot();
        if (kind == Feedback.Match && GameSettings.SpatialMotionEnabled) EnsureFeedbackPixels();
        feedback = kind;
        feedbackElapsed = 0f;
        if (feedbackPixels != null)
            foreach (var pixel in feedbackPixels) pixel.enabled = kind == Feedback.Match && GameSettings.SpatialMotionEnabled;
        feedbackRoot.SetAsLastSibling();
        if (stateBadge) stateBadge.SetAsLastSibling();
        feedbackRoot.gameObject.SetActive(true);
        RenderFeedback();
    }

    public void ShowHintFeedback()
    {
        if (!IsMatched) BeginFeedback(Feedback.Hint);
    }

    private void ClearFeedback()
    {
        feedback = Feedback.None;
        if (feedbackRoot) feedbackRoot.gameObject.SetActive(false);
    }

    private void TickFeedback()
    {
        if (feedback == Feedback.None) return;
        if (!GameSettings.VisualEffectsEnabled || !gm || gm.HudGameEnded) { ClearFeedback(); return; }
        if (gm.HudIsPaused || Time.deltaTime <= 0f) return;
        feedbackElapsed += Time.deltaTime;
        if (feedback == Feedback.Match && feedbackElapsed >= MatchFeedbackDuration)
        {
            ClearFeedback();
            return;
        }
        RenderFeedback();
    }

    private void RenderFeedback()
    {
        float t = Mathf.Clamp01(feedbackElapsed / MatchFeedbackDuration);
        Color color;
        if (feedback == Feedback.Match)
            color = new Color(1f, .83f, .27f, .95f * (GameSettings.SpatialMotionEnabled ? 1f - t : 1f));
        else if (feedback == Feedback.Mismatch)
            color = new Color(1f, .24f, .32f, .85f);
        else
            color = new Color(1f, .83f, .27f, .95f);
        foreach (var edge in feedbackEdges) edge.color = color;
        if (feedback != Feedback.Match || feedbackPixels == null) return;
        if (!GameSettings.SpatialMotionEnabled)
        {
            foreach (var pixel in feedbackPixels) pixel.enabled = false;
            return;
        }
        for (int i = 0; i < PixelCount; i++)
        {
            // Six deterministic rays confined to the card, not the neighbouring grid slot.
            float angle = (i + .5f) * Mathf.PI * 2f / PixelCount;
            float radius = Mathf.Lerp(.29f, .44f, t);
            Vector2 pos = new Vector2(.5f + Mathf.Cos(angle) * radius,
                                      .5f + Mathf.Sin(angle) * radius);
            var pixel = feedbackPixels[i];
            pixel.rectTransform.anchorMin = pixel.rectTransform.anchorMax = pos;
            pixel.rectTransform.anchoredPosition = Vector2.zero;
            Color tint = i % 2 == 0 ? new Color(1f, .87f, .39f) : new Color(.50f, 1f, .65f);
            tint.a = 1f - t;
            pixel.color = tint;
        }
    }

    private RectTransform stateBadge;
    private Image stateBadgeBackground;
    private RectTransform stateStrokeA, stateStrokeB;

    // Geometric marks do not depend on font glyphs or the card theme.
    private static RectTransform CreateStateGraphic(Transform parent, string name, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var image = go.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return image.rectTransform;
    }

    private static void SetStroke(RectTransform r, float x, float y, float width, float angle)
    {
        r.anchorMin = new Vector2(x - width * .5f, y - .065f);
        r.anchorMax = new Vector2(x + width * .5f, y + .065f);
        r.offsetMin = r.offsetMax = Vector2.zero;
        r.localRotation = Quaternion.Euler(0f, 0f, angle);
    }

    private void ShowStateIndicator(bool matched)
    {
        if (!stateBadge)
        {
            stateBadge = CreateStateGraphic(transform, "A4CardState", Color.white);
            stateBadge.anchorMin = new Vector2(.69f, .69f);
            stateBadge.anchorMax = new Vector2(.97f, .97f);
            stateBadge.offsetMin = stateBadge.offsetMax = Vector2.zero;
            stateBadgeBackground = stateBadge.GetComponent<Image>();
            stateStrokeA = CreateStateGraphic(stateBadge, "StrokeA", Color.white);
            stateStrokeB = CreateStateGraphic(stateBadge, "StrokeB", Color.white);
        }
        stateBadgeBackground.color = matched ? new Color32(24, 94, 58, 255) : new Color32(133, 31, 57, 255);
        if (matched)
        {
            SetStroke(stateStrokeA, .31f, .42f, .36f, -45f);
            SetStroke(stateStrokeB, .59f, .53f, .63f, 48f);
        }
        else
        {
            SetStroke(stateStrokeA, .5f, .5f, .72f, 45f);
            SetStroke(stateStrokeB, .5f, .5f, .72f, -45f);
        }
        stateBadge.SetAsLastSibling();
        stateBadge.gameObject.SetActive(true);
    }

    private void ClearStateIndicator()
    {
        if (stateBadge) stateBadge.gameObject.SetActive(false);
    }

    public void SetMismatchIndicator()
    {
        if (IsMatched) return;
        ShowStateIndicator(false);
        BeginFeedback(Feedback.Mismatch);
    }

    private void Awake()
    {
        btn = GetComponent<Button>();
        gm = FindFirstObjectByType<GameManager>();

        if (btn != null)
            btn.onClick.AddListener(HandleClick);

        ShowBackInstant();
    }

    private void HandleClick()
    {
        // Keyboard Submit can still target a selected button during the deal.
        if (startPreparing) return;
        Debug.Log($"Card clicked: {name}");

        if (gm == null)
        {
            Debug.LogError("GameManager bulunamadı! Sahneye GameManager objesi ve GameManager scripti ekli mi?");
            return;
        }

        gm.OnCardClicked(this);
    }

    public void Setup(int newId, Sprite sprite)
    {
        id = newId;
        frontSprite = sprite;

        if (iconFront != null)
            iconFront.sprite = frontSprite;

        IsMatched = false;
        ShowBackInstant();
    }

    public void ShowFront()
    {
        if (IsMatched) return;
        IsFlipped = true;
        BeginFlip(true);
    }

    public void ShowBack()
    {
        if (IsMatched) return;
        ClearFeedback();
        ClearStateIndicator();
        IsFlipped = false;
        BeginFlip(false);
    }

    private void BeginFlip(bool front)
    {
        ResetInteraction();
        if (flipCoroutine != null) StopCoroutine(flipCoroutine);
        flipCoroutine = null;
        StopMatchAnimation();
        float half = Mathf.Max(0f, flipDuration);
        if (!GameSettings.SpatialMotionEnabled || half <= 0f || !isActiveAndEnabled)
        {
            SetFace(front);
            transform.localScale = Vector3.one;
            return;
        }
        // A rapid reversal uses the current width and visible face, not a forced reset.
        float width = Mathf.Clamp(transform.localScale.x, .02f, 1f);
        bool switchFace = frontVisible != front;
        float shrink = switchFace ? half * (width - .02f) / .98f : 0f;
        float expand = half * (1f - (switchFace ? .02f : width)) / .98f;
        if (shrink + expand <= .0001f)
        {
            SetFace(front);
            transform.localScale = Vector3.one;
            return;
        }
        flipCoroutine = StartCoroutine(AnimateFlip(front, width, shrink, expand));
    }

    private IEnumerator AnimateFlip(bool front, float width, float shrink, float expand)
    {
        float duration = shrink + expand;
        float elapsed = 0f;
        while (elapsed < duration && GameSettings.SpatialMotionEnabled)
        {
            if (elapsed < shrink)
            {
                float t = Mathf.Clamp01(elapsed / shrink);
                transform.localScale = new Vector3(Mathf.Lerp(width, .02f, t * t), 1f, 1f);
            }
            else
            {
                if (frontVisible != front) SetFace(front);
                float t = expand > 0f ? Mathf.Clamp01((elapsed - shrink) / expand) : 1f;
                float eased = 1f - (1f - t) * (1f - t);
                float from = shrink > 0f ? .02f : width;
                // If the old face was exactly edge-on, width is already .02.
                transform.localScale = new Vector3(Mathf.Lerp(from, 1f, eased), 1f, 1f);
            }
            yield return null;
            elapsed += Time.deltaTime;
        }
        SetFace(front);
        transform.localScale = Vector3.one;
        flipCoroutine = null;
    }

    private IEnumerator MatchPopEffect()
    {
        float half = Mathf.Max(0f, matchPopDuration);
        float peak = Mathf.Clamp(matchPopScale, 1f, 1.10f);
        float elapsed = 0f;
        while (elapsed < half * 2f && GameSettings.SpatialMotionEnabled)
        {
            float t = Mathf.Clamp01(elapsed / (half * 2f));
            float pulse = Mathf.Sin(t * Mathf.PI);
            transform.localScale = Vector3.one * Mathf.Lerp(1f, peak, pulse);
            yield return null;
            elapsed += Time.deltaTime;
        }
        transform.localScale = Vector3.one;
        matchCoroutine = null;
    }

    private void SetFace(bool front)
    {
        frontVisible = front;
        if (iconBack != null) iconBack.gameObject.SetActive(!front);
        if (iconFront != null) iconFront.gameObject.SetActive(front);
    }

    private void StopVisualMotion()
    {
        ResetInteraction();
        if (flipCoroutine != null) StopCoroutine(flipCoroutine);
        flipCoroutine = null;
        StopMatchAnimation();
        transform.localScale = Vector3.one;
    }

    private void ShowBackInstant()
    {
        ClearFeedback();
        ClearStateIndicator();
        IsFlipped = false;
        StopVisualMotion();
        SetFace(false);
    }

    private void ShowFrontInstant()
    {
        IsFlipped = true;
        StopVisualMotion();
        SetFace(true);
    }

    public void SetMatched()
    {
        IsMatched = true;
        ShowFrontInstant();
        ShowStateIndicator(true);
        BeginFeedback(Feedback.Match);

        if (btn != null)
            btn.interactable = false;

        if (GameSettings.SpatialMotionEnabled && matchPopDuration > 0f && matchPopScale > 1f && isActiveAndEnabled)
            matchCoroutine = StartCoroutine(MatchPopEffect());
    }
}
