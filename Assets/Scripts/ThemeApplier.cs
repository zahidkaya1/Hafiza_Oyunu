using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Apply the serialized fallback colors before the default-order runtime UI is installed.
[DefaultExecutionOrder(-100)]
public class ThemeApplier : MonoBehaviour
{
    [Header("Backgrounds / Panels")]
    [SerializeField] private Image mainBackground;
    [SerializeField] private Image boardBackground;
    [SerializeField] private Image[] panelBackgrounds;

    [Header("Card Colors")]
    [SerializeField] private Color lightCardColor = new Color(0.96f, 0.96f, 0.92f);
    [SerializeField] private Color darkCardColor = new Color(0.32f, 0.36f, 0.46f);

    [SerializeField] private Color lightCardBackColor = new Color(0.82f, 0.88f, 0.96f);
    [SerializeField] private Color darkCardBackColor = new Color(0.42f, 0.48f, 0.62f);

    [Header("Texts")]
    [SerializeField] private TMP_Text[] tmpTexts;
    [SerializeField] private Text[] legacyTexts;

    [Header("Buttons")]
    [SerializeField] private Button[] buttons;

    [Header("Light Theme Colors")]
    [SerializeField] private Color lightMainBackground = new Color(0.70f, 0.74f, 0.80f, 1f);
    [SerializeField] private Color lightBoardBackground = new Color(0.70f, 0.74f, 0.80f, 1f);
    [SerializeField] private Color lightPanelBackground = new Color(0.85f, 0.87f, 0.90f, 1f);
    [SerializeField] private Color lightTextColor = new Color(0.12f, 0.12f, 0.12f, 1f);
    [SerializeField] private Color lightButtonColor = new Color(0.92f, 0.92f, 0.92f, 1f);
    [SerializeField] private Color lightButtonTextColor = new Color(0.15f, 0.15f, 0.15f, 1f);

    [Header("Dark Theme Colors")]
    [SerializeField] private Color darkMainBackground = new Color(0.10f, 0.12f, 0.16f, 1f);
    [SerializeField] private Color darkBoardBackground = new Color(0.10f, 0.12f, 0.16f, 1f);
    [SerializeField] private Color darkPanelBackground = new Color(0.18f, 0.20f, 0.26f, 1f);
    [SerializeField] private Color darkTextColor = new Color(0.92f, 0.92f, 0.92f, 1f);
    [SerializeField] private Color darkButtonColor = new Color(0.28f, 0.31f, 0.38f, 1f);
    [SerializeField] private Color darkButtonTextColor = new Color(1f, 1f, 1f, 1f);

    private void Start()
    {
        ApplyTheme();
    }

    public void ApplyTheme()
    {
        ApplyCardTheme();

        if (GameSettings.SelectedVisualTheme == VisualTheme.Dark)
        {
            ApplyColors(
                darkMainBackground,
                darkBoardBackground,
                darkPanelBackground,
                darkTextColor,
                darkButtonColor,
                darkButtonTextColor
            );
        }
        else
        {
            ApplyColors(
                lightMainBackground,
                lightBoardBackground,
                lightPanelBackground,
                lightTextColor,
                lightButtonColor,
                lightButtonTextColor
            );
        }
        PixelGameUI.RefreshSkin();
    }

    private void ApplyCardTheme()
    {
        Card[] cards = FindObjectsByType<Card>(FindObjectsSortMode.None);
        ApplyBoardCards(cards, false);
    }

    // New cards need only their own styling, not a full scene skin refresh.
    public void ApplyBoardCards(IReadOnlyList<Card> cards, bool pixelStyle)
    {
        if (cards == null) return;
        Color cardColor = GameSettings.SelectedVisualTheme == VisualTheme.Dark
            ? darkCardColor
            : lightCardColor;

        Color backColor = GameSettings.SelectedVisualTheme == VisualTheme.Dark
            ? darkCardBackColor
            : lightCardBackColor;

        foreach (Card card in cards)
        {
            if (card == null) continue;
            Image cardImage = card.GetComponent<Image>();

            if (cardImage != null)
            {
                cardImage.color = cardColor;
            }

            Image[] childImages = card.GetComponentsInChildren<Image>(true);

            foreach (Image image in childImages)
            {
                if (image.gameObject.name.IndexOf("back", System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    image.color = backColor;
                }
            }
            if (pixelStyle) PixelUiSkin.Card(card);
        }
    }

    private void ApplyColors(
        Color mainBg,
        Color boardBg,
        Color panelBg,
        Color textColor,
        Color buttonColor,
        Color buttonTextColor)
    {
        if (mainBackground != null)
            mainBackground.color = mainBg;

        if (boardBackground != null)
            boardBackground.color = boardBg;

        foreach (Image panel in panelBackgrounds)
        {
            if (panel != null)
                panel.color = panelBg;
        }

        foreach (TMP_Text text in tmpTexts)
        {
            if (text != null)
                text.color = textColor;
        }

        foreach (Text text in legacyTexts)
        {
            if (text != null)
                text.color = textColor;
        }

        foreach (Button button in buttons)
        {
            if (button == null) continue;

            Image buttonImage = button.GetComponent<Image>();
            if (buttonImage != null)
                buttonImage.color = buttonColor;

            TMP_Text tmpButtonText = button.GetComponentInChildren<TMP_Text>();
            if (tmpButtonText != null)
                tmpButtonText.color = buttonTextColor;

            Text legacyButtonText = button.GetComponentInChildren<Text>();
            if (legacyButtonText != null)
                legacyButtonText.color = buttonTextColor;
        }
    }
}
