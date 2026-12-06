using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Runtime relay, attached to the existing control without replacing its callbacks.
public sealed class PixelTooltipTarget : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    private TooltipManager manager;
    private Func<string> title, message;
    private Graphic raycastGraphic;
    public bool AllowTouch { get; private set; }
    internal string Title() => title?.Invoke();
    internal string Message() => message?.Invoke();
    internal void Configure(TooltipManager owner, Func<string> getTitle, Func<string> getMessage, bool allowTouch)
    { manager = owner; title = getTitle; message = getMessage; AllowTouch = allowTouch; }
    internal void EnsureRaycast()
    {
        if (!raycastGraphic) raycastGraphic = GetComponent<Graphic>();
        if (!raycastGraphic && transform is RectTransform)
        {
            var image = gameObject.AddComponent<Image>();
            image.color = Color.clear;
            raycastGraphic = image;
        }
        if (raycastGraphic) raycastGraphic.raycastTarget = true;
    }
    public void OnPointerDown(PointerEventData data) { if (manager) manager.BeginTouch(this,data); }
    public void OnPointerUp(PointerEventData data) { if (manager) manager.EndTouch(this,data); }
    public void OnPointerExit(PointerEventData data) { if (manager) manager.EndTouch(this,data); }
    private void OnDisable() { if (manager) manager.TargetDisabled(this); }
}
