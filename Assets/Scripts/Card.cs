using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Card : MonoBehaviour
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
    private Coroutine flipCoroutine;
    public bool IsFlipAnimating => flipCoroutine != null;

    // B1: fade and scale without changing the GridLayoutGroup's positions.
    private CanvasGroup startGroup;
    private bool startPreparing, startBlocksRaycasts;
    private float startAlpha;
    private Vector3 startScale;

    public void BeginStartPreparation()
    {
        if (startPreparing) return;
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
        float t = Mathf.Clamp01(progress);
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
        if (!IsMatched) ShowStateIndicator(false);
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

        if (flipCoroutine != null)
            StopCoroutine(flipCoroutine);

        flipCoroutine = StartCoroutine(FlipToFront());
    }

    public void ShowBack()
    {
        if (IsMatched) return;
        ClearStateIndicator();

        IsFlipped = false;

        if (flipCoroutine != null)
            StopCoroutine(flipCoroutine);

        flipCoroutine = StartCoroutine(FlipToBack());
    }

    private IEnumerator FlipToFront()
    {
        yield return ScaleX(1f, 0f, flipDuration);

        if (iconBack != null)
            iconBack.gameObject.SetActive(false);

        if (iconFront != null)
            iconFront.gameObject.SetActive(true);

        yield return ScaleX(0f, 1f, flipDuration);

        flipCoroutine = null;
    }

    private IEnumerator FlipToBack()
    {
        yield return ScaleX(1f, 0f, flipDuration);

        if (iconFront != null)
            iconFront.gameObject.SetActive(false);

        if (iconBack != null)
            iconBack.gameObject.SetActive(true);

        yield return ScaleX(0f, 1f, flipDuration);

        flipCoroutine = null;
    }

    private IEnumerator ScaleX(float startValue, float endValue, float duration)
    {
        float timer = 0f;

        Vector3 originalScale = transform.localScale;
        transform.localScale = new Vector3(startValue, originalScale.y, originalScale.z);

        while (timer < duration)
        {
            timer += Time.deltaTime;

            float t = timer / duration;
            float newX = Mathf.Lerp(startValue, endValue, t);

            transform.localScale = new Vector3(newX, originalScale.y, originalScale.z);

            yield return null;
        }

        transform.localScale = new Vector3(endValue, originalScale.y, originalScale.z);
    }

    private IEnumerator MatchPopEffect()
    {
        Vector3 normalScale = Vector3.one;
        Vector3 targetScale = Vector3.one * matchPopScale;

        float timer = 0f;

        while (timer < matchPopDuration)
        {
            timer += Time.deltaTime;
            float t = timer / matchPopDuration;

            transform.localScale = Vector3.Lerp(normalScale, targetScale, t);

            yield return null;
        }

        timer = 0f;

        while (timer < matchPopDuration)
        {
            timer += Time.deltaTime;
            float t = timer / matchPopDuration;

            transform.localScale = Vector3.Lerp(targetScale, normalScale, t);

            yield return null;
        }

        transform.localScale = normalScale;
    }


    private void ShowBackInstant()
    {
        ClearStateIndicator();
        IsFlipped = false;

        if (flipCoroutine != null)
        {
            StopCoroutine(flipCoroutine);
            flipCoroutine = null;
        }

        transform.localScale = Vector3.one;

        if (iconBack != null)
            iconBack.gameObject.SetActive(true);

        if (iconFront != null)
            iconFront.gameObject.SetActive(false);
    }

    private void ShowFrontInstant()
    {
        IsFlipped = true;

        if (flipCoroutine != null)
        {
            StopCoroutine(flipCoroutine);
            flipCoroutine = null;
        }

        transform.localScale = Vector3.one;

        if (iconBack != null)
            iconBack.gameObject.SetActive(false);

        if (iconFront != null)
            iconFront.gameObject.SetActive(true);
    }

    public void SetMatched()
    {
        IsMatched = true;
        ShowFrontInstant();
        ShowStateIndicator(true);

        if (btn != null)
            btn.interactable = false;

        StartCoroutine(MatchPopEffect());
    }
}
