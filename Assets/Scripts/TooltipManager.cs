using TMPro;
using UnityEngine;

public class TooltipManager : MonoBehaviour
{
    public static TooltipManager Instance;

    [Header("Tooltip UI")]
    [SerializeField] private GameObject tooltipPanel;
    [SerializeField] private TMP_Text tooltipText;
    [SerializeField] private RectTransform tooltipRect;

    [Header("Position")]
    [SerializeField] private Vector2 offset = new Vector2(0f, -60f);

    private void Awake()
    {
        Instance = this;

        if (tooltipPanel != null)
        {
            tooltipPanel.SetActive(false);
        }

        if (tooltipRect == null && tooltipPanel != null)
        {
            tooltipRect = tooltipPanel.GetComponent<RectTransform>();
        }
    }

    private void Update()
    {
        if (tooltipPanel == null || !tooltipPanel.activeSelf)
        {
            return;
        }

        if (tooltipRect != null)
        {
            tooltipRect.position = Input.mousePosition + (Vector3)offset;
        }
    }

    public void ShowTooltip(string message)
    {
        if (tooltipPanel == null)
        {
            return;
        }

        if (tooltipText != null)
        {
            tooltipText.text = message;
        }

        tooltipPanel.SetActive(true);
    }

    public void HideTooltip()
    {
        if (tooltipPanel != null)
        {
            tooltipPanel.SetActive(false);
        }
    }
}