using UnityEngine;
using UnityEngine.EventSystems;

public class TooltipTrigger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Tooltip Text")]
    [SerializeField] private string message;
    [SerializeField] private string messageKey;

    public void OnPointerEnter(PointerEventData eventData)
    {
        string tooltipText = GetTooltipText();

        if (TooltipManager.Instance != null)
        {
            TooltipManager.Instance.ShowTooltip(tooltipText);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (TooltipManager.Instance != null)
        {
            TooltipManager.Instance.HideTooltip();
        }
    }

    private string GetTooltipText()
    {
        if (!string.IsNullOrEmpty(messageKey) && LanguageManager.Instance != null)
        {
            return LanguageManager.Instance.GetText(messageKey);
        }

        return message;
    }
}