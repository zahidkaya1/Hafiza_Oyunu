using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{

    [Header("Settings Buttons")]
    [SerializeField] private Button shapesThemeButton;
    [SerializeField] private Button animalsThemeButton;
    [SerializeField] private Button fruitsThemeButton;
    [SerializeField] private Button emojisThemeButton;
    [SerializeField] private Button lightThemeButton;
    [SerializeField] private Button darkThemeButton;
    [SerializeField] private Button turkishLanguageButton;
    [SerializeField] private Button englishLanguageButton;

    [Header("Panels")]
    [SerializeField] private GameObject mainButtonsPanel;
    [SerializeField] private GameObject difficultyPanel;
    [SerializeField] private GameObject scoresPanel;
    [SerializeField] private GameObject achievementsPanel;

    [Header("Scores UI")]
    [SerializeField] private TMP_Text scoresInfoTMPText;
    [SerializeField] private Text scoresInfoLegacyText;

    [Header("Achievements UI")]
    [SerializeField] private TMP_Text achievementsInfoTMPText;
    [SerializeField] private Text achievementsInfoLegacyText;

    [Header("Settings Popup")]
    [SerializeField] private GameObject settingsPopupPanel;
    [SerializeField] private GameObject settingsButtonTopRight;
    [SerializeField] private GameObject settingsButtonMenu;
    [SerializeField] private RectTransform settingsPopupRect;

    [Header("Main Menu Button Positions")]
    [SerializeField] private RectTransform exitButtonRect;
    [SerializeField] private Vector2 exitButtonNormalPosition;
    [SerializeField] private Vector2 exitButtonTopRightSettingsPosition;

    [Header("Settings Controls")]
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private Slider sfxVolumeSlider;
    [SerializeField] private TMP_Text musicVolumeValueText;
    [SerializeField] private TMP_Text sfxVolumeValueText;
    [SerializeField] private Toggle fullscreenToggle;
    [SerializeField] private Toggle showCardsAtStartToggle;
    [SerializeField] private Toggle settingsButtonPositionToggle;

    private TMP_Text scoresTitleText;
    private Text resetScoresButtonText;
    private TMP_Text scoresBackButtonText;

    private TMP_Text achievementsTitleText;
    private Text resetAchievementsButtonText;
    private TMP_Text achievementsBackButtonText;
    private bool staticPanelTextsCached = false;
    private bool restoreMainButtonsAfterSettings;

    private void Awake()
    {
        GameSettings.LoadSettings();
    }

    private void OnEnable()
    {
        if (fullscreenToggle != null)
        {
            fullscreenToggle.onValueChanged.RemoveListener(OnFullscreenChanged);
            fullscreenToggle.onValueChanged.AddListener(OnFullscreenChanged);
        }

        if (LanguageManager.Instance != null)
        {
            LanguageManager.Instance.OnLanguageChanged -= HandleLanguageChanged;
            LanguageManager.Instance.OnLanguageChanged += HandleLanguageChanged;
        }

        RefreshStaticPanelTexts();
    }

    private void OnDisable()
    {
        if (fullscreenToggle != null)
        {
            fullscreenToggle.onValueChanged.RemoveListener(OnFullscreenChanged);
        }

        if (LanguageManager.Instance != null)
        {
            LanguageManager.Instance.OnLanguageChanged -= HandleLanguageChanged;
        }
    }

    private void Start()
    {
        GameSettings.LoadSettings();

        if (mainButtonsPanel != null)
            mainButtonsPanel.SetActive(true);

        if (difficultyPanel != null)
            difficultyPanel.SetActive(false);

        if (scoresPanel != null)
            scoresPanel.SetActive(false);

        if (achievementsPanel != null)
            achievementsPanel.SetActive(false);

        if (settingsPopupPanel != null)
            settingsPopupPanel.SetActive(false);

        InitializeSettingsControls();

        if (LanguageManager.Instance != null)
        {
            LanguageManager.Instance.RefreshAllTexts();
        }

        RefreshStaticPanelTexts();
        UpdateSelectedSettingsUI();
        UpdateSettingsButtonVisibility();
        PixelGameUI.Install(true);
    }

    private void OnDestroy()
    {
        OnDisable();
    }

    public void HandleLanguageChanged()
    {
        UpdateSelectedSettingsUI();
        RefreshStaticPanelTexts();
        RefreshDynamicPanels();
    }

    private void CacheStaticPanelTextComponents()
    {
        if (staticPanelTextsCached) return;

        if (scoresPanel != null)
        {
            Transform t1 = scoresPanel.transform.Find("ScoresTitleText");
            if (t1 != null) scoresTitleText = t1.GetComponent<TMP_Text>();

            Transform t2 = scoresPanel.transform.Find("ResetScoresButton/Text (Legacy)");
            if (t2 != null) resetScoresButtonText = t2.GetComponent<Text>();

            Transform t3 = scoresPanel.transform.Find("ScoresBackButton/Text (TMP)");
            if (t3 != null) scoresBackButtonText = t3.GetComponent<TMP_Text>();
        }

        if (achievementsPanel != null)
        {
            Transform t4 = achievementsPanel.transform.Find("AchievementsTitleText");
            if (t4 != null) achievementsTitleText = t4.GetComponent<TMP_Text>();

            Transform t5 = achievementsPanel.transform.Find("ResetAchievementsButton/Text (Legacy)");
            if (t5 != null) resetAchievementsButtonText = t5.GetComponent<Text>();

            Transform t6 = achievementsPanel.transform.Find("AchievementsBackButton/AchievementsBackButtonText ");
            if (t6 != null) achievementsBackButtonText = t6.GetComponent<TMP_Text>();
        }

        staticPanelTextsCached = true;
    }

    public void RefreshStaticPanelTexts()
    {
        CacheStaticPanelTextComponents();

        if (LanguageManager.Instance == null) return;

        if (scoresTitleText != null)
            scoresTitleText.text = LanguageManager.Instance.GetText("scores.title");

        if (resetScoresButtonText != null)
            resetScoresButtonText.text = LanguageManager.Instance.GetText("scores.reset");

        if (scoresBackButtonText != null)
            scoresBackButtonText.text = LanguageManager.Instance.GetText("difficulty.back");

        if (achievementsTitleText != null)
            achievementsTitleText.text = LanguageManager.Instance.GetText("achievements.title");

        if (resetAchievementsButtonText != null)
            resetAchievementsButtonText.text = LanguageManager.Instance.GetText("achievements.reset");

        if (achievementsBackButtonText != null)
            achievementsBackButtonText.text = LanguageManager.Instance.GetText("difficulty.back");
    }

    public void OpenAchievementsPanel()
    {
        if (settingsPopupPanel != null)
            settingsPopupPanel.SetActive(false);

        if (difficultyPanel != null)
            difficultyPanel.SetActive(false);

        if (scoresPanel != null)
            scoresPanel.SetActive(false);

        if (mainButtonsPanel != null)
            mainButtonsPanel.SetActive(false);

        if (achievementsPanel != null)
            achievementsPanel.SetActive(true);

        UpdateAchievementsPanel();
        UpdateSettingsButtonVisibility();
    }

    public void CloseAchievementsPanel()
    {
        PixelGameUI.DismissAchievementReset();
        if (achievementsPanel != null)
            achievementsPanel.SetActive(false);

        if (scoresPanel != null)
            scoresPanel.SetActive(false);

        if (difficultyPanel != null)
            difficultyPanel.SetActive(false);

        if (mainButtonsPanel != null)
            mainButtonsPanel.SetActive(true);

        UpdateSettingsButtonVisibility();
    }

    private void UpdateAchievementsPanel()
    {
        if (PixelGameUI.RefreshAchievementsTable())
        {
            if (achievementsInfoTMPText != null) achievementsInfoTMPText.enabled = false;
            if (achievementsInfoLegacyText != null) achievementsInfoLegacyText.enabled = false;
            return;
        }
        string achievementsText = "";

        foreach (string achievementKey in AchievementManager.AllAchievements)
        {
            achievementsText += GetAchievementLine(achievementKey) + "\n\n";
        }

        if (achievementsInfoTMPText != null)
        {
            achievementsInfoTMPText.text = achievementsText;
        }

        if (achievementsInfoLegacyText != null)
        {
            achievementsInfoLegacyText.text = achievementsText;
        }
    }

    public void ResetScores()
    {
        // The existing Inspector callback now opens a confirmation dialog.
        // Never delete records when the confirmation UI is unavailable.
        if (!PixelGameUI.RequestScoreReset(ConfirmResetScores))
            Debug.LogWarning("Skor sıfırlama onay penceresi açılamadı. Kayıtlar korunuyor.");
    }

    private void ConfirmResetScores()
    {
        PlayerPrefs.DeleteKey("BestScore_Kolay - 3x4");
        PlayerPrefs.DeleteKey("BestScore_Orta - 4x4");
        PlayerPrefs.DeleteKey("BestScore_Zor - 4x6");
        PlayerPrefs.DeleteKey("BestScore_Çok Zor - 4x7");
        PlayerPrefs.DeleteKey("BestScore_Çok Zor - 7x4");

        PlayerPrefs.Save();

        UpdateScoresPanel();

        Debug.Log("Skorlar sıfırlandı.");
    }

    public void ResetAchievements()
    {
        if (!PixelGameUI.RequestAchievementReset(ConfirmResetAchievements))
            Debug.LogWarning("Başarım sıfırlama onay penceresi açılamadı. Kayıtlar korunuyor.");
    }

    private void ConfirmResetAchievements()
    {
        AchievementManager.ResetAllAchievements();

        UpdateAchievementsPanel();

        Debug.Log("Başarılar sıfırlandı.");
    }

    private string GetAchievementLine(string achievementKey)
    {
        bool unlocked = AchievementManager.HasAchievement(achievementKey);

        string statusText = unlocked
            ? T("common.opened")
            : T("common.locked");

        string nameKey = AchievementManager.GetAchievementNameKey(achievementKey);
        string descKey = AchievementManager.GetAchievementDescriptionKey(achievementKey);

        string achievementName = string.IsNullOrEmpty(nameKey)
            ? AchievementManager.GetAchievementName(achievementKey)
            : T(nameKey);

        string achievementDescription = string.IsNullOrEmpty(descKey)
            ? AchievementManager.GetAchievementDescription(achievementKey)
            : T(descKey);

        return "[" + statusText + "] " + achievementName + "\n" +
               achievementDescription;
    }

    public void OpenScoresPanel()
    {
        if (settingsPopupPanel != null)
            settingsPopupPanel.SetActive(false);

        if (difficultyPanel != null)
            difficultyPanel.SetActive(false);

        if (achievementsPanel != null)
            achievementsPanel.SetActive(false);

        if (mainButtonsPanel != null)
            mainButtonsPanel.SetActive(false);

        if (scoresPanel != null)
            scoresPanel.SetActive(true);

        UpdateScoresPanel();
        UpdateSettingsButtonVisibility();
    }

    public void CloseScoresPanel()
    {
        PixelGameUI.DismissScoreReset();
        if (scoresPanel != null)
            scoresPanel.SetActive(false);

        if (difficultyPanel != null)
            difficultyPanel.SetActive(false);

        if (mainButtonsPanel != null)
            mainButtonsPanel.SetActive(true);

        UpdateSettingsButtonVisibility();
    }

    private void UpdateMainMenuButtonPositions()
    {
        if (PixelGameUI.RefreshLayout()) return;
        if (exitButtonRect == null)
        {
            return;
        }

        if (GameSettings.UseTopRightSettingsButton)
        {
            exitButtonRect.anchoredPosition = exitButtonTopRightSettingsPosition;
        }
        else
        {
            exitButtonRect.anchoredPosition = exitButtonNormalPosition;
        }
    }
    private void UpdateScoresPanel()
    {
        int easyScore = PlayerPrefs.GetInt("BestScore_Kolay - 3x4", 0);
        int mediumScore = PlayerPrefs.GetInt("BestScore_Orta - 4x4", 0);
        int hardScore = PlayerPrefs.GetInt("BestScore_Zor - 4x6", 0);
        int veryHardScore = PlayerPrefs.GetInt("BestScore_Çok Zor - 4x7", PlayerPrefs.GetInt("BestScore_Çok Zor - 7x4", 0));

        bool customTable = PixelGameUI.RefreshScoreTable(easyScore, mediumScore, hardScore, veryHardScore);
        if (customTable)
        {
            if (scoresInfoTMPText != null) scoresInfoTMPText.enabled = false;
            if (scoresInfoLegacyText != null) scoresInfoLegacyText.enabled = false;
        }

        string scoreText =
            T("scores.easy") + ": " + easyScore + "\n\n" +
            T("scores.medium") + ": " + mediumScore + "\n\n" +
            T("scores.hard") + ": " + hardScore + "\n\n" +
            T("scores.very_hard") + ": " + veryHardScore;

        if (scoresInfoTMPText != null)
        {
            scoresInfoTMPText.text = scoreText;
        }

        if (scoresInfoLegacyText != null)
        {
            scoresInfoLegacyText.text = scoreText;
        }
    }

    private void UpdateSettingsPopupPosition()
    {
        if (PixelGameUI.RefreshLayout()) return;
        if (settingsPopupRect == null)
        {
            return;
        }

        if (GameSettings.UseTopRightSettingsButton)
        {
            // Sağ üst ayarlar butonu kullanılıyorsa popup sağ üstte açılır.
            settingsPopupRect.anchorMin = new Vector2(1f, 1f);
            settingsPopupRect.anchorMax = new Vector2(1f, 1f);
            settingsPopupRect.pivot = new Vector2(1f, 1f);
            settingsPopupRect.anchoredPosition = new Vector2(-10f, 0f);
        }
        else
        {
            // Ayarlar butonu ana menüdeyse popup ortada açılır.
            settingsPopupRect.anchorMin = new Vector2(0.5f, 0.5f);
            settingsPopupRect.anchorMax = new Vector2(0.5f, 0.5f);
            settingsPopupRect.pivot = new Vector2(0.5f, 0.5f);
            settingsPopupRect.anchoredPosition = Vector2.zero;
        }
    }

    private void InitializeSettingsControls()
    {
        if (musicVolumeSlider != null)
        {
            musicVolumeSlider.SetValueWithoutNotify(GameSettings.MusicVolume);
            UpdateMusicVolumeText(GameSettings.MusicVolume);
        }

        if (sfxVolumeSlider != null)
        {
            sfxVolumeSlider.SetValueWithoutNotify(GameSettings.SfxVolume);
            UpdateSfxVolumeText(GameSettings.SfxVolume);
        }

        if (fullscreenToggle != null)
        {
            fullscreenToggle.SetIsOnWithoutNotify(GameSettings.IsFullscreen);
        }

        if (showCardsAtStartToggle != null)
        {
            showCardsAtStartToggle.SetIsOnWithoutNotify(GameSettings.ShowCardsAtStart);
        }

        if (settingsButtonPositionToggle != null)
        {
            settingsButtonPositionToggle.SetIsOnWithoutNotify(GameSettings.UseTopRightSettingsButton);
        }
    }

    public void OnSettingsButtonPositionChanged(bool isOn)
    {
        GameSettings.SetUseTopRightSettingsButton(isOn);

        UpdateSettingsButtonVisibility();
        UpdateSettingsPopupPosition();
    }

    private void UpdateSettingsButtonVisibility()
    {
        bool shouldShowSettingsButton =
            mainButtonsPanel != null &&
            mainButtonsPanel.activeSelf;

        if (settingsButtonTopRight != null)
        {
            settingsButtonTopRight.SetActive(
                shouldShowSettingsButton && GameSettings.UseTopRightSettingsButton
            );
        }

        if (settingsButtonMenu != null)
        {
            settingsButtonMenu.SetActive(
                shouldShowSettingsButton && !GameSettings.UseTopRightSettingsButton
            );
        }

        UpdateMainMenuButtonPositions();
    }
    private void UpdateSelectedSettingsUI()
    {
        // 1. Language Active Selection
        Language currentLang = (LanguageManager.Instance != null)
            ? LanguageManager.Instance.GetCurrentLanguage()
            : GameSettings.SelectedLanguage;

        SetIndicatorState(turkishLanguageButton, currentLang == Language.Turkish);
        SetIndicatorState(englishLanguageButton, currentLang == Language.English);

        // 2. Appearance (Visual Theme) Active Selection
        SetIndicatorState(lightThemeButton, GameSettings.SelectedVisualTheme == VisualTheme.Light);
        SetIndicatorState(darkThemeButton, GameSettings.SelectedVisualTheme == VisualTheme.Dark);

        // 3. Card Theme Active Selection
        SetIndicatorState(shapesThemeButton, GameSettings.SelectedCardTheme == CardTheme.Shapes);
        SetIndicatorState(animalsThemeButton, GameSettings.SelectedCardTheme == CardTheme.Animals);
        SetIndicatorState(fruitsThemeButton, GameSettings.SelectedCardTheme == CardTheme.Fruits);
        SetIndicatorState(emojisThemeButton, GameSettings.SelectedCardTheme == CardTheme.Emojis);

        // 4. Fullscreen & Toggles Active State Sync
        if (fullscreenToggle != null)
        {
            fullscreenToggle.SetIsOnWithoutNotify(GameSettings.IsFullscreen);
        }

        if (showCardsAtStartToggle != null)
        {
            showCardsAtStartToggle.SetIsOnWithoutNotify(GameSettings.ShowCardsAtStart);
        }

        if (settingsButtonPositionToggle != null)
        {
            settingsButtonPositionToggle.SetIsOnWithoutNotify(GameSettings.UseTopRightSettingsButton);
        }

        // Keep button labels localized cleanly without prefix pollution
        RefreshSettingsButtonTexts();
        PixelGameUI.RefreshSkin();
    }

    private GameObject EnsureSelectionIndicator(Button button)
    {
        if (button == null) return null;

        Transform existing = button.transform.Find("SelectionIndicator");
        if (existing != null)
        {
            return existing.gameObject;
        }

        GameObject indicatorObj = new GameObject("SelectionIndicator");
        indicatorObj.transform.SetParent(button.transform, false);

        RectTransform rect = indicatorObj.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 0.5f);
        rect.anchorMax = new Vector2(0f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(12f, 0f);
        rect.sizeDelta = new Vector2(10f, 10f);

        Image img = indicatorObj.AddComponent<Image>();
        if (ColorUtility.TryParseHtmlString("#2EC047", out Color greenColor))
        {
            img.color = greenColor;
        }
        else
        {
            img.color = new Color(0.18f, 0.75f, 0.28f, 1f);
        }
        img.raycastTarget = false;

        return indicatorObj;
    }

    private void SetIndicatorState(Button button, bool isSelected)
    {
        if (button == null) return;

        Transform existing = button.transform.Find("SelectionIndicator");
        if (existing != null)
        {
            existing.gameObject.SetActive(false);
        }
    }

    private void RefreshSettingsButtonTexts()
    {
        SetButtonText(shapesThemeButton, T("settings.shapes"));
        SetButtonText(animalsThemeButton, T("settings.animals"));
        SetButtonText(fruitsThemeButton, T("settings.fruits"));
        SetButtonText(emojisThemeButton, T("settings.emojis"));

        SetButtonText(lightThemeButton, T("settings.light"));
        SetButtonText(darkThemeButton, T("settings.dark"));

        SetButtonText(turkishLanguageButton, T("settings.turkish"));
        SetButtonText(englishLanguageButton, T("settings.english"));
    }

    private void SetButtonText(Button button, string text)
    {
        if (button == null) return;

        Text legacyText = button.GetComponentInChildren<Text>();
        if (legacyText != null)
        {
            legacyText.text = text;
            return;
        }

        TMP_Text tmpText = button.GetComponentInChildren<TMP_Text>();
        if (tmpText != null)
        {
            tmpText.text = text;
        }
    }

    private string T(string key)
    {
        if (LanguageManager.Instance == null)
        {
            return key;
        }

        return LanguageManager.Instance.GetText(key);
    }

    public void OnMusicVolumeChanged(float value)
    {
        GameSettings.SetMusicVolume(value);

        MusicManager musicManager = MusicManager.Instance ?? FindFirstObjectByType<MusicManager>();
        if (musicManager != null)
        {
            musicManager.ApplyMusicSetting();
        }

        UpdateMusicVolumeText(value);
    }
    public void OnSfxVolumeChanged(float value)
    {
        GameSettings.SetSfxVolume(value);
        UpdateSfxVolumeText(value);
    }

    public void OnFullscreenChanged(bool isOn)
    {
        GameSettings.SetFullscreen(isOn);
    }

    public void OnShowCardsAtStartChanged(bool isOn)
    {
        GameSettings.SetShowCardsAtStart(isOn);
    }

    private void UpdateMusicVolumeText(float value)
    {
        if (musicVolumeValueText != null)
        {
            musicVolumeValueText.text = Mathf.RoundToInt(value * 100).ToString();
        }
    }

    private void UpdateSfxVolumeText(float value)
    {
        if (sfxVolumeValueText != null)
        {
            sfxVolumeValueText.text = Mathf.RoundToInt(value * 100).ToString();
        }
    }

    public void OpenSettings()
    {
        if (settingsPopupPanel == null || settingsPopupPanel.activeSelf)
            return;

        restoreMainButtonsAfterSettings = mainButtonsPanel != null && mainButtonsPanel.activeSelf;
        if (restoreMainButtonsAfterSettings)
            mainButtonsPanel.SetActive(false);

        settingsPopupPanel.SetActive(true);
        UpdateSettingsButtonVisibility();
        UpdateSettingsPopupPosition();
        UpdateSelectedSettingsUI();
        PixelGameUI.RefreshSettingsModal();
    }

    public void CloseSettings()
    {
        if (settingsPopupPanel == null || !settingsPopupPanel.activeSelf)
            return;

        settingsPopupPanel.SetActive(false);

        if (restoreMainButtonsAfterSettings && mainButtonsPanel != null)
            mainButtonsPanel.SetActive(true);

        restoreMainButtonsAfterSettings = false;
        UpdateSettingsButtonVisibility();
        PixelGameUI.RefreshSettingsModal();
    }

    public void ToggleSettings()
    {
        if (settingsPopupPanel == null)
            return;

        if (settingsPopupPanel.activeSelf)
            CloseSettings();
        else
            OpenSettings();
    }

    public void SelectShapesTheme()
    {
        GameSettings.SetCardTheme(CardTheme.Shapes);
        UpdateSelectedSettingsUI();
        Debug.Log("Kart teması seçildi: Şekiller");
    }

    public void SelectAnimalsTheme()
    {
        GameSettings.SetCardTheme(CardTheme.Animals);
        UpdateSelectedSettingsUI();
        Debug.Log("Kart teması seçildi: Hayvanlar");
    }

    public void SelectFruitsTheme()
    {
        GameSettings.SetCardTheme(CardTheme.Fruits);
        UpdateSelectedSettingsUI();
        Debug.Log("Kart teması seçildi: Meyveler");
    }

    public void SelectEmojisTheme()
    {
        GameSettings.SetCardTheme(CardTheme.Emojis);
        UpdateSelectedSettingsUI();
        Debug.Log("Kart teması seçildi: Emojiler");
    }

    public void SelectLightTheme()
    {
        GameSettings.SetVisualTheme(VisualTheme.Light);

        ThemeApplier themeApplier = FindFirstObjectByType<ThemeApplier>();
        if (themeApplier != null)
        {
            themeApplier.ApplyTheme();
        }

        UpdateSelectedSettingsUI();

        Debug.Log("Görünüm seçildi: Aydınlık");
    }

    public void SelectDarkTheme()
    {
        GameSettings.SetVisualTheme(VisualTheme.Dark);

        ThemeApplier themeApplier = FindFirstObjectByType<ThemeApplier>();
        if (themeApplier != null)
        {
            themeApplier.ApplyTheme();
        }

        UpdateSelectedSettingsUI();

        Debug.Log("Görünüm seçildi: Karanlık");
    }

    public void StartSinglePlayer()
    {
        GameSettings.SelectedGameMode = GameMode.SinglePlayer;

        if (settingsPopupPanel != null)
            settingsPopupPanel.SetActive(false);

        if (mainButtonsPanel != null)
            mainButtonsPanel.SetActive(false);

        if (difficultyPanel != null)
            difficultyPanel.SetActive(true);

        UpdateSettingsButtonVisibility();
    }

    public void StartTwoPlayer()
    {
        GameSettings.SelectedGameMode = GameMode.TwoPlayer;

        if (settingsPopupPanel != null)
            settingsPopupPanel.SetActive(false);

        if (mainButtonsPanel != null)
            mainButtonsPanel.SetActive(false);

        if (difficultyPanel != null)
            difficultyPanel.SetActive(true);

        UpdateSettingsButtonVisibility();
    }

    public void StartBotGame()
    {
        GameSettings.SelectedGameMode = GameMode.Bot;

        if (settingsPopupPanel != null)
            settingsPopupPanel.SetActive(false);

        if (mainButtonsPanel != null)
            mainButtonsPanel.SetActive(false);

        if (difficultyPanel != null)
            difficultyPanel.SetActive(true);

        UpdateSettingsButtonVisibility();
    }

    public void BackToMainButtons()
    {
        if (difficultyPanel != null)
            difficultyPanel.SetActive(false);

        if (mainButtonsPanel != null)
            mainButtonsPanel.SetActive(true);

        if (settingsPopupPanel != null)
            settingsPopupPanel.SetActive(false);

        UpdateSettingsButtonVisibility();
    }

    public void StartEasyGame()
    {
        GameSettings.Rows = 3;
        GameSettings.Columns = 4;
        GameSettings.DifficultyName = "Kolay - 3x4";
        GameSettings.TimeLimit = 45f;
        GameSettings.MoveLimit = 18;

        SceneManager.LoadScene("Main");
    }

    public void StartMediumGame()
    {
        GameSettings.Rows = 4;
        GameSettings.Columns = 4;
        GameSettings.DifficultyName = "Orta - 4x4";
        GameSettings.TimeLimit = 60f;
        GameSettings.MoveLimit = 24;

        SceneManager.LoadScene("Main");
    }

    public void StartHardGame()
    {
        GameSettings.Rows = 4;
        GameSettings.Columns = 6;
        GameSettings.DifficultyName = "Zor - 4x6";
        GameSettings.TimeLimit = 85f;
        GameSettings.MoveLimit = 36;

        SceneManager.LoadScene("Main");
    }

    public void StartVeryHardGame()
    {
        GameSettings.Rows = 4;
        GameSettings.Columns = 7;
        GameSettings.DifficultyName = "Çok Zor - 4x7";
        GameSettings.TimeLimit = 105f;
        GameSettings.MoveLimit = 44;

        SceneManager.LoadScene("Main");
    }
    public void ExitGame()
    {
        Application.Quit();
        Debug.Log("Oyundan çıkıldı.");
    }

    public void QuitGame()
    {
        ExitGame();
    }

    public void SelectTurkishLanguage()
    {
        if (LanguageManager.Instance != null)
        {
            LanguageManager.Instance.SetLanguage(Language.Turkish);
        }

        UpdateSelectedSettingsUI();
        RefreshDynamicPanels();

        Debug.Log("Dil seçildi: Türkçe");
    }

    public void SelectEnglishLanguage()
    {
        if (LanguageManager.Instance != null)
        {
            LanguageManager.Instance.SetLanguage(Language.English);
        }

        UpdateSelectedSettingsUI();
        RefreshDynamicPanels();

        Debug.Log("Language selected: English");
    }

    private void RefreshDynamicPanels()
    {
        if (scoresPanel != null && scoresPanel.activeSelf)
        {
            UpdateScoresPanel();
        }

        if (achievementsPanel != null && achievementsPanel.activeSelf)
        {
            UpdateAchievementsPanel();
        }
    }
}
