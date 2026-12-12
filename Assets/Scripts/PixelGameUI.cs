using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Runtime presentation for the existing scene UI. Serialized callbacks remain intact.</summary>
public class PixelGameUI : MonoBehaviour
{
    public enum LayoutProfile { Automatic, Desktop, Phone }
    [Tooltip("Automatic uses the device platform. In Editor Play Mode, the selected profile is shared across scenes.")]
    [SerializeField] private LayoutProfile layoutProfile = LayoutProfile.Automatic;
#if UNITY_EDITOR
    // The Canvas is scene-local; only the preview preference survives scene loads.
    private static LayoutProfile editorSessionProfile = LayoutProfile.Automatic;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetEditorSessionProfile()
    {
        // Also reset when Enter Play Mode has domain reload disabled.
        editorSessionProfile = LayoutProfile.Automatic;
    }
#endif
    private LayoutProfile lastProfile;
    private bool PhoneLayout => layoutProfile == LayoutProfile.Phone ||
        (layoutProfile == LayoutProfile.Automatic && Application.isMobilePlatform);
    public bool UsesPhoneLayout => PhoneLayout;
    private RectTransform safeRoot;
    private Image mobileControlPanel;
    private Image startCountdownPanel;
    private TMP_Text startCountdownText;
    private int startCountdownStep = -1;
    private Language startCountdownLanguage;
    private float b1TurnHighlightUntil;
    private bool lastB1TurnHighlight;

    public void ShowStartTurnHighlight()
    {
        b1TurnHighlightUntil = GameSettings.VisualEffectsEnabled && GameSettings.SpatialMotionEnabled ? Time.time + .7f : 0f;
    }

    public void ClearStartTurnHighlight()
    {
        b1TurnHighlightUntil = 0f;
    }
    private readonly Dictionary<string,RectTransform> elements = new Dictionary<string,RectTransform>();
    private bool menu;
    private Vector2 lastSize;
    private Rect lastSafe;
    private VisualTheme lastTheme;
    private TooltipManager pixelTooltips;
    private Button quickPlayButton, howToPlayButton, helpBackButton;
    private TMP_Text quickPlayTitle, quickPlaySummary, howToPlayLabel, helpTitle, helpFooter, helpBackLabel;
    private Image helpPanel;
    private TMP_Text a4HelpShortcuts;
    private Image tutorialBackdrop, tutorialBox;
    private TMP_Text tutorialTitle, tutorialHeading, tutorialBody, tutorialProgress, tutorialNextLabel, tutorialSkipLabel;
    private Button tutorialNext, tutorialSkip;
    private readonly Button[] tutorialCards = new Button[2];
    private readonly Image[] tutorialCardFaces = new Image[2];
    private readonly TMP_Text[] tutorialCardLabels = new TMP_Text[2];
    private readonly bool[] tutorialRevealed = new bool[2];
    private CanvasGroup tutorialUnderlying;
    private bool tutorialUnderlyingInteractable, tutorialUnderlyingRaycasts;
    private int tutorialStep;
    public bool FirstGameTutorialOpen => tutorialBackdrop && tutorialBackdrop.gameObject.activeSelf;
    private readonly Image[] helpSections = new Image[4];
    private readonly TMP_Text[] helpHeadings = new TMP_Text[4];
    private readonly TMP_Text[] helpBodies = new TMP_Text[4];
    private readonly Button[] a2ModeButtons = new Button[3];
    private readonly TMP_Text[] a2ModeTitles = new TMP_Text[3];
    private readonly TMP_Text[] a2ModeDescriptions = new TMP_Text[3];
    private TMP_Text difficultyModeLabel;
    private static readonly string[] A2ModeNames = { "SinglePlayerButton", "TwoPlayerButton", "BotButton" };
    private static readonly string[] A2ModeKeys = { "main.single_player", "main.two_player", "main.bot" };
    private static readonly string[] A2ModeDescKeys = { "main.mode_solo_desc", "main.mode_two_desc", "main.mode_bot_desc" };
    private static readonly string[] A2DifficultyKeys = { "difficulty.easy", "difficulty.medium", "difficulty.hard", "difficulty.very_hard" };
    private static readonly int[] A2HintCounts = { 3, 2, 1, 1 };
    private Slider masterSlider;
    private Toggle muteToggle, tooltipsToggle;
    private TMP_Text masterLabel, masterValue, muteLabel, tooltipsLabel, settingsVersion, settingsResetNote;
    private readonly TMP_Text[] settingsHeadings = new TMP_Text[5];
    private readonly Image[] settingsGroups = new Image[5];
    private readonly Toggle[] b7Toggles = new Toggle[5];
    private readonly TMP_Text[] b7Labels = new TMP_Text[5];
    private static readonly string[] B7Keys = { "animations", "visual_effects", "vibration", "reduced_motion", "start_countdown" };
    private Button settingsResetButton;
    private Graphic settingsResetLabel;
    private float resetConfirmUntil;
    private static readonly string[] SettingsGroupKeys = {
        "settings.group_appearance", "settings.group_audio",
        "settings.group_performance", "settings.group_game", "settings.group_effects"
    };
    private TMP_Dropdown fpsDropdown;
    private TMP_Text fpsLabel, fpsCaption, fpsItemLabel, fpsArrow;
    private Image fpsDropdownImage, fpsTemplateImage, fpsItemImage, fpsCheck;
    private int[] fpsOptions;
    private bool fpsSettingsWasOpen;
    private Language fpsLanguage;
    private Toggle showFpsToggle;
    private TMP_Text showFpsLabel, fpsCornerLabel;
    private TMP_Dropdown fpsCornerDropdown;
    private TMP_Text fpsCornerArrow;
    private Language fpsCounterLanguage;
    private bool fpsCounterLanguageSet;
    private static readonly string[] FpsCornerKeys = {
        "settings.fps_top_left", "settings.fps_top_right",
        "settings.fps_bottom_left", "settings.fps_bottom_right"
    };

    // Gameplay HUD reads the existing GameManager state without changing rules.
    private GameManager hudGameManager;
    private Graphic a3MatchInfo;
    private Language a3HudLanguage;
    private bool a3HudLanguageSet, a3HudSideLayout, gameModalAutoPaused;
    private readonly Image[] hudPanels = new Image[3];
    private readonly Image[] hudIcons = new Image[3];
    private readonly TMP_Text[] hudTexts = new TMP_Text[3];
    private Image hudTimerTrack, hudTimerFill;
    private float lastHudRatio = -1f;
    private int lastHudPlayer = -1;
    private bool lastHudCompetitive;
    private bool CompetitiveHud => GameSettings.SelectedGameMode != GameMode.SinglePlayer;

    // New modal is a full-canvas sibling of the safe area, so it can block
    // pointer input even outside the safe area while its box fits inside it.
    private Image gameModalBackdrop, gameModalBox, gameModalIcon, gameModalDivider;
    private Image gameModalHero, gameModalNotice, gameModalAchievementBox;
    private readonly Image[] a5RecordCards = new Image[3];
    private readonly Graphic[] a5RecordLabels = new Graphic[3];
    private readonly Graphic[] a5RecordValues = new Graphic[3];
    private Graphic gameModalTitle, gameModalMessage, gameModalHeroLabel, gameModalHeroValue;
    private Graphic gameModalNoticeText, gameModalAchievementText;
    private readonly Image[] gameModalStats = new Image[4];
    private readonly Graphic[] gameModalStatLabels = new Graphic[4];
    private readonly Graphic[] gameModalStatValues = new Graphic[4];
    private readonly Image[] gameModalPlayers = new Image[2];
    private readonly Graphic[] gameModalPlayerLabels = new Graphic[2];
    private readonly Graphic[] gameModalPlayerValues = new Graphic[2];
    private Button gameModalResume, gameModalRestart, gameModalMenu;
    private Graphic gameModalResumeLabel, gameModalRestartLabel, gameModalMenuLabel;
    private CanvasGroup gameModalUnderlying;
    private bool underlyingInteractable, underlyingRaycasts;
    private GameObject gameModalPreviousSelection;
    private bool gameModalReady, gameModalHasAchievements;
    private bool gameModalCreationAttempted;
    private GameMode lastDifficultyMode;
    private int gameModalKind; // 0 closed, 1 pause, 2 win, 3 loss, 4 match, 5 restart confirm, 6 menu confirm
    private Language gameModalLanguage;

    // B4: presentation only. Reuse a bounded set of non-interactive graphics.
    private const int B4ConfettiCount = 24;
    private readonly Image[] b4Confetti = new Image[B4ConfettiCount];
    private readonly Image[] b4RecordEdges = new Image[4];
    private float b4ResultElapsed;
    private bool b4ResultPlaying, b4Celebrate, b4Defeat, b4Record, b4Achievement;


    // Display values mirror the existing Start*Game methods in MenuManager.
    // This presentation layer does not change any gameplay settings.
    private static readonly string[] DifficultyButtons =
        { "EasyButton", "MediumButton", "HardButton", "VeryHardButton" };
    private static readonly int[] DifficultyRows = { 3, 4, 4, 4 };
    private static readonly int[] DifficultyColumns = { 4, 5, 6, 7 };
    private static readonly int[] DifficultyTimes = { 45, 70, 85, 105 };
    private static readonly int[] DifficultyMoves = { 18, 30, 36, 44 };
    private static readonly string[] DifficultyNamesTr = { "Kolay", "Orta", "Zor", "Çok Zor" };
    private static readonly string[] DifficultyNamesEn = { "Easy", "Medium", "Hard", "Very Hard" };
    private static readonly Color[] DifficultyColors =
    {
        new Color32(139, 211, 155, 255),
        new Color32(237, 202, 97, 255),
        new Color32(236, 155, 98, 255),
        new Color32(229, 130, 152, 255)
    };

    private sealed class DifficultyCardView
    {
        public Graphic Title;
        public Graphic Details;
        public Graphic Limits;
    }

    private readonly DifficultyCardView[] difficultyCards = new DifficultyCardView[4];

    private sealed class ScoreRowView
    {
        public Image Background, Accent;
        public Graphic Name, Grid, Value;
    }
    private readonly ScoreRowView[] scoreRows = new ScoreRowView[4];
    private readonly int[] scoreValues = new int[4];
    private Image scoreTrophy, scoreDivider, scoreResetBackdrop, scoreResetBox;
    private Graphic scoreColumnName, scoreColumnValue, scoreResetTitle, scoreResetMessage;
    private Graphic scoreCancelLabel, scoreConfirmLabel;
    private Button scoreCancelButton, scoreConfirmButton;
    private Button scoreOriginalReset, scoreOriginalBack;
    private bool scoreResetWasInteractable, scoreBackWasInteractable;
    private System.Action pendingScoreReset;
    private bool scoreTableReady;
    private bool achievementsReady;
    private sealed class AchievementView
    {
        public string Key;
        public Image Background, Badge, Icon;
        public Graphic Title, Description, Status, UnlockDate;
    }
    private readonly List<AchievementView> achievementViews = new List<AchievementView>();
    private readonly Button[] achievementFilters = new Button[3];
    private readonly Graphic[] achievementFilterLabels = new Graphic[3];
    private Button achievementHideDetailsButton;
    private Graphic achievementHideDetailsLabel;
    private Image achievementHeaderIcon, achievementDivider, achievementTrack, achievementFill;
    private Graphic achievementProgress, achievementEmpty;
    private ScrollRect achievementScroll;
    private RectTransform achievementContent;
    private Scrollbar achievementScrollbar;
    private Image achievementScrollbarTrack, achievementScrollbarHandle;
    private Button achievementOriginalReset;
    private Image achievementResetBackdrop, achievementResetBox;
    private Graphic achievementResetTitle, achievementResetMessage, achievementCancelLabel, achievementConfirmLabel;
    private Button achievementCancelButton, achievementConfirmButton;
    private readonly Dictionary<Button,bool> achievementSavedButtons = new Dictionary<Button,bool>();
    private System.Action pendingAchievementReset;
    private int achievementFilter;
    private bool achievementWasOpen;
    private bool achievementScrollWasEnabled, achievementScrollbarWasInteractable;


    public static PixelGameUI Install(bool isMenu)
    {
        // The persistent FPS overlay is not a scene UI. Never install on it.
        Canvas canvas=null;
        var activeScene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        foreach(var candidate in FindObjectsByType<Canvas>(FindObjectsSortMode.None))
        {
            if(candidate.GetComponentInParent<FPSCounter>() || !candidate.isRootCanvas) continue;
            if(!canvas) canvas=candidate;
            if(candidate.gameObject.scene==activeScene) {canvas=candidate;break;}
        }
        if (!canvas) return null;
        var existing=canvas.GetComponent<PixelGameUI>();
        if(existing) return existing;
        var ui=canvas.gameObject.AddComponent<PixelGameUI>();
        ui.menu=isMenu;
#if UNITY_EDITOR
        // Restore before creating any controls or calculating the first layout.
        ui.layoutProfile=editorSessionProfile;
        PerformanceManager.SetEditorPhonePreview(ui.PhoneLayout);
#endif
        ui.Build(canvas);
        return ui;
    }

    private void Build(Canvas canvas)
    {
        var scaler=canvas.GetComponent<CanvasScaler>();
        if(scaler)
        {
            scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution=new Vector2(1280,720);
            scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight=1;
        }
        foreach(var rect in canvas.GetComponentsInChildren<RectTransform>(true))
            if(!elements.ContainsKey(rect.name)) elements.Add(rect.name,rect);
        safeRoot=new GameObject("PixelSafeArea",typeof(RectTransform)).GetComponent<RectTransform>();
        safeRoot.SetParent(canvas.transform,false);
        var children=new List<Transform>();
        foreach(Transform child in canvas.transform)
            if(child!=safeRoot && child.name!="Background") children.Add(child);
        foreach(var child in children) child.SetParent(safeRoot,false);
        if(!menu && Get("Board")) Get("Board").SetParent(safeRoot,false);
        // Keep modal panels above the board after reparenting.
        if(Get("PausePanel")) Get("PausePanel").SetAsLastSibling();
        if(Get("GameOverPanel")) Get("GameOverPanel").SetAsLastSibling();
        CreateBackgroundPattern();
        if(menu)
        {
            CreateSettingsBackdrop();
            CreateSettingsTitleDivider();
            CreateFpsSelector();
            CreateFpsCounterSettings();
            CreateExtraSettings();
            CreateDifficultyCards();
            CreateA2Menu();
            // Score and achievement panels are built on their first opening.
            CreateGear();
            var header=new GameObject("MenuHeader",typeof(RectTransform)).GetComponent<RectTransform>();
            header.SetParent(safeRoot,false);
            header.SetAsFirstSibling();
            elements.Add("MenuHeader",header);
            PixelMenuHeader.Create(header);
            if(Get("TitleText")) Get("TitleText").gameObject.SetActive(false);
        }
        else
        {
            CreateGameHud();
            // Build the pause/result overlay only when it is first needed.
        }
        ApplyLayout();
        ApplySkin();
        pixelTooltips=TooltipManager.Install(canvas);
        RegisterTooltips();
        if(menu)
        {
            int created=0;
            foreach(var view in difficultyCards)
                if(view!=null) created++;
            Debug.Log($"[Hafiza] Asama 3 UI aktif: {created}/4 zorluk karti olusturuldu.");
        }
    }

    private RectTransform Get(string name)
    {
        if (elements.Count == 0)
            foreach (var rect in GetComponentsInChildren<RectTransform>(true))
                if (!elements.ContainsKey(rect.name)) elements.Add(rect.name, rect);
        return elements.TryGetValue(name, out var rectTransform) ? rectTransform : null;
    }

    public static bool RefreshLayout()
    {
        var ui=FindFirstObjectByType<PixelGameUI>();
        if(!ui) return false;
        ui.ApplyLayout(); return true;
    }

    // Visibility changes normally do not require a global Canvas layout pass.
    public static bool RefreshMenuVisibility()
    {
        var ui=FindFirstObjectByType<PixelGameUI>();
        if(!ui || !ui.menu || !ui.safeRoot) return false;
        if(ui.lastSize!=new Vector2(Screen.width,Screen.height) || ui.lastSafe!=Screen.safeArea ||
           ui.lastProfile!=ui.layoutProfile)
            ui.ApplyLayout();
        else
        {
            if(ui.lastDifficultyMode!=GameSettings.SelectedGameMode) ui.RefreshDifficultyCards();
            ui.SyncSettingsModal();
        }
        return true;
    }

    public static void PrepareScorePanel()
    {
        var ui=FindFirstObjectByType<PixelGameUI>();
        if(ui && ui.menu) ui.EnsureScoreTable();
    }

    public static void PrepareAchievementPanel()
    {
        var ui=FindFirstObjectByType<PixelGameUI>();
        if(ui && ui.menu) ui.EnsureAchievementTable();
    }

    private bool EnsureScoreTable()
    {
        if(scoreTableReady) return true;
        CreateScoreTable();
        if(!scoreTableReady) return false;
        LayoutScoreTable();
        ApplyMenuProfile();
        ApplyScoreSkin(GameSettings.SelectedVisualTheme==VisualTheme.Dark);
        ApplyPanelTypography(Get("ScoresPanel"));
        return true;
    }

    private bool EnsureAchievementTable()
    {
        if(achievementsReady) return true;
        CreateAchievementTable();
        if(!achievementsReady) return false;
        LayoutAchievementTable(false);
        ApplyMenuProfile();
        ApplyAchievementSkin(GameSettings.SelectedVisualTheme==VisualTheme.Dark, false);
        ApplyPanelTypography(Get("AchievementsPanel"));
        RegisterAchievementTooltips();
        return true;
    }

    private void ApplyPanelTypography(RectTransform panel)
    {
        if(!panel) return;
        foreach(var label in panel.GetComponentsInChildren<TMP_Text>(true)) ApplySceneFont(label,null,null);
        foreach(var label in panel.GetComponentsInChildren<Text>(true)) ApplySceneFont(label,null,null);
    }

    public static void RefreshSkin()
    {
        var ui=FindFirstObjectByType<PixelGameUI>();
        if(ui) ui.ApplySkin();
    }

    public static void RefreshSettingsModal()
    {
        var ui=FindFirstObjectByType<PixelGameUI>();
        if(ui) ui.SyncSettingsModal();
    }

    private void SyncSettingsModal()
    {
        if(!menu) return;

        var popup=Get("SettingsPopupPanel");
        var backdrop=Get("PixelSettingsBackdrop");
        var mainPanel=Get("MainButtonsPanel");
        var header=Get("MenuHeader");
        bool open=popup && popup.gameObject.activeSelf;
        if(open && !fpsSettingsWasOpen)
        {
            RefreshExtraSettings();
            RefreshFpsOptions();
            RefreshFpsCounterSettings();
        }
        if(!open && fpsSettingsWasOpen)
        {
            resetConfirmUntil=0f;
            RefreshExtraSettings();
            if(fpsDropdown) fpsDropdown.Hide();
            if(fpsCornerDropdown) fpsCornerDropdown.Hide();
        }
        fpsSettingsWasOpen=open;

        // Keep the decorative header visible behind the modal, even when
        // MenuManager temporarily hides the main button panel.
        if(header)
        {
            bool showHeader=open || (mainPanel && mainPanel.gameObject.activeSelf);
            if(header.gameObject.activeSelf!=showHeader)
                header.gameObject.SetActive(showHeader);
        }

        if(!backdrop || !popup) return;
        if(backdrop.gameObject.activeSelf!=open)
            backdrop.gameObject.SetActive(open);
        if(!open) return;

        // Both objects are direct children of PixelSafeArea. The popup must
        // render and receive input above the full-screen raycast blocker.
        if(popup.parent!=backdrop.parent) return;
        int last=popup.parent.childCount-1;
        if(popup.GetSiblingIndex()!=last)
            popup.SetAsLastSibling();
        int behind=popup.GetSiblingIndex()-1;
        if(backdrop.GetSiblingIndex()!=behind)
            backdrop.SetSiblingIndex(behind);
    }

    private void Update()
    {
#if ENABLE_INPUT_SYSTEM
        // A single scene UI owns shortcuts, so a key press is handled only once.
        if (Application.isMobilePlatform || PhoneLayout || !Application.isFocused) return;
        var keyboard=UnityEngine.InputSystem.Keyboard.current;
        if (keyboard==null) return;

        if (keyboard.mKey.wasPressedThisFrame)
        {
            GameSettings.SetMuted(!GameSettings.IsMuted);
            if(menu) RefreshExtraSettings();
        }
        if (keyboard.f3Key.wasPressedThisFrame)
        {
            PerformanceManager.SetShowFps(!PerformanceManager.ShowFps);
            if(menu) RefreshFpsCounterSettings();
        }
        if (keyboard.f11Key.wasPressedThisFrame && Application.platform!=RuntimePlatform.WebGLPlayer)
        {
            GameSettings.SetFullscreen(!GameSettings.IsFullscreen);
            if(menu && Get("FullscreenToggle") && Get("FullscreenToggle").TryGetComponent<Toggle>(out var fullscreen))
                fullscreen.SetIsOnWithoutNotify(GameSettings.IsFullscreen);
        }

        if(menu || FirstGameTutorialOpen || !hudGameManager || !hudGameManager.AcceptGameplayShortcuts) return;
        if(keyboard.escapeKey.wasPressedThisFrame)
        {
            if(hudGameManager.HudConfirmationKind!=0) hudGameManager.CancelGameConfirmation();
            else hudGameManager.TogglePause();
            return;
        }
        if(hudGameManager.HudConfirmationKind!=0) return;
        if(keyboard.rKey.wasPressedThisFrame)
        {
            hudGameManager.RestartGame();
            return;
        }
        if(keyboard.hKey.wasPressedThisFrame) hudGameManager.UseHint();
#endif
    }

    private void LateUpdate()
    {
        if(lastSize!=new Vector2(Screen.width,Screen.height) || lastSafe!=Screen.safeArea ||
            lastProfile!=layoutProfile) ApplyLayout();
        if(lastTheme!=GameSettings.SelectedVisualTheme) ApplySkin();
        if(menu)
        {
            SyncSettingsModal();
            if(resetConfirmUntil>0f && Time.unscaledTime>=resetConfirmUntil)
            {
                resetConfirmUntil=0f;
                RefreshExtraSettings();
            }
            if(scoreResetBackdrop && scoreResetBackdrop.gameObject.activeSelf &&
                (!Get("ScoresPanel") || !Get("ScoresPanel").gameObject.activeInHierarchy))
                CloseScoreResetModal();
            var achievementPanel=Get("AchievementsPanel");
            bool achievementOpen=achievementPanel && achievementPanel.gameObject.activeInHierarchy;
            if(achievementResetBackdrop && achievementResetBackdrop.gameObject.activeSelf && !achievementOpen)
                CloseAchievementResetModal();
            if(achievementOpen && !achievementWasOpen && EnsureAchievementTable()) RefreshAchievementCards(true);
            achievementWasOpen=achievementOpen;
        }
        else
        {
            RefreshGameHud();
            SyncGameModal();
            RefreshStartCountdown();
            UpdateB4ResultEffects();
        }
    }

    // Shared panel motion uses unscaled time so pause/confirmation UI also animates.
    public static void ShowB5Panel(GameObject panel)
    {
        if (!panel) return;
        var motion = panel.GetComponent<B5PanelMotion>();
        if (!motion) motion = panel.AddComponent<B5PanelMotion>();
        bool wasActive = panel.activeSelf;
        panel.SetActive(true);
        if (!wasActive || motion.Closing) motion.Open();
    }

    public static bool TryCloseB5Panel(GameObject panel, System.Action onClosed)
    {
        if (!panel || !panel.activeInHierarchy) return false;
        var motion = panel.GetComponent<B5PanelMotion>();
        if (motion && motion.Closing) return true;
        if (!GameSettings.AnimationsEnabled) return false;
        if (!motion) motion = panel.AddComponent<B5PanelMotion>();
        motion.Close(onClosed, true);
        return true;
    }

    private static void HideB5Visual(GameObject panel)
    {
        if (!panel || !panel.activeInHierarchy) return;
        if (!GameSettings.AnimationsEnabled) { panel.SetActive(false); return; }
        var motion = panel.GetComponent<B5PanelMotion>();
        if (!motion) motion = panel.AddComponent<B5PanelMotion>();
        // The gameplay/modal state is already closed. Do not intercept any input.
        motion.Close(() => { if (panel) panel.SetActive(false); }, false);
    }

    private sealed class B5PanelMotion : MonoBehaviour
    {
        private CanvasGroup group;
        private float alpha, from, elapsed, duration, originalAlpha;
        private bool running, savedInteractable, savedRaycasts;
        private System.Action completed;
        public bool Closing { get; private set; }

        private void EnsureGroup()
        {
            if (group) return;
            group = GetComponent<CanvasGroup>();
            if (!group) group = gameObject.AddComponent<CanvasGroup>();
            originalAlpha = group.alpha;
            savedInteractable = group.interactable;
            savedRaycasts = group.blocksRaycasts;
            alpha = originalAlpha;
        }

        public void Open()
        {
            EnsureGroup();
            if (Closing) RestoreInput();
            completed = null;
            Closing = false;
            if (!GameSettings.AnimationsEnabled)
            {
                running = false;
                group.alpha = alpha = originalAlpha;
                return;
            }
            from = alpha = 0f;
            elapsed = 0f;
            duration = .2f;
            running = true;
            group.alpha = 0f;
        }

        public void Close(System.Action action, bool blockDuringClose)
        {
            if (Closing) return;
            EnsureGroup();
            savedInteractable = group.interactable;
            savedRaycasts = group.blocksRaycasts;
            group.interactable = false;
            group.blocksRaycasts = blockDuringClose && savedRaycasts;
            completed = action;
            Closing = running = true;
            from = group.alpha;
            elapsed = 0f;
            duration = .15f;
        }

        private void Update()
        {
            if (!running || !group) return;
            elapsed = GameSettings.AnimationsEnabled ? elapsed + Time.unscaledDeltaTime : duration;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / duration));
            group.alpha = alpha = Mathf.Lerp(from, Closing ? 0f : originalAlpha, t);
            if (elapsed < duration) return;
            running = false;
            if (!Closing) return;
            var action = completed;
            completed = null;
            Closing = false;
            RestoreInput();
            // The original close callback owns visibility and any logical state.
            try { action?.Invoke(); }
            finally { if (group && gameObject.activeInHierarchy) group.alpha = originalAlpha; }
        }

        private void RestoreInput()
        {
            if (!group) return;
            group.interactable = savedInteractable;
            group.blocksRaycasts = savedRaycasts;
        }

        private void OnDisable()
        {
            if (Closing) RestoreInput();
            if (group) group.alpha = originalAlpha;
            completed = null;
            Closing = running = false;
        }
    }

    // Both primary scene routes retain their existing validation and sceneLoading guard.
    public static AsyncOperation LoadSceneWithB5Fade(string sceneName)
    {
        var operation = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(sceneName,
            UnityEngine.SceneManagement.LoadSceneMode.Single);
        if (operation == null || !GameSettings.AnimationsEnabled) return operation;
        GameObject root = null;
        try
        {
            root = new GameObject("B5SceneFade", typeof(RectTransform), typeof(Canvas), typeof(GraphicRaycaster));
            DontDestroyOnLoad(root);
            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 32750;
            var image = new GameObject("Fade", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            image.transform.SetParent(root.transform, false);
            image.rectTransform.anchorMin = Vector2.zero;
            image.rectTransform.anchorMax = Vector2.one;
            image.rectTransform.offsetMin = image.rectTransform.offsetMax = Vector2.zero;
            image.color = new Color(0f, 0f, 0f, 0f);
            image.raycastTarget = true;
            var fade = root.AddComponent<B5SceneFade>();
            fade.Begin(operation, image);
        }
        catch (System.Exception exception)
        {
            operation.allowSceneActivation = true;
            if (root) Destroy(root);
            Debug.LogWarning("Scene fade skipped: " + exception.Message);
        }
        return operation;
    }

    private sealed class B5SceneFade : MonoBehaviour
    {
        private AsyncOperation operation;
        private Image image;
        private float elapsed;
        private int phase;

        public void Begin(AsyncOperation load, Image overlay)
        {
            operation = load;
            image = overlay;
            operation.allowSceneActivation = false;
        }

        private void Update()
        {
            if (operation == null || !image) { Destroy(gameObject); return; }
            elapsed += Time.unscaledDeltaTime;
            if (phase == 0)
            {
                image.color = new Color(0f, 0f, 0f, Mathf.Clamp01(elapsed / .125f));
                if (elapsed < .125f) return;
                operation.allowSceneActivation = true;
                phase = 1;
            }
            if (phase == 1)
            {
                if (!operation.isDone) return;
                phase = 2;
                elapsed = 0f;
            }
            if (phase == 2)
            {
                image.color = new Color(0f, 0f, 0f, 1f - Mathf.Clamp01(elapsed / .125f));
                if (elapsed >= .125f) Destroy(gameObject);
            }
        }

        private void OnDisable()
        {
            if (operation != null && !operation.isDone) operation.allowSceneActivation = true;
        }
    }

    private void ApplyLayout()
    {
#if UNITY_EDITOR
        // Inspector changes are detected by LateUpdate; persist the selection
        // before applying the layout so the next scene inherits it.
        editorSessionProfile=layoutProfile;
#endif
        if(!safeRoot || Screen.width<=0 || Screen.height<=0) return;

        lastSize=new Vector2(Screen.width,Screen.height);
        lastSafe=Screen.safeArea;
        lastProfile=layoutProfile;

        safeRoot.anchorMin=PhoneLayout
            ? new Vector2(lastSafe.xMin/Screen.width,lastSafe.yMin/Screen.height)
            : Vector2.zero;

        safeRoot.anchorMax=PhoneLayout
            ? new Vector2(lastSafe.xMax/Screen.width,lastSafe.yMax/Screen.height)
            : Vector2.one;

        safeRoot.offsetMin=new Vector2(20,16);
        safeRoot.offsetMax=new Vector2(-20,-16);

        Canvas.ForceUpdateCanvases();

        // The persistent overlay follows the current preview/device layout,
        // including changes of scene and Inspector profile.
        FPSCounter.SetLayoutContext(PhoneLayout,menu);

        // A profile change from either scene must update the preview FPS target.
        // Only the menu owns the dropdown, and real player behavior is unchanged.
        if(PerformanceManager.SetEditorPhonePreview(PhoneLayout) && menu)
        {
            if(fpsDropdown) fpsDropdown.Hide();
            RefreshFpsOptions();
        }
        if(menu)
        {
            LayoutMenu();
            ApplyMenuProfile();
            SyncSettingsModal();
        }
        else
        {
            if(PhoneLayout) LayoutGame();
            else LayoutDesktopGame();

            lastHudRatio=-1f;
            a3HudLanguageSet=false;
            RefreshGameHud();
            LayoutGameModal();
            LayoutFirstGameTutorial();
            LayoutStartCountdown();
        }
    }

    private void ApplyMenuProfile()
    {
        float headerScale=Mathf.Min(1,(safeRoot.rect.width-150)/640);
        float headerY=safeRoot.rect.height*.5f-104*headerScale;
        Place("MenuHeader",0,headerY,640,184);
        var header=Get("MenuHeader");
        if(header) header.localScale=Vector3.one*headerScale;
        // Fit whole dialogs without changing their internal spacing; desktop controls
        // deliberately occupy less of the window than the touch-oriented phone layout.
        float preferredScale=PhoneLayout ? 1f : .8f;
        foreach(string name in new[]{"MainButtonsPanel","DifficultyPanel","ScoresPanel","AchievementsPanel","SettingsPopupPanel","PixelHowToPlayPanel"})
        {
            var panel=Get(name);
            if(!panel) continue;
            float preferred=name=="SettingsPopupPanel" ? 1f : preferredScale;
            float scale=Mathf.Min(preferred,(safeRoot.rect.width-24)/Mathf.Max(1,panel.rect.width));
            if(name=="PixelHowToPlayPanel" || name=="DifficultyPanel" || name=="SettingsPopupPanel" || (name=="ScoresPanel" && scoreTableReady) || (name=="AchievementsPanel" && achievementsReady))
            {
                // Scale the entire dialog, not individual controls, to fit the safe area.
                scale=Mathf.Min(scale,(safeRoot.rect.height-24)/Mathf.Max(1,panel.rect.height));
                scale=Mathf.Max(.01f,scale);
            }
            panel.localScale=Vector3.one*scale;
        }
        var mainPanel=Get("MainButtonsPanel");
        if(mainPanel)
        {
            float headerBottom=headerY-92*headerScale;
            float bottomEdge=-safeRoot.rect.height*.5f;
            float available=Mathf.Max(1f,headerBottom-bottomEdge-32f);
            float menuScale=Mathf.Max(.01f,Mathf.Min(mainPanel.localScale.x,available/Mathf.Max(1f,mainPanel.rect.height)));
            mainPanel.localScale=Vector3.one*menuScale;
            float halfH=mainPanel.rect.height*.5f*menuScale;
            float targetY=(headerBottom+bottomEdge)*.5f;
            float maxY=headerBottom-16-halfH;
            mainPanel.anchoredPosition=new Vector2(0,Mathf.Min(targetY,maxY));
        }
        if(!PhoneLayout)
        {
            Place("TitleText",0,safeRoot.rect.height*.34f,Mathf.Min(800,safeRoot.rect.width-140),74);
            TextSize(Get("TitleText"),46);
            Place("SettingsButtonTopRight",safeRoot.rect.width*.5f-30,safeRoot.rect.height*.5f-30,56,56);
        }
    }

    private void LayoutDesktopGame()
    {
        LayoutGameplay(false);
    }

    private void Place(string name,float x,float y,float w,float h)
    {
        Place(Get(name),x,y,w,h);
    }
    private static void Place(RectTransform r,float x,float y,float w,float h)
    {
        if(!r) return;
        r.anchorMin=r.anchorMax=r.pivot=new Vector2(.5f,.5f);
        r.anchoredPosition=new Vector2(x,y); r.sizeDelta=new Vector2(w,h);
        r.localScale=Vector3.one;
    }
    private static void Stretch(RectTransform r,Vector2 min,Vector2 max)
    {
        if(!r) return;
        r.anchorMin=min; r.anchorMax=max;
        r.offsetMin=r.offsetMax=Vector2.zero; r.localScale=Vector3.one;
    }

    private void LayoutMenu()
    {
        float width=Mathf.Min(safeRoot.rect.width-32,1040);
        float height=safeRoot.rect.height;
        Place("TitleText",0,height*.35f,width-160,86);
        TextSize(Get("TitleText"),54);
        Place("SettingsButtonTopRight",safeRoot.rect.width*.5f-38,height*.5f-38,72,72);
        if(quickPlayButton && howToPlayButton)
            LayoutA2Menu();
        else
        {
            Place("MainButtonsPanel",0,-88,width,350);
            string[] names={"SinglePlayerButton","TwoPlayerButton","BotButton","ScoresButton","AchievementsButton","ExitButton"};
            float buttonWidth=(width-60)/2;
            for(int i=0;i<names.Length;i++) Place(names[i],(i%2==0?-1:1)*(buttonWidth+16)/2,102-i/2*102,buttonWidth,86);
        }
        LayoutDifficulty();

        if(scoreTableReady) LayoutScoreTable();
        else
        {
            Place("ScoresPanel",0,-20,width,490);
            Place("ScoresTitleText",0,185,width-60,64);
            Place("ScoresInfoText",0,15,width-80,250);
            Place("ResetScoresButton",-210,-190,350,64);
            Place("ScoresBackButton",210,-190,350,64);
        }
        if(achievementsReady) LayoutAchievementTable();
        else
        {
            Place("AchievementsPanel",0,-20,width,490);
            Place("AchievementsTitleText",0,185,width-60,60);
            Place("AchievementsScrollView",0,10,width-70,280);
            Place("ResetAchievementsButton",-210,-190,350,64); Place("AchievementsBackButton",210,-190,350,64);
        }
        LayoutSettings(width,height);
    }

    // Score records are supplied by MenuManager. No PlayerPrefs writes here.
    public static bool RefreshScoreTable(int easy,int medium,int hard,int veryHard)
    {
        var ui=FindFirstObjectByType<PixelGameUI>();
        if(!ui || !ui.menu || !ui.EnsureScoreTable()) return false;
        ui.scoreValues[0]=easy;
        ui.scoreValues[1]=medium;
        ui.scoreValues[2]=hard;
        ui.scoreValues[3]=veryHard;
        ui.RefreshScoreLabels();
        return true;
    }

    public static bool RequestScoreReset(System.Action confirm)
    {
        var ui=FindFirstObjectByType<PixelGameUI>();
        return ui && ui.OpenScoreResetModal(confirm);
    }

    public static void DismissScoreReset()
    {
        var ui=FindFirstObjectByType<PixelGameUI>();
        if(ui) ui.CloseScoreResetModal();
    }

    private void CreateScoreTable()
    {
        var panel=Get("ScoresPanel");
        var title=Get("ScoresTitleText");
        if(!panel || !title) return;
        Graphic source=title.GetComponent<TMP_Text>();
        if(!source) source=title.GetComponent<Text>();
        if(!source) return;

        scoreTrophy=CreateHudImage(panel,"PixelScoreTrophy");
        scoreTrophy.sprite=PixelUiSkin.Trophy;
        scoreTrophy.preserveAspect=true;
        scoreDivider=CreateHudImage(panel,"PixelScoreTitleDivider");
        scoreColumnName=CreateDifficultyLabel(panel,source,"PixelScoreDifficultyHeading",22,true);
        scoreColumnValue=CreateDifficultyLabel(panel,source,"PixelScoreValueHeading",22,true);

        for(int i=0;i<scoreRows.Length;i++)
        {
            var row=CreateHudImage(panel,"PixelScoreRow"+i);
            scoreRows[i]=new ScoreRowView
            {
                Background=row,
                Accent=CreateHudImage(row.transform,"Accent"),
                Name=CreateDifficultyLabel(row.rectTransform,source,"LevelName",30,true),
                Grid=CreateDifficultyLabel(row.rectTransform,source,"GridSize",24,false),
                Value=CreateDifficultyLabel(row.rectTransform,source,"BestScore",34,true)
            };
        }
        // Keep original serialized text references and only hide the old presentation.
        var oldInfo=Get("ScoresInfoText");
        if(oldInfo)
        {
            foreach(var label in oldInfo.GetComponentsInChildren<TMP_Text>(true)) label.enabled=false;
            foreach(var label in oldInfo.GetComponentsInChildren<Text>(true)) label.enabled=false;
        }

        scoreOriginalReset=Get("ResetScoresButton") ? Get("ResetScoresButton").GetComponent<Button>() : null;
        scoreOriginalBack=Get("ScoresBackButton") ? Get("ScoresBackButton").GetComponent<Button>() : null;

        scoreResetBackdrop=CreateHudImage(panel,"PixelScoreResetBackdrop",true);
        scoreResetBackdrop.raycastTarget=true;
        Stretch(scoreResetBackdrop.rectTransform,Vector2.zero,Vector2.one);
        scoreResetBox=CreateHudImage(scoreResetBackdrop.transform,"PixelScoreResetDialog");
        scoreResetBox.raycastTarget=true;
        scoreResetTitle=CreateDifficultyLabel(scoreResetBox.rectTransform,source,"ResetTitle",34,true);
        scoreResetMessage=CreateDifficultyLabel(scoreResetBox.rectTransform,source,"ResetMessage",24,false);
        scoreCancelButton=CreateScoreModalButton(scoreResetBox.rectTransform,source,"PixelScoreCancel",out scoreCancelLabel);
        scoreConfirmButton=CreateScoreModalButton(scoreResetBox.rectTransform,source,"PixelScoreConfirm",out scoreConfirmLabel);
        scoreCancelButton.onClick.AddListener(CloseScoreResetModal);
        scoreConfirmButton.onClick.AddListener(ConfirmScoreResetModal);

        // Keep keyboard/controller navigation inside the confirmation dialog.
        var cancelNav=scoreCancelButton.navigation;
        cancelNav.mode=Navigation.Mode.Explicit;
        cancelNav.selectOnRight=scoreConfirmButton;
        scoreCancelButton.navigation=cancelNav;
        var confirmNav=scoreConfirmButton.navigation;
        confirmNav.mode=Navigation.Mode.Explicit;
        confirmNav.selectOnLeft=scoreCancelButton;
        scoreConfirmButton.navigation=confirmNav;

        scoreTableReady=true;
    }

    private static Button CreateScoreModalButton(RectTransform parent,Graphic source,string name,out Graphic label)
    {
        var image=CreateHudImage(parent,name);
        image.raycastTarget=true;
        var button=image.gameObject.AddComponent<Button>();
        button.targetGraphic=image;
        label=CreateDifficultyLabel(image.rectTransform,source,"Label",28,true);
        return button;
    }

    private void LayoutScoreTable()
    {
        Place("ScoresPanel",0,0,1040,600);
        Place("ScoresTitleText",24,250,620,60);
        Place(scoreTrophy.rectTransform,-160,250,46,46);
        Place(scoreDivider.rectTransform,0,210,940,3);
        Place(scoreColumnName.rectTransform,-255,177,370,32);
        Place(scoreColumnValue.rectTransform,285,177,350,32);

        for(int i=0;i<scoreRows.Length;i++)
        {
            var row=scoreRows[i];
            Place(row.Background.rectTransform,0,127-i*85,940,74);
            Place(row.Accent.rectTransform,-451,0,8,54);
            Place(row.Name.rectTransform,-257,0,300,52);
            Place(row.Grid.rectTransform,0,0,160,48);
            Place(row.Value.rectTransform,270,0,350,52);
        }
        Place("ResetScoresButton",-246,-241,448,66);
        Place("ScoresBackButton",246,-241,448,66);

        Stretch(scoreResetBackdrop.rectTransform,Vector2.zero,Vector2.one);
        Place(scoreResetBox.rectTransform,0,0,780,300);
        Place(scoreResetTitle.rectTransform,0,91,690,56);
        Place(scoreResetMessage.rectTransform,0,14,680,86);
        Place(scoreCancelButton.GetComponent<RectTransform>(),-172,-92,300,64);
        Place(scoreConfirmButton.GetComponent<RectTransform>(),172,-92,300,64);
        scoreResetBackdrop.transform.SetAsLastSibling();
        RefreshScoreLabels();
    }

    private static void SetScoreLabel(Graphic label,string value,Color color)
    {
        if(!label) return;
        label.color=color;
        if(label is TMP_Text tmp) tmp.text=value;
        else if(label is Text legacy) legacy.text=value;
    }

    private static void AlignScoreLabel(Graphic label,bool right)
    {
        if(label is TMP_Text tmp)
            tmp.alignment=right ? TextAlignmentOptions.MidlineRight : TextAlignmentOptions.MidlineLeft;
        else if(label is Text legacy)
            legacy.alignment=right ? TextAnchor.MiddleRight : TextAnchor.MiddleLeft;
    }

    private void RefreshScoreLabels()
    {
        if(!scoreTableReady) return;
        bool english=GameSettings.SelectedLanguage==Language.English;
        bool dark=GameSettings.SelectedVisualTheme==VisualTheme.Dark;
        Color text=dark ? new Color32(249,243,255,255) : PixelUiSkin.Ink;
        Color muted=dark ? new Color32(220,204,246,255) : new Color32(74,49,113,255);
        var culture=System.Globalization.CultureInfo.GetCultureInfo(english ? "en-US" : "tr-TR");
        SetScoreLabel(scoreColumnName,english ? "DIFFICULTY" : "ZORLUK",muted);
        SetScoreLabel(scoreColumnValue,english ? "BEST SCORE" : "EN İYİ SKOR",muted);
        AlignScoreLabel(scoreColumnName,false);
        AlignScoreLabel(scoreColumnValue,true);
        for(int i=0;i<scoreRows.Length;i++)
        {
            var row=scoreRows[i];
            // Darken the difficulty text in light mode for readable contrast.
            Color accent=dark ? DifficultyColors[i] : Color.Lerp(DifficultyColors[i],PixelUiSkin.Ink,.67f);
            SetScoreLabel(row.Name,english ? DifficultyNamesEn[i] : DifficultyNamesTr[i],accent);
            SetScoreLabel(row.Grid,$"{DifficultyRows[i]}×{DifficultyColumns[i]}",muted);
            SetScoreLabel(row.Value,scoreValues[i].ToString("N0",culture),text);
            AlignScoreLabel(row.Name,false);
            AlignScoreLabel(row.Value,true);
        }
        SetScoreLabel(scoreResetTitle,english ? "Reset scores?" : "Skorlar sıfırlansın mı?",text);
        SetScoreLabel(scoreResetMessage,english
            ? "All four best scores will be deleted. This cannot be undone."
            : "Dört zorluk seviyesindeki tüm rekorlar silinecek. Bu işlem geri alınamaz.",text);
        SetScoreLabel(scoreCancelLabel,english ? "Cancel" : "İptal",PixelUiSkin.Ink);
        SetScoreLabel(scoreConfirmLabel,english ? "Reset" : "Sıfırla",PixelUiSkin.Ink);
    }

    private void ApplyScoreSkin(bool dark)
    {
        if(!scoreTableReady) return;
        var title=Get("ScoresTitleText");
        if(title)
        {
            TextSize(title,38);
            if(title.TryGetComponent<TMP_Text>(out var tmpTitle))
                tmpTitle.fontStyle |= FontStyles.Bold;
            if(title.TryGetComponent<Text>(out var legacyTitle))
                legacyTitle.fontStyle=FontStyle.Bold;
        }
        PixelUiSkin.GoldIcon(scoreTrophy,PixelUiSkin.Trophy,dark);
        scoreDivider.color=dark ? new Color32(143,122,191,160) : new Color32(111,86,163,135);
        foreach(var row in scoreRows)
            PixelUiSkin.Panel(row.Background,dark ? new Color32(51,37,87,255) : new Color32(244,234,255,255));
        for(int i=0;i<scoreRows.Length;i++)
            scoreRows[i].Accent.color=DifficultyColors[i];
        scoreResetBackdrop.color=new Color32(16,11,36,225);
        PixelUiSkin.Panel(scoreResetBox,dark ? new Color32(76,58,116,255) : new Color32(215,197,241,255));
        if(scoreOriginalReset) PixelUiSkin.Button(scoreOriginalReset,DifficultyColors[3]);
        PixelUiSkin.Button(scoreCancelButton,PixelUiSkin.Lavender);
        PixelUiSkin.Button(scoreConfirmButton,DifficultyColors[3]);
        RefreshScoreLabels();
    }

    private bool OpenScoreResetModal(System.Action confirm)
    {
        var panel=Get("ScoresPanel");
        if(!scoreTableReady || !panel || !panel.gameObject.activeInHierarchy || confirm==null)
            return false;
        if(scoreResetBackdrop.gameObject.activeSelf) return true;
        pendingScoreReset=confirm;
        if(scoreOriginalReset)
        {
            scoreResetWasInteractable=scoreOriginalReset.interactable;
            scoreOriginalReset.interactable=false;
        }
        if(scoreOriginalBack)
        {
            scoreBackWasInteractable=scoreOriginalBack.interactable;
            scoreOriginalBack.interactable=false;
        }
        RefreshScoreLabels();
        scoreResetBackdrop.transform.SetAsLastSibling();
        ShowB5Panel(scoreResetBackdrop.gameObject);
        var events=UnityEngine.EventSystems.EventSystem.current;
        if(events) events.SetSelectedGameObject(scoreCancelButton.gameObject);
        return true;
    }

    private void CloseScoreResetModal()
    {
        pendingScoreReset=null;
        if(!scoreResetBackdrop || !scoreResetBackdrop.gameObject.activeSelf) return;
        scoreResetBackdrop.gameObject.SetActive(false);
        if(scoreOriginalReset) scoreOriginalReset.interactable=scoreResetWasInteractable;
        if(scoreOriginalBack) scoreOriginalBack.interactable=scoreBackWasInteractable;
        var events=UnityEngine.EventSystems.EventSystem.current;
        if(events && scoreOriginalReset && scoreOriginalReset.gameObject.activeInHierarchy)
            events.SetSelectedGameObject(scoreOriginalReset.gameObject);
    }

    private void ConfirmScoreResetModal()
    {
        var panel=Get("ScoresPanel");
        var action=pendingScoreReset;
        bool valid=scoreResetBackdrop && scoreResetBackdrop.gameObject.activeInHierarchy &&
            panel && panel.gameObject.activeInHierarchy;
        CloseScoreResetModal();
        if(valid) action?.Invoke();
    }


    public static bool RefreshAchievementsTable()
    {
        var ui=FindFirstObjectByType<PixelGameUI>();
        if(!ui || !ui.menu || !ui.EnsureAchievementTable()) return false;
        var panel=ui.Get("AchievementsPanel");
        bool open=panel && panel.gameObject.activeInHierarchy;
        ui.RefreshAchievementCards(open && !ui.achievementWasOpen);
        ui.achievementWasOpen=open;
        return true;
    }

    public static bool RequestAchievementReset(System.Action confirm)
    {
        var ui=FindFirstObjectByType<PixelGameUI>();
        return ui && ui.OpenAchievementResetModal(confirm);
    }

    public static void DismissAchievementReset()
    {
        var ui=FindFirstObjectByType<PixelGameUI>();
        if(ui)
        {
            ui.CloseAchievementResetModal();
            ui.achievementWasOpen=false;
        }
    }

    private static string AchievementText(string key,string tr,string en)
    {
        var language=LanguageManager.Instance;
        if(language)
        {
            string value=language.GetText(key);
            if(value!=key && !string.IsNullOrEmpty(value)) return value;
        }
        return GameSettings.SelectedLanguage==Language.English ? en : tr;
    }

    private void CreateAchievementTable()
    {
        var panel=Get("AchievementsPanel");
        var title=Get("AchievementsTitleText");
        if(!panel || !title) return;
        Graphic source=title.GetComponent<TMP_Text>();
        if(!source) source=title.GetComponent<Text>();
        if(!source) return;
        achievementHeaderIcon=CreateHudImage(panel,"PixelAchievementHeaderIcon");
        achievementHeaderIcon.sprite=PixelUiSkin.HudIcon(2);
        achievementHeaderIcon.preserveAspect=true;
        achievementDivider=CreateHudImage(panel,"PixelAchievementDivider");
        achievementProgress=CreateDifficultyLabel(panel,source,"PixelAchievementProgress",24,true);
        achievementTrack=CreateHudImage(panel,"PixelAchievementTrack");
        achievementFill=CreateHudImage(achievementTrack.transform,"Fill");
        for(int i=0;i<3;i++)
        {
            int filter=i;
            achievementFilters[i]=CreateScoreModalButton(panel,source,"PixelAchievementFilter"+i,out achievementFilterLabels[i]);
            achievementFilters[i].onClick.AddListener(()=>SetAchievementFilter(filter));
        }
        achievementHideDetailsButton=CreateScoreModalButton(panel,source,"PixelAchievementHideDetails",out achievementHideDetailsLabel);
        achievementHideDetailsButton.onClick.AddListener(ToggleAchievementDetails);
        // Use a dedicated scroll view so the original scene content and references stay intact.
        var scrollImage=CreateHudImage(panel,"PixelAchievementScroll");
        scrollImage.raycastTarget=true;
        scrollImage.color=Color.clear;
        achievementScroll=scrollImage.gameObject.AddComponent<ScrollRect>();
        achievementScroll.horizontal=false;
        achievementScroll.vertical=true;
        achievementScroll.movementType=ScrollRect.MovementType.Clamped;
        achievementScroll.scrollSensitivity=35f;
        var viewport=CreateHudImage(scrollImage.transform,"Viewport");
        viewport.color=Color.clear;
        viewport.raycastTarget=true;
        viewport.gameObject.AddComponent<RectMask2D>();
        achievementContent=new GameObject("Content",typeof(RectTransform)).GetComponent<RectTransform>();
        achievementContent.SetParent(viewport.transform,false);
        achievementContent.anchorMin=new Vector2(0,1);
        achievementContent.anchorMax=new Vector2(1,1);
        achievementContent.pivot=new Vector2(.5f,1);
        achievementContent.anchoredPosition=Vector2.zero;
        achievementContent.sizeDelta=new Vector2(0,0);
        achievementScroll.viewport=viewport.rectTransform;
        achievementScroll.content=achievementContent;
        Stretch(viewport.rectTransform,Vector2.zero,Vector2.one);
        viewport.rectTransform.offsetMax=new Vector2(-26,0);

        achievementScrollbarTrack=CreateHudImage(scrollImage.transform,"Scrollbar");
        achievementScrollbarTrack.raycastTarget=true;
        achievementScrollbar=achievementScrollbarTrack.gameObject.AddComponent<Scrollbar>();
        var slidingArea=new GameObject("Sliding Area",typeof(RectTransform)).GetComponent<RectTransform>();
        slidingArea.SetParent(achievementScrollbarTrack.transform,false);
        Stretch(slidingArea,Vector2.zero,Vector2.one);
        slidingArea.offsetMin=new Vector2(3,3);
        slidingArea.offsetMax=new Vector2(-3,-3);
        achievementScrollbarHandle=CreateHudImage(slidingArea,"Handle");
        achievementScrollbarHandle.raycastTarget=true;
        Stretch(achievementScrollbarHandle.rectTransform,Vector2.zero,Vector2.one);
        achievementScrollbar.targetGraphic=achievementScrollbarHandle;
        achievementScrollbar.handleRect=achievementScrollbarHandle.rectTransform;
        achievementScrollbar.direction=Scrollbar.Direction.BottomToTop;
        achievementScrollbar.navigation=new Navigation { mode=Navigation.Mode.None };
        achievementScroll.verticalScrollbar=achievementScrollbar;
        achievementScroll.verticalScrollbarVisibility=ScrollRect.ScrollbarVisibility.Permanent;

        foreach(string key in AchievementManager.AllAchievements)
        {
            var row=CreateHudImage(achievementContent,"PixelAchievementCard_"+key);
            var view=new AchievementView
            {
                Key=key,
                Background=row,
                Badge=CreateHudImage(row.transform,"Badge"),
                Title=CreateDifficultyLabel(row.rectTransform,source,"Name",24,true),
                Description=CreateDifficultyLabel(row.rectTransform,source,"Description",19,false),
                Status=CreateDifficultyLabel(row.rectTransform,source,"Status",17,true),
                UnlockDate=CreateDifficultyLabel(row.rectTransform,source,"UnlockDate",17,false)
            };
            view.Icon=CreateHudImage(view.Badge.transform,"Icon");
            view.Icon.sprite=PixelUiSkin.AchievementIcon(key);
            view.Icon.preserveAspect=true;
            achievementViews.Add(view);
        }
        achievementEmpty=CreateDifficultyLabel(achievementContent,source,"EmptyFilter",26,true);
        var oldScroll=Get("AchievementsScrollView");
        if(oldScroll) oldScroll.gameObject.SetActive(false);
        achievementOriginalReset=Get("ResetAchievementsButton") ? Get("ResetAchievementsButton").GetComponent<Button>() : null;

        achievementResetBackdrop=CreateHudImage(panel,"PixelAchievementResetBackdrop",true);
        achievementResetBackdrop.raycastTarget=true;
        Stretch(achievementResetBackdrop.rectTransform,Vector2.zero,Vector2.one);
        achievementResetBox=CreateHudImage(achievementResetBackdrop.transform,"PixelAchievementResetDialog");
        achievementResetBox.raycastTarget=true;
        achievementResetTitle=CreateDifficultyLabel(achievementResetBox.rectTransform,source,"ResetTitle",34,true);
        achievementResetMessage=CreateDifficultyLabel(achievementResetBox.rectTransform,source,"ResetMessage",24,false);
        achievementCancelButton=CreateScoreModalButton(achievementResetBox.rectTransform,source,"PixelAchievementCancel",out achievementCancelLabel);
        achievementConfirmButton=CreateScoreModalButton(achievementResetBox.rectTransform,source,"PixelAchievementConfirm",out achievementConfirmLabel);
        achievementCancelButton.onClick.AddListener(CloseAchievementResetModal);
        achievementConfirmButton.onClick.AddListener(ConfirmAchievementResetModal);
        achievementCancelButton.navigation=new Navigation {mode=Navigation.Mode.Explicit,selectOnRight=achievementConfirmButton};
        achievementConfirmButton.navigation=new Navigation {mode=Navigation.Mode.Explicit,selectOnLeft=achievementCancelButton};
        achievementsReady=true;
    }

    private void LayoutAchievementTable(bool refreshCards=true)
    {
        if(!achievementsReady) return;
        Place("AchievementsPanel",0,0,1120,640);
        Place("AchievementsTitleText",24,278,620,52);
        Place(achievementHeaderIcon.rectTransform,-190,278,42,42);
        Place(achievementDivider.rectTransform,0,244,1020,3);
        Place(achievementProgress.rectTransform,0,219,1010,34);
        Place(achievementTrack.rectTransform,0,190,1010,16);
        for(int i=0;i<3;i++) Place(achievementFilters[i].GetComponent<RectTransform>(),-405+i*210,151,200,44);
        Place(achievementHideDetailsButton.GetComponent<RectTransform>(),318,151,374,44);
        Place(achievementScroll.GetComponent<RectTransform>(),0,-36,1020,314);
        Place(achievementScrollbarTrack.rectTransform,498,0,20,314);
        Place("ResetAchievementsButton",-252,-273,484,64);
        Place("AchievementsBackButton",252,-273,484,64);
        Stretch(achievementResetBackdrop.rectTransform,Vector2.zero,Vector2.one);
        Place(achievementResetBox.rectTransform,0,0,820,320);
        Place(achievementResetTitle.rectTransform,0,100,750,54);
        Place(achievementResetMessage.rectTransform,0,18,730,92);
        Place(achievementCancelButton.GetComponent<RectTransform>(),-185,-100,330,64);
        Place(achievementConfirmButton.GetComponent<RectTransform>(),185,-100,330,64);
        achievementResetBackdrop.transform.SetAsLastSibling();
        if(refreshCards) RefreshAchievementCards(false);
    }

    private void SetAchievementFilter(int filter)
    {
        if(!achievementsReady || achievementResetBackdrop.gameObject.activeSelf) return;
        achievementFilter=filter;
        RefreshAchievementCards(true);
    }

    private void ToggleAchievementDetails()
    {
        if(!achievementsReady || achievementResetBackdrop.gameObject.activeSelf) return;
        GameSettings.SetHideLockedAchievementDescriptions(!GameSettings.HideLockedAchievementDescriptions);
        RefreshAchievementCards(false);
    }

    private void RefreshAchievementCards(bool scrollTop)
    {
        if(!achievementsReady) return;
        bool dark=GameSettings.SelectedVisualTheme==VisualTheme.Dark;
        Color normal=dark ? new Color32(249,243,255,255) : PixelUiSkin.Ink;
        Color muted=dark ? new Color32(215,204,232,255) : new Color32(82,67,112,255);
        Color lockedText=dark ? new Color32(192,180,210,255) : new Color32(91,81,111,255);
        Color green=dark ? new Color32(139,211,155,255) : new Color32(35,112,56,255);
        int unlockedCount=0, visible=0;
        float oldPosition=achievementScroll.verticalNormalizedPosition;
        foreach(var view in achievementViews)
        {
            bool unlocked=AchievementManager.HasAchievement(view.Key);
            if(unlocked) unlockedCount++;
            bool show=achievementFilter==0 || (achievementFilter==1 && unlocked) || (achievementFilter==2 && !unlocked);
            view.Background.gameObject.SetActive(show);
            if(show)
            {
                // Top-centered fixed-size cards, two columns with a 12px gap.
                var rect=view.Background.rectTransform;
                rect.anchorMin=rect.anchorMax=new Vector2(.5f,1);
                rect.pivot=new Vector2(.5f,1);
                rect.sizeDelta=new Vector2(482,156);
                rect.anchoredPosition=new Vector2(visible%2==0?-247:247,-6-(visible/2)*166);
                rect.localScale=Vector3.one;
                visible++;
            }
            Place(view.Badge.rectTransform,-188,0,82,82);
            Place(view.Icon.rectTransform,0,0,56,56);
            Place(view.Title.rectTransform,48,51,352,36);
            Place(view.Description.rectTransform,48,8,352,48);
            Place(view.Status.rectTransform,48,unlocked?-32:-48,352,24);
            Place(view.UnlockDate.rectTransform,48,-58,352,24);
            view.UnlockDate.gameObject.SetActive(unlocked);
            Color cardColor=unlocked
                ? (dark ? new Color32(51,37,87,255) : new Color32(247,237,255,255))
                : (dark ? new Color32(62,52,80,255) : new Color32(218,210,231,255));
            Color badgeColor=unlocked
                ? (dark ? new Color32(112,81,40,255) : new Color32(255,225,151,255))
                : (dark ? new Color32(83,74,99,255) : new Color32(193,184,209,255));
            PixelUiSkin.Panel(view.Background,cardColor);
            PixelUiSkin.Panel(view.Badge,badgeColor);
            var iconMask=PixelUiSkin.AchievementIcon(view.Key);
            if(unlocked) PixelUiSkin.GoldIcon(view.Icon,iconMask,dark);
            else
            {
                view.Icon.sprite=iconMask;
                view.Icon.color=lockedText;
            }
            SetScoreLabel(view.Title,AchievementManager.GetAchievementName(view.Key),unlocked ? normal : lockedText);
            SetScoreLabel(view.Description,AchievementManager.GetVisibleDescription(view.Key),unlocked ? muted : lockedText);
            SetScoreLabel(view.Status,unlocked ? AchievementText("common.opened","AÇILDI","UNLOCKED") : AchievementText("common.locked","KİLİTLİ","LOCKED"),unlocked ? green : lockedText);
            AlignScoreLabel(view.Title,false);
            AlignScoreLabel(view.Description,false);
            AlignScoreLabel(view.Status,false);
            SetScoreLabel(view.UnlockDate,AchievementManager.GetUnlockDateLabel(view.Key),muted);
            AlignScoreLabel(view.UnlockDate,false);
        }
        int total=achievementViews.Count;
        float ratio=total>0 ? (float)unlockedCount/total : 0f;
        int percent=Mathf.RoundToInt(ratio*100);
        SetScoreLabel(achievementProgress,AchievementText("achievements.progress","Tamamlanan başarımlar","Achievements unlocked")+$"  {unlockedCount}/{total}  (%{percent})",normal);
        if(GameSettings.SelectedLanguage==Language.English)
            SetScoreLabel(achievementProgress,AchievementText("achievements.progress","Tamamlanan başarımlar","Achievements unlocked")+$"  {unlockedCount}/{total}  ({percent}%)",normal);
        var fill=achievementFill.rectTransform;
        fill.anchorMin=new Vector2(0,0);
        fill.anchorMax=new Vector2(0,1);
        fill.pivot=new Vector2(0,.5f);
        fill.offsetMin=new Vector2(4,4);
        // Stable inner width, including the zero and very small fill cases.
        fill.offsetMax=new Vector2(4+Mathf.Max(0,achievementTrack.rectTransform.rect.width-8)*ratio,-4);
        achievementFill.enabled=ratio>0;
        string[] filters={AchievementText("achievements.filter_all","Tümü","All"),AchievementText("achievements.filter_unlocked","Açılanlar","Unlocked"),AchievementText("achievements.filter_locked","Kilitliler","Locked")};
        for(int i=0;i<3;i++)
        {
            PixelUiSkin.Button(achievementFilters[i],i==achievementFilter ? PixelUiSkin.Gold : PixelUiSkin.Lavender);
            SetScoreLabel(achievementFilterLabels[i],filters[i],PixelUiSkin.Ink);
        }
        bool hidden=GameSettings.HideLockedAchievementDescriptions;
        PixelUiSkin.Button(achievementHideDetailsButton,hidden ? PixelUiSkin.Gold : PixelUiSkin.Lavender);
        SetScoreLabel(achievementHideDetailsLabel,hidden
            ? AchievementText("achievements.details_hidden","Kilitli açıklamalar: Gizli","Locked details: Hidden")
            : AchievementText("achievements.details_visible","Kilitli açıklamalar: Görünür","Locked details: Visible"),PixelUiSkin.Ink);
        achievementEmpty.gameObject.SetActive(visible==0);
        SetScoreLabel(achievementEmpty,AchievementText("achievements.empty","Bu filtrede başarım bulunmuyor.","No achievements in this filter."),muted);
        Place(achievementEmpty.rectTransform,0,0,920,70);
        float contentHeight=Mathf.Max(314,Mathf.CeilToInt(visible/2f)*166+12);
        achievementContent.sizeDelta=new Vector2(0,contentHeight);
        // Force layout only when visible, then restore the previous scroll or go to top.
        if(achievementScroll.gameObject.activeInHierarchy)
        {
            achievementScroll.StopMovement();
            Canvas.ForceUpdateCanvases();
            achievementScroll.verticalNormalizedPosition=scrollTop ? 1f : Mathf.Clamp01(oldPosition);
        }
        else achievementContent.anchoredPosition=Vector2.zero;
        SetScoreLabel(achievementResetTitle,AchievementText("achievements.reset_title","Başarımlar sıfırlansın mı?","Reset achievements?"),normal);
        SetScoreLabel(achievementResetMessage,AchievementText("achievements.reset_message","Tüm başarımlar, kazanılma tarihleri ve başarım ilerlemesi silinecek. Bu işlem geri alınamaz.","All achievements, unlock dates and achievement progress will be deleted. This cannot be undone."),normal);
        SetScoreLabel(achievementCancelLabel,AchievementText("achievements.cancel","İptal","Cancel"),PixelUiSkin.Ink);
        SetScoreLabel(achievementConfirmLabel,AchievementText("achievements.confirm","Sıfırla","Reset"),PixelUiSkin.Ink);
    }

    private void ApplyAchievementSkin(bool dark,bool refreshCards=true)
    {
        if(!achievementsReady) return;
        var title=Get("AchievementsTitleText");
        TextSize(title,38);
        if(title && title.TryGetComponent<TMP_Text>(out var tmp)) tmp.fontStyle|=FontStyles.Bold;
        if(title && title.TryGetComponent<Text>(out var legacy)) legacy.fontStyle=FontStyle.Bold;
        PixelUiSkin.GoldIcon(achievementHeaderIcon,PixelUiSkin.HudIcon(2),dark);
        achievementDivider.color=dark ? new Color32(143,122,191,160) : new Color32(111,86,163,135);
        PixelUiSkin.Panel(achievementTrack,dark ? new Color32(57,43,88,255) : new Color32(143,119,184,255));
        achievementFill.color=PixelUiSkin.Gold;
        PixelUiSkin.Panel(achievementScrollbarTrack,dark ? new Color32(57,43,88,255) : new Color32(143,119,184,255));
        PixelUiSkin.Panel(achievementScrollbarHandle,PixelUiSkin.Lavender);
        achievementResetBackdrop.color=new Color32(16,11,36,225);
        PixelUiSkin.Panel(achievementResetBox,dark ? new Color32(76,58,116,255) : new Color32(215,197,241,255));
        if(achievementOriginalReset) PixelUiSkin.Button(achievementOriginalReset,DifficultyColors[3]);
        PixelUiSkin.Button(achievementCancelButton,PixelUiSkin.Lavender);
        PixelUiSkin.Button(achievementConfirmButton,DifficultyColors[3]);
        if(refreshCards) RefreshAchievementCards(false);
    }

    private bool OpenAchievementResetModal(System.Action confirm)
    {
        var panel=Get("AchievementsPanel");
        if(!achievementsReady || !panel || !panel.gameObject.activeInHierarchy || confirm==null) return false;
        if(achievementResetBackdrop.gameObject.activeSelf) return true;
        pendingAchievementReset=confirm;
        achievementSavedButtons.Clear();
        foreach(var b in panel.GetComponentsInChildren<Button>(true))
        {
            if(b==achievementCancelButton || b==achievementConfirmButton) continue;
            achievementSavedButtons[b]=b.interactable;
            b.interactable=false;
        }
        achievementScrollWasEnabled=achievementScroll.enabled;
        achievementScroll.StopMovement();
        achievementScroll.enabled=false;
        achievementScrollbarWasInteractable=achievementScrollbar.interactable;
        achievementScrollbar.interactable=false;
        achievementResetBackdrop.transform.SetAsLastSibling();
        ShowB5Panel(achievementResetBackdrop.gameObject);
        var events=UnityEngine.EventSystems.EventSystem.current;
        if(events) events.SetSelectedGameObject(achievementCancelButton.gameObject);
        return true;
    }

    private void CloseAchievementResetModal()
    {
        pendingAchievementReset=null;
        if(!achievementResetBackdrop || !achievementResetBackdrop.gameObject.activeSelf) return;
        achievementResetBackdrop.gameObject.SetActive(false);
        foreach(var pair in achievementSavedButtons)
            if(pair.Key) pair.Key.interactable=pair.Value;
        achievementSavedButtons.Clear();
        achievementScroll.enabled=achievementScrollWasEnabled;
        achievementScrollbar.interactable=achievementScrollbarWasInteractable;
        var events=UnityEngine.EventSystems.EventSystem.current;
        if(events && achievementOriginalReset && achievementOriginalReset.gameObject.activeInHierarchy)
            events.SetSelectedGameObject(achievementOriginalReset.gameObject);
    }

    private void ConfirmAchievementResetModal()
    {
        var action=pendingAchievementReset;
        var panel=Get("AchievementsPanel");
        bool valid=achievementResetBackdrop && achievementResetBackdrop.gameObject.activeInHierarchy && panel && panel.gameObject.activeInHierarchy;
        CloseAchievementResetModal();
        if(valid) action?.Invoke();
    }

    private void CreateDifficultyCards()
    {
        var panel=Get("DifficultyPanel");
        if(!panel) return;

        var divider=new GameObject("PixelDifficultyTitleDivider",typeof(RectTransform),typeof(Image)).GetComponent<Image>();
        divider.transform.SetParent(panel,false);
        divider.raycastTarget=false;
        elements.Add("PixelDifficultyTitleDivider",divider.rectTransform);

        for(int i=0;i<DifficultyButtons.Length;i++)
        {
            var buttonRect=Get(DifficultyButtons[i]);
            if(!buttonRect || !buttonRect.GetComponent<Button>()) continue;

            // Reuse the existing label's font. Keep all original objects,
            // localization components and Button.onClick listeners intact.
            var tmpLabels=buttonRect.GetComponentsInChildren<TMP_Text>(true);
            var legacyLabels=buttonRect.GetComponentsInChildren<Text>(true);
            Graphic source=null;
            foreach(var label in tmpLabels)
                if(label.enabled && label.gameObject.activeSelf) { source=label; break; }
            if(!source)
                foreach(var label in legacyLabels)
                    if(label.enabled && label.gameObject.activeSelf) { source=label; break; }
            if(!source && tmpLabels.Length>0) source=tmpLabels[0];
            if(!source && legacyLabels.Length>0) source=legacyLabels[0];
            if(!source) continue; // Leave the original button usable if its label is missing.

            var content=new GameObject("PixelDifficultyContent",typeof(RectTransform)).GetComponent<RectTransform>();
            content.SetParent(buttonRect,false);
            Stretch(content,Vector2.zero,Vector2.one);

            var icon=new GameObject("CardGridIcon",typeof(RectTransform),typeof(Image)).GetComponent<Image>();
            icon.transform.SetParent(content,false);
            icon.sprite=PixelUiSkin.DifficultyGrid(DifficultyRows[i],DifficultyColumns[i]);
            icon.preserveAspect=true;
            icon.raycastTarget=false;
            Place(icon.rectTransform,-151,0,138,138);

            var view=new DifficultyCardView
            {
                Title=CreateDifficultyLabel(content,source,"LevelName",32,true),
                Details=CreateDifficultyLabel(content,source,"CardCount",22,false),
                Limits=CreateDifficultyLabel(content,source,"GameLimits",20,false)
            };
            difficultyCards[i]=view;

            // Hide only the old visual labels; their GameObjects and
            // serialized LocalizedText references are not removed.
            foreach(var label in tmpLabels) label.enabled=false;
            foreach(var label in legacyLabels) label.enabled=false;
        }
    }

    private static Graphic CreateDifficultyLabel(RectTransform parent,Graphic source,string objectName,int size,bool bold)
    {
        var go=new GameObject(objectName,typeof(RectTransform));
        go.transform.SetParent(parent,false);

        if(source is TMP_Text sourceTMP)
        {
            var label=go.AddComponent<TextMeshProUGUI>();
            label.font=sourceTMP.font;
            if(sourceTMP.fontSharedMaterial) label.fontSharedMaterial=sourceTMP.fontSharedMaterial;
            label.enableAutoSizing=true;
            label.fontSizeMin=14;
            label.fontSizeMax=size;
            label.fontSize=size;
            label.fontStyle=bold ? FontStyles.Bold : FontStyles.Normal;
            label.alignment=TextAlignmentOptions.Center;
            label.color=PixelUiSkin.Ink;
            label.raycastTarget=false;
            PixelUiSkin.SetFont(label, GeneratedTextWeight(objectName,bold));
            return label;
        }

        var sourceLegacy=source as Text;
        var legacy=go.AddComponent<Text>();
        if(sourceLegacy) legacy.font=sourceLegacy.font;
        legacy.fontSize=size;
        legacy.resizeTextForBestFit=true;
        legacy.resizeTextMinSize=14;
        legacy.resizeTextMaxSize=size;
        legacy.fontStyle=bold ? FontStyle.Bold : FontStyle.Normal;
        legacy.alignment=TextAnchor.MiddleCenter;
        legacy.color=PixelUiSkin.Ink;
        legacy.raycastTarget=false;
        PixelUiSkin.SetFont(legacy, GeneratedTextWeight(objectName,bold));
        return legacy;
    }

    private static void SetDifficultyLabel(Graphic label,string text)
    {
        if(!label) return;
        label.color=PixelUiSkin.Ink;
        if(label is TMP_Text tmp) tmp.text=text;
        else if(label is Text legacy) legacy.text=text;
    }

    private void LayoutDifficulty()
    {
        // Fixed design coordinates; ApplyMenuProfile fits the whole dialog
        // into the current desktop or phone safe area.
        Place("DifficultyPanel",0,0,1040,600);
        Place("DifficultyTitleText",0,263,900,46);
        if(difficultyModeLabel) Place(difficultyModeLabel.rectTransform,0,225,940,28);
        Place("PixelDifficultyTitleDivider",0,205,940,3);
        for(int i=0;i<DifficultyButtons.Length;i++)
            Place(DifficultyButtons[i],i%2==0?-245:245,104-i/2*186,470,170);
        Place("BackButton",0,-241,350,64);
        RefreshDifficultyCards();
    }

    private void RefreshDifficultyCards()
    {
        if(!menu) return;
        lastDifficultyMode=GameSettings.SelectedGameMode;
        bool english=GameSettings.SelectedLanguage==Language.English;
        // The available sources confirm these limits for single-player.
        // Do not advertise them for other modes without checking their rules.
        bool showLimits=GameSettings.SelectedGameMode==GameMode.SinglePlayer;
        if(difficultyModeLabel)
            difficultyModeLabel.text=A2Text("difficulty.selected_mode")+": "+A2ModeName(GameSettings.SelectedGameMode);

        for(int i=0;i<difficultyCards.Length;i++)
        {
            var view=difficultyCards[i];
            if(view==null) continue;

            int rows=DifficultyRows[i], columns=DifficultyColumns[i];
            string title=english ? DifficultyNamesEn[i] : DifficultyNamesTr[i];
            if(GameSettings.HasLastPlayedGame && GameSettings.LastPlayedMode==GameSettings.SelectedGameMode && GameSettings.LastPlayedDifficultyIndex==i)
                title+=" · "+A2Text("difficulty.last_played");
            SetDifficultyLabel(view.Title,title);
            SetDifficultyLabel(view.Details,english
                ? $"{rows*columns} Cards · {rows}×{columns}"
                : $"{rows*columns} Kart · {rows}×{columns}");
            SetDifficultyLabel(view.Limits,english
                ? $"{DifficultyTimes[i]} s · {DifficultyMoves[i]} Moves\n{A2HintCounts[i]} Hints"
                : $"{DifficultyTimes[i]} sn · {DifficultyMoves[i]} Hamle\n{A2HintCounts[i]} İpucu");

            view.Limits.gameObject.SetActive(showLimits);
            Place(view.Title.rectTransform,66,showLimits ? 48 : 23,292,40);
            Place(view.Details.rectTransform,66,showLimits ? 12 : -20,292,30);
            Place(view.Limits.rectTransform,66,-35,292,56);
        }
    }

    private static string A2Text(string key) => TooltipManager.Translate(key);

    private static string A2ModeName(GameMode mode)
    {
        int index=(int)mode;
        return A2Text(A2ModeKeys[index>=0 && index<3 ? index : 0]);
    }

    private void CreateA2Menu()
    {
        var panel=Get("MainButtonsPanel");
        var manager=FindFirstObjectByType<MenuManager>();
        if(!panel || !manager || quickPlayButton) return;
        for(int i=0;i<3;i++)
        {
            var rect=Get(A2ModeNames[i]);
            if(!rect || !rect.TryGetComponent<Button>(out var button)) continue;
            a2ModeButtons[i]=button;
            foreach(var label in rect.GetComponentsInChildren<TMP_Text>(true)) label.enabled=false;
            foreach(var label in rect.GetComponentsInChildren<Text>(true)) label.enabled=false;
            a2ModeTitles[i]=CreateFpsText(rect,"A2ModeTitle",28,TextAlignmentOptions.Center);
            a2ModeDescriptions[i]=CreateFpsText(rect,"A2ModeDescription",22,TextAlignmentOptions.Center);
        }
        var quickImage=CreateHudImage(panel,"PixelQuickPlay");
        quickImage.raycastTarget=true;
        quickPlayButton=quickImage.gameObject.AddComponent<Button>();
        quickPlayButton.targetGraphic=quickImage;
        quickPlayButton.onClick.AddListener(manager.StartQuickGame);
        quickPlayTitle=CreateFpsText(quickImage.transform,"A2QuickTitle",32,TextAlignmentOptions.Center);
        quickPlaySummary=CreateFpsText(quickImage.transform,"A2QuickSummary",21,TextAlignmentOptions.Center);

        var howImage=CreateHudImage(panel,"PixelHowToPlay");
        howImage.raycastTarget=true;
        howToPlayButton=howImage.gameObject.AddComponent<Button>();
        howToPlayButton.targetGraphic=howImage;
        howToPlayLabel=CreateFpsText(howImage.transform,"Label",28,TextAlignmentOptions.Center);
        howToPlayButton.onClick.AddListener(OpenA2Help);

        var difficulty=Get("DifficultyPanel");
        if(difficulty) difficultyModeLabel=CreateFpsText(difficulty,"A2DifficultyMode",23,TextAlignmentOptions.Center);

        helpPanel=CreateHudImage(safeRoot,"PixelHowToPlayPanel",true);
        helpPanel.raycastTarget=true;
        elements.Add("PixelHowToPlayPanel",helpPanel.rectTransform);
        helpTitle=CreateFpsText(helpPanel.transform,"A2HelpTitle",40,TextAlignmentOptions.Center);
        for(int i=0;i<4;i++)
        {
            helpSections[i]=CreateHudImage(helpPanel.transform,"A2HelpSection"+i);
            helpHeadings[i]=CreateFpsText(helpSections[i].transform,"A2HelpHeading",27,TextAlignmentOptions.Center);
            helpBodies[i]=CreateFpsText(helpSections[i].transform,"A2HelpBody",24,TextAlignmentOptions.Center);
        }
        helpFooter=CreateFpsText(helpPanel.transform,"A2HelpFooter",21,TextAlignmentOptions.Center);
        a4HelpShortcuts=CreateFpsText(helpPanel.transform,"A4HelpShortcuts",21,TextAlignmentOptions.Center);
        var back=CreateHudImage(helpPanel.transform,"PixelHelpBack");
        back.raycastTarget=true;
        helpBackButton=back.gameObject.AddComponent<Button>();
        helpBackButton.targetGraphic=back;
        helpBackLabel=CreateFpsText(back.transform,"Label",28,TextAlignmentOptions.Center);
        helpBackButton.onClick.AddListener(CloseA2Help);
    }

    private void LayoutA2Menu()
    {
        Place("MainButtonsPanel",0,-88,1040,428);
        Place(quickPlayButton.transform as RectTransform,0,158,980,82);
        Place(quickPlayTitle.rectTransform,0,17,940,36);
        Place(quickPlaySummary.rectTransform,0,-15,940,28);
        string[] names={"SinglePlayerButton","TwoPlayerButton","BotButton","PixelHowToPlay","ScoresButton","AchievementsButton"};
        for(int i=0;i<names.Length;i++)
        {
            float x=i%2==0?-249:249, y=75-i/2*79;
            if(i==3) Place(howToPlayButton.transform as RectTransform,x,y,482,68);
            else Place(names[i],x,y,482,68);
        }
        for(int i=0;i<3;i++)
        {
            if(a2ModeTitles[i]) Place(a2ModeTitles[i].rectTransform,0,14,450,30);
            if(a2ModeDescriptions[i]) Place(a2ModeDescriptions[i].rectTransform,0,-13,450,26);
        }
        Place("ExitButton",0,-162,980,54);
        if(!helpPanel) return;
        Place(helpPanel.rectTransform,0,0,1080,680);
        Place(helpTitle.rectTransform,0,294,1000,58);
        for(int i=0;i<4;i++)
        {
            Place(helpSections[i].rectTransform,i%2==0?-255:255,161-i/2*173,490,165);
            Place(helpHeadings[i].rectTransform,0,55,458,32);
            Place(helpBodies[i].rectTransform,0,-19,454,106);
        }
        Place(helpFooter.rectTransform,0,-130,1000,58);
        Place(a4HelpShortcuts.rectTransform,0,-197,1000,65);
        Place(helpBackButton.transform as RectTransform,0,-277,400,58);
    }

    private void OpenA2Help()
    {
        var panel=Get("MainButtonsPanel");
        if(!helpPanel || !panel || !panel.gameObject.activeInHierarchy) return;
        panel.gameObject.SetActive(false);
        var settings=Get("SettingsButtonTopRight");
        if(settings) settings.gameObject.SetActive(false);
        helpPanel.transform.SetAsLastSibling();
        ShowB5Panel(helpPanel.gameObject);
        SyncSettingsModal();
        var events=UnityEngine.EventSystems.EventSystem.current;
        if(events) events.SetSelectedGameObject(helpBackButton.gameObject);
    }

    private void CloseA2Help()
    {
        if(!helpPanel || !helpPanel.gameObject.activeSelf) return;
        if (TryCloseB5Panel(helpPanel.gameObject, CloseA2HelpNow)) return;
        CloseA2HelpNow();
    }

    private void CloseA2HelpNow()
    {
        if(!helpPanel || !helpPanel.gameObject.activeSelf) return;
        helpPanel.gameObject.SetActive(false);
        var panel=Get("MainButtonsPanel");
        if(panel) ShowB5Panel(panel.gameObject);
        var settings=Get("SettingsButtonTopRight");
        if(settings) settings.gameObject.SetActive(true);
        SyncSettingsModal();
        var events=UnityEngine.EventSystems.EventSystem.current;
        if(events && howToPlayButton) events.SetSelectedGameObject(howToPlayButton.gameObject);
    }

    private void ApplyA2Skin(bool dark)
    {
        if(!menu || !quickPlayButton) return;
        int level=GameSettings.LastPlayedDifficultyIndex;
        quickPlayTitle.text=A2Text("main.quick_play");
        quickPlaySummary.text=A2Text(GameSettings.HasLastPlayedGame ? "main.last_game" : "main.default_game")+": "+
            A2ModeName(GameSettings.LastPlayedMode)+" · "+A2Text(A2DifficultyKeys[level])+ $" ({DifficultyRows[level]}×{DifficultyColumns[level]})";
        quickPlayTitle.color=quickPlaySummary.color=PixelUiSkin.Ink;
        howToPlayLabel.text=A2Text("main.how_to_play");
        howToPlayLabel.color=PixelUiSkin.Ink;
        for(int i=0;i<3;i++)
        {
            if(!a2ModeTitles[i]) continue;
            a2ModeTitles[i].text=A2Text(A2ModeKeys[i]);
            a2ModeDescriptions[i].text=A2Text(A2ModeDescKeys[i]);
            a2ModeTitles[i].color=a2ModeDescriptions[i].color=PixelUiSkin.Ink;
        }
        if(!helpPanel) return;
        Color normal=dark ? new Color32(249,243,255,255) : PixelUiSkin.Ink;
        Color accent=dark ? PixelUiSkin.Gold : (Color)new Color32(92,52,132,255);
        PixelUiSkin.Panel(helpPanel,dark ? new Color32(76,58,116,255) : new Color32(215,197,241,255));
        helpTitle.text=A2Text("main.how_to_play");
        helpTitle.color=normal;
        string[] headings={"help.basic_title","main.single_player","main.two_player","main.bot"};
        string[] bodies={"help.basic_body","help.solo_body","help.two_body","help.bot_body"};
        for(int i=0;i<4;i++)
        {
            PixelUiSkin.Panel(helpSections[i],dark ? new Color32(51,37,87,255) : new Color32(244,234,255,255));
            helpHeadings[i].text=A2Text(headings[i]);
            helpHeadings[i].color=accent;
            helpBodies[i].text=A2Text(bodies[i]);
            helpBodies[i].enableAutoSizing=true;
            helpBodies[i].fontSizeMin=16;
            helpBodies[i].fontSizeMax=24;
            helpBodies[i].overflowMode=TextOverflowModes.Truncate;
            helpBodies[i].alignment=TextAlignmentOptions.Center;
            helpBodies[i].color=normal;
        }
        helpFooter.text=A2Text("help.levels");
        helpFooter.color=normal;
        a4HelpShortcuts.text=A2Text("help.shortcuts");
        a4HelpShortcuts.color=normal;
        helpBackLabel.text=A2Text("difficulty.back");
        helpBackLabel.color=PixelUiSkin.Ink;
    }

    private void LayoutSettings(float width,float height)
    {
        Place("SettingsPopupPanel",0,0,1120,704);
        Place("SettingsTitleText",0,307,600,48);
        Place("PixelSettingsTitleDivider",0,274,1040,3);

        bool phone=PhoneLayout;

        // Keep all settings on one page: two upper and three lower groups.
        for(int i=0;i<settingsGroups.Length;i++)
        {
            float x=i<2 ? (i==0 ? -267 : 267) : (i-3)*352;
            float y=i<2 ? 116 : -160;
            float h=i<2 ? 294 : 232;
            float w=i<2 ? 516 : 336;

            if(settingsGroups[i])
                Place(settingsGroups[i].rectTransform,x,y,w,h);

            if(settingsHeadings[i])
                Place(settingsHeadings[i].rectTransform,x,y+h/2-23,w-16,36);
        }

        // Appearance and language.
        Place("LanguageTitleText",-421,181,152,36);
        Place("TurkishLanguageButton",-258,181,146,46);
        Place("EnglishLanguageButton",-100,181,146,46);

        Place("CardThemeTitleText",-267,137,460,32);

        string[] themes={
            "ShapesThemeButton",
            "AnimalsThemeButton",
            "FruitsThemeButton",
            "EmojisThemeButton"
        };

        for(int i=0;i<4;i++)
            Place(themes[i],
                -267+(i%2==0?-119:119),
                96-i/2*52,216,44);

        Place("VisualThemeTitleText",-421,-6,152,36);
        Place("LightThemeButton",-258,-6,146,42);
        Place("DarkThemeButton",-100,-6,146,42);

        // Audio: identical label, slider and value columns.
        if(masterLabel)
            Place(masterLabel.rectTransform,108,181,160,36);

        if(masterSlider)
            Place(masterSlider.transform as RectTransform,
                312,181,218,36);

        if(masterValue)
            Place(masterValue.rectTransform,470,181,64,36);

        Place("MusicVolumeLabelText",108,123,160,36);
        Place("MusicVolumeSlider",312,123,218,36);
        Place("MusicVolumeValueText",470,123,64,36);

        Place("SfxVolumeLabelText",108,65,160,36);
        Place("SfxVolumeSlider",312,65,218,36);
        Place("SfxVolumeValueText",470,65,64,36);

        // Normalize the geometry of all three sliders.
        Slider musicSlider=Get("MusicVolumeSlider")
            ? Get("MusicVolumeSlider").GetComponent<Slider>()
            : null;

        Slider sfxSlider=Get("SfxVolumeSlider")
            ? Get("SfxVolumeSlider").GetComponent<Slider>()
            : null;

        foreach(var slider in new[]{
            masterSlider,musicSlider,sfxSlider
        })
        {
            if(!slider) continue;

            var bg=slider.transform.Find("Background")
                as RectTransform;

            if(bg)
            {
                Stretch(bg,Vector2.zero,Vector2.one);
                bg.offsetMin=new Vector2(11,10);
                bg.offsetMax=new Vector2(-11,-10);
            }

            if(slider.fillRect)
            {
                var area=slider.fillRect.parent as RectTransform;

                if(area && area!=slider.transform)
                {
                    Stretch(area,Vector2.zero,Vector2.one);
                    area.offsetMin=new Vector2(11,10);
                    area.offsetMax=new Vector2(-11,-10);
                    slider.fillRect.offsetMin=Vector2.zero;
                    slider.fillRect.offsetMax=Vector2.zero;
                }
            }

            if(slider.handleRect)
            {
                var area=slider.handleRect.parent as RectTransform;

                if(area && area!=slider.transform)
                {
                    Stretch(area,
                        new Vector2(0,.5f),
                        new Vector2(1,.5f));

                    area.offsetMin=new Vector2(11,0);
                    area.offsetMax=new Vector2(-11,0);

                    slider.handleRect.sizeDelta=
                        new Vector2(22,32);

                    slider.handleRect.anchoredPosition=
                        Vector2.zero;
                }
            }
        }

        if(muteToggle)
            Place(muteToggle.transform as RectTransform,
                267,5,460,46);

        // Performance (left lower group).
        if(fpsLabel) Place(fpsLabel.rectTransform,-428,-108,142,42);
        if(fpsDropdown) Place(fpsDropdown.transform as RectTransform,-276,-108,146,42);
        if(showFpsToggle) Place(showFpsToggle.transform as RectTransform,-352,-154,304,44);
        if(fpsCornerLabel) Place(fpsCornerLabel.rectTransform,-428,-200,142,42);
        if(fpsCornerDropdown) Place(fpsCornerDropdown.transform as RectTransform,-276,-200,146,42);

        // Game and interface (center lower group).
        var fullscreen=Get("FullscreenToggle");
        Place(fullscreen,0,-108,304,44);
        if(fullscreen && fullscreen.gameObject.activeSelf==phone)
            fullscreen.gameObject.SetActive(!phone);
        Place("ShowCardsAtStartToggle",0,phone ? -108 : -154,304,44);
        if(tooltipsToggle) Place(tooltipsToggle.transform as RectTransform,0,phone ? -154 : -200,304,44);
        if(b7Toggles[4]) Place(b7Toggles[4].transform as RectTransform,0,phone ? -200 : -246,304,44);

        // Effects & accessibility (right lower group).
        for(int i=0;i<4;i++)
        {
            if(!b7Toggles[i]) continue;
            if(i==2) b7Toggles[i].gameObject.SetActive(GameSettings.ShowVibrationPreference);
            int row=i==3 && !GameSettings.ShowVibrationPreference ? 2 : i;
            Place(b7Toggles[i].transform as RectTransform,352,-108-row*46,304,44);
        }

        // Footer with additional bottom padding.
        if(settingsResetButton)
            Place(settingsResetButton.transform as RectTransform,
                -344,-309,320,46);

        if(settingsResetNote)
            Place(settingsResetNote.rectTransform,0,-298,330,26);

        if(settingsVersion)
            Place(settingsVersion.rectTransform,0,-324,250,22);

        Place("CloseSettingsButton",344,-309,320,46);

        var settingsPopup=Get("SettingsPopupPanel");
        if(settingsPopup) foreach(var toggle in settingsPopup.GetComponentsInChildren<Toggle>(true))
        {
            if(IsFpsDropdownItem(toggle)) continue;
            var bg=toggle.transform.Find("Background") as RectTransform;
            if(bg) {bg.anchorMin=bg.anchorMax=new Vector2(0,.5f);bg.pivot=new Vector2(0,.5f);bg.anchoredPosition=Vector2.zero;}
            PixelUiSkin.ResizeToggle(toggle,phone);
            var label=toggle.transform.Find("Label") as RectTransform;
            if(label)
            {
                Stretch(label,Vector2.zero,Vector2.one);
                label.offsetMin=new Vector2(phone ? 58f : 48f,0);
                TextSize(label,21);
                if(label.TryGetComponent<TMP_Text>(out var tmp)) tmp.alignment=TextAlignmentOptions.MidlineLeft;
                if(label.TryGetComponent<Text>(out var legacy)) legacy.alignment=TextAnchor.MiddleLeft;
            }
        }
    }

    private void LayoutGame()
    {
        // All coordinates are in the safe area's 720-reference-height space.
        // Leave a small top/bottom margin for the independent FPS overlay.
        float w=safeRoot.rect.width, h=safeRoot.rect.height;
        if(w<=0f || h<=0f) return;
        // Narrow landscape safe areas benefit from the full board width.
        // Select by usable aspect ratio rather than device brand or DPI.
        if(w/h<1.55f)
        {
            LayoutCompactMobileGame(w,h);
            return;
        }
        bool competitive=CompetitiveHud;
        const float outer=8f, verticalMargin=24f, padding=12f, gap=10f;
        float panelWidth=Mathf.Min(Mathf.Clamp(w*.28f,250f,350f),w*.42f);
        float panelHeight=Mathf.Max(1f,h-2f*verticalMargin);
        float panelX=w*.5f-outer-panelWidth*.5f;
        float innerWidth=Mathf.Max(1f,panelWidth-2f*padding);
        float boardWidth=Mathf.Max(1f,w-panelWidth-3f*outer);
        float boardX=-w*.5f+outer+boardWidth*.5f;

        if(!mobileControlPanel)
        {
            mobileControlPanel=CreateHudImage(safeRoot,"PixelMobileControlPanel");
            mobileControlPanel.transform.SetAsFirstSibling();
        }
        if(!mobileControlPanel.gameObject.activeSelf) mobileControlPanel.gameObject.SetActive(true);
        Place(mobileControlPanel.rectTransform,panelX,0,panelWidth,panelHeight);
        ApplyMobileControlPanelSkin(GameSettings.SelectedVisualTheme==VisualTheme.Dark);
        Place("Board",boardX,0,boardWidth,panelHeight);

        // Three status rows, optional timer and hint, then the existing actions.
        // Competitive modes reserve no space for the hidden timer/hint controls.
        int actionCount=competitive ? 3 : 4;
        int itemCount=3+actionCount+(competitive ? 0 : 1);
        float timerHeight=competitive ? 0f : 14f;
        a3HudSideLayout=true;
        float contextReserve=a3MatchInfo ? 52f : 0f;
        if(a3MatchInfo)
            Place(a3MatchInfo.rectTransform,panelX,panelHeight*.5f-padding-22f,innerWidth,44f);
        float unit=Mathf.Max(1f,(panelHeight-2f*padding-(itemCount-1)*gap-timerHeight-contextReserve)/(3f*1.15f+actionCount));
        float statusHeight=unit*1.15f;
        float hudHeight=3f*statusHeight+2f*gap+(competitive ? 0f : timerHeight+gap);
        float topY=panelHeight*.5f-padding-contextReserve;
        Place("TopBarPanel",panelX,topY-hudHeight*.5f,innerWidth,hudHeight);
        float y=hudHeight*.5f;
        string[] statusNames={"TimeText","MoveText","ScoreText"};
        for(int i=0;i<3;i++)
        {
            float centerY=y-statusHeight*.5f;
            if(hudPanels[i]) Place(hudPanels[i].rectTransform,0,centerY,innerWidth,statusHeight);
            float iconSize=Mathf.Min(34f,statusHeight*.48f,innerWidth*.15f);
            bool showIcon=innerWidth>=150f && statusHeight>=42f;
            float iconSpace=showIcon ? iconSize+16f : 0f;
            if(hudIcons[i])
            {
                hudIcons[i].gameObject.SetActive(showIcon);
                Place(hudIcons[i].rectTransform,-innerWidth*.5f+10f+iconSize*.5f,0,iconSize,iconSize);
            }
            var rect=hudTexts[i] ? hudTexts[i].rectTransform : Get(statusNames[i]);
            Place(rect,iconSpace*.5f,centerY,Mathf.Max(1f,innerWidth-iconSpace-16f),Mathf.Max(1f,statusHeight-10f));
            y-=statusHeight+gap;
            if(i==0 && !competitive)
            {
                if(hudTimerTrack) Place(hudTimerTrack.rectTransform,0,y-timerHeight*.5f,innerWidth,timerHeight);
                y-=timerHeight+gap;
            }
        }
        if(hudTimerTrack) hudTimerTrack.gameObject.SetActive(!competitive);

        // Keep serialized Buttons and their listeners/visibility intact.
        float actionY=topY-hudHeight-gap-unit*.5f;
        if(!competitive)
        {
            Place("HintButton",panelX,actionY,innerWidth,unit);
            actionY-=unit+gap;
        }
        Place("PauseButton",panelX,actionY,innerWidth,unit);
        actionY-=unit+gap;
        Place("RestartButton",panelX,actionY,innerWidth,unit);
        actionY-=unit+gap;
        Place("MainMenuButto",panelX,actionY,innerWidth,unit);
        LayoutLegacyGameModals(w,h);
    }

    private void LayoutCompactMobileGame(float w,float h)
    {
        // Tablet-style layout for narrow landscape mobile safe areas.
        // Keep the existing HUD, board and serialized button callbacks.
        if(mobileControlPanel) mobileControlPanel.gameObject.SetActive(false);
        bool competitive=CompetitiveHud;
        const float edge=8f, verticalMargin=24f, gap=10f;
        const float statusHeight=64f, footerHeight=54f, timerHeight=12f, timerGap=6f;
        float contentWidth=Mathf.Max(1f,w-2f*edge);
        float statusWidth=Mathf.Max(1f,(contentWidth-2f*gap)/3f);
        a3HudSideLayout=false;
        float contextReserve=a3MatchInfo ? 32f : 0f;
        if(a3MatchInfo) Place(a3MatchInfo.rectTransform,0,h*.5f-verticalMargin-14f,contentWidth,28f);
        float hudTop=h*.5f-verticalMargin-contextReserve;
        Place("TopBarPanel",0,hudTop-statusHeight*.5f,contentWidth,statusHeight);
        string[] statusNames={"TimeText","MoveText","ScoreText"};
        for(int i=0;i<3;i++)
        {
            float x=(i-1)*(statusWidth+gap);
            if(hudPanels[i]) Place(hudPanels[i].rectTransform,x,0,statusWidth,statusHeight);
            bool showIcon=statusWidth>=140f;
            float iconSize=Mathf.Min(30f,statusWidth*.16f);
            float iconSpace=showIcon ? iconSize+16f : 0f;
            if(hudIcons[i])
            {
                hudIcons[i].gameObject.SetActive(showIcon);
                Place(hudIcons[i].rectTransform,-statusWidth*.5f+10f+iconSize*.5f,0,iconSize,iconSize);
            }
            var rect=hudTexts[i] ? hudTexts[i].rectTransform : Get(statusNames[i]);
            Place(rect,x+iconSpace*.5f,0,Mathf.Max(1f,statusWidth-iconSpace-16f),statusHeight-10f);
        }
        if(hudTimerTrack)
        {
            Place(hudTimerTrack.rectTransform,0,-statusHeight*.5f-timerGap-timerHeight*.5f,contentWidth,timerHeight);
            hudTimerTrack.gameObject.SetActive(!competitive);
        }

        // Hint joins the footer instead of consuming a separate board row.
        int actionCount=competitive ? 3 : 4;
        float actionWidth=Mathf.Max(1f,(contentWidth-(actionCount-1)*gap)/actionCount);
        float footerY=-h*.5f+verticalMargin+footerHeight*.5f;
        float step=actionWidth+gap;
        float actionX=-(actionCount-1)*step*.5f;
        if(!competitive)
        {
            Place("HintButton",actionX,footerY,actionWidth,footerHeight);
            actionX+=step;
        }
        Place("PauseButton",actionX,footerY,actionWidth,footerHeight);
        Place("RestartButton",actionX+step,footerY,actionWidth,footerHeight);
        Place("MainMenuButto",actionX+2f*step,footerY,actionWidth,footerHeight);

        float boardTop=hudTop-statusHeight-(competitive ? 0f : timerGap+timerHeight)-gap;
        float boardBottom=footerY+footerHeight*.5f+gap;
        Place("Board",0,(boardTop+boardBottom)*.5f,contentWidth,Mathf.Max(1f,boardTop-boardBottom));
        LayoutLegacyGameModals(w,h);
    }

    private void ApplyMobileControlPanelSkin(bool dark)
    {
        if(mobileControlPanel)
            PixelUiSkin.Panel(mobileControlPanel,dark ? new Color32(51,37,87,255) : new Color32(231,216,251,255));
    }

    private void LayoutGameplay(bool phone)
    {
        if(mobileControlPanel) mobileControlPanel.gameObject.SetActive(false);
        float w=safeRoot.rect.width, h=safeRoot.rect.height;
        bool competitive=CompetitiveHud;
        float hudWidth=Mathf.Max(1f,Mathf.Min(w-16,phone ? 1180f : 1100f));
        const float topHeight=76f;
        float footerHeight=phone ? 66f : 48f;
        float gap=phone ? 12f : 16f;
        float panelWidth=Mathf.Max(1f,(hudWidth-gap*2)/3f);
        float step=panelWidth+gap;
        // Keep match context in a dedicated row above the existing status cards.
        a3HudSideLayout=false;
        float contextHeight=a3MatchInfo ? 32f : 0f;
        if(a3MatchInfo) Place(a3MatchInfo.rectTransform,0,h*.5f-16,hudWidth,28);
        Place("TopBarPanel",0,h*.5f-8-contextHeight-topHeight*.5f,hudWidth,topHeight);
        string[] statusNames={"TimeText","MoveText","ScoreText"};
        for(int i=0;i<3;i++)
        {
            float x=(i-1)*step;
            if(hudPanels[i]) Place(hudPanels[i].rectTransform,x,0,panelWidth,topHeight);
            float iconSize=Mathf.Clamp(panelWidth*.16f,16f,34f);
            bool showIcon=panelWidth>=140f;
            float iconSpace=showIcon ? iconSize+16f : 0f;
            if(hudIcons[i])
            {
                hudIcons[i].gameObject.SetActive(showIcon);
                Place(hudIcons[i].rectTransform,-panelWidth*.5f+10+iconSize*.5f,0,iconSize,iconSize);
            }
            var rect=hudTexts[i] ? hudTexts[i].rectTransform : Get(statusNames[i]);
            Place(rect,x+iconSpace*.5f,0,Mathf.Max(1,panelWidth-iconSpace-16),topHeight-12);
        }
        if(hudTimerTrack)
        {
            Place(hudTimerTrack.rectTransform,0,-topHeight*.5f-14,hudWidth,16);
            hudTimerTrack.gameObject.SetActive(!competitive);
        }
        // Reserve the hint row only in single-player; the competitive board has
        // more usable space because its rules have neither a timer nor hints.
        float hintHeight=phone ? 50f : 44f;
        float hintTop=h*.5f-8-contextHeight-topHeight-28-10;
        Place("HintButton",0,hintTop-hintHeight*.5f,Mathf.Min(w-24,phone ? 210f : 180f),hintHeight);
        float boardTop=competitive ? h*.5f-8-contextHeight-topHeight-18 : hintTop-hintHeight-16;
        float boardBottom=-h*.5f+footerHeight+26;
        float boardHeight=Mathf.Max(1,boardTop-boardBottom);
        Place("Board",0,(boardTop+boardBottom)*.5f,Mathf.Max(1,Mathf.Min(w-32,phone ? 1120f : 1280f)),boardHeight);
        float buttonWidth=Mathf.Max(1,Mathf.Min(phone ? 300f : 220f,(w-48-2*gap)/3f));
        float footerStep=buttonWidth+gap;
        float footerY=-h*.5f+8+footerHeight*.5f;
        Place("RestartButton",-footerStep,footerY,buttonWidth,footerHeight);
        Place("PauseButton",0,footerY,buttonWidth,footerHeight);
        Place("MainMenuButto",footerStep,footerY,buttonWidth,footerHeight);
        LayoutLegacyGameModals(w,h);
    }

    private void LayoutLegacyGameModals(float w,float h)
    {
        // Keep the original scene layout as a fallback if the runtime modal cannot be built.
        Place("PausePanel",0,0,Mathf.Min(w-80,850),370);
        Place("PauseTitleText",0,85,740,72); Place("PauseInfoText",0,-25,740,120);
        Stretch(Get("GameOverPanel"),Vector2.zero,Vector2.one);
        Place("GameOverBox",0,0,Mathf.Min(w-60,900),h-50);
    }

    private static Image CreateHudImage(Transform parent,string name,bool startInactive=false)
    {
        var go=new GameObject(name,typeof(RectTransform));
        if(startInactive) go.SetActive(false);
        // Parent the object before adding the Graphic, especially under inactive dialogs.
        go.transform.SetParent(parent,false);
        var image=go.AddComponent<Image>();
        image.raycastTarget=false;
        return image;
    }

    // B1: board-centered, input-transparent countdown, below pause/result modals.
    public bool ShowStartCountdown(int step)
    {
        if (menu || !safeRoot || !Get("Board") || !hudGameManager || step < 0 || step > 3) return false;
        if (!startCountdownPanel)
        {
            startCountdownPanel = CreateHudImage(safeRoot, "B1StartCountdown", true);
            PixelUiSkin.Panel(startCountdownPanel, PixelUiSkin.Ink);
            startCountdownText = CreateFpsText(startCountdownPanel.transform, "CountdownLabel", 82, TextAlignmentOptions.Center);
            PixelUiSkin.SetFont(startCountdownText, PixelUiSkin.TextWeight.Bold);
            startCountdownText.color = PixelUiSkin.Gold;
            Stretch(startCountdownText.rectTransform, Vector2.zero, Vector2.one);
            startCountdownText.rectTransform.offsetMin = new Vector2(10f, 6f);
            startCountdownText.rectTransform.offsetMax = new Vector2(-10f, -6f);
        }
        startCountdownStep = step;
        SetStartCountdownLabel();
        LayoutStartCountdown();
        startCountdownPanel.transform.SetAsLastSibling();
        RefreshStartCountdown();
        return true;
    }

    private void SetStartCountdownLabel()
    {
        startCountdownLanguage = GameSettings.SelectedLanguage;
        startCountdownText.text = startCountdownStep == 0
            ? ModalText("game.countdown_go", "BAŞLA!", "GO!")
            : startCountdownStep.ToString();
    }

    private void LayoutStartCountdown()
    {
        if (!startCountdownPanel) return;
        var board = Get("Board");
        if (!board) return;
        Place(startCountdownPanel.rectTransform, board.anchoredPosition.x, board.anchoredPosition.y,
            Mathf.Clamp(board.rect.width - 16f, 1f, 270f),
            Mathf.Clamp(board.rect.height - 16f, 1f, 124f));
    }

    private void RefreshStartCountdown()
    {
        if (!startCountdownPanel) return;
        bool visible = startCountdownStep >= 0 && hudGameManager &&
            !hudGameManager.HudIsPaused && !hudGameManager.HudGameEnded && hudGameManager.HudConfirmationKind == 0;
        if (visible && startCountdownLanguage != GameSettings.SelectedLanguage) SetStartCountdownLabel();
        if (startCountdownPanel.gameObject.activeSelf != visible) startCountdownPanel.gameObject.SetActive(visible);
    }

    public void HideStartCountdown()
    {
        startCountdownStep = -1;
        if (startCountdownPanel) startCountdownPanel.gameObject.SetActive(false);
    }

    // A4: independent tutorial; real gameplay starts only after closing it.
    public bool OpenFirstGameTutorial()
    {
        if(menu || !safeRoot || !hudGameManager) return false;
        if(FirstGameTutorialOpen) return true;
        if(!tutorialBackdrop)
        {
            tutorialBackdrop=CreateHudImage(transform,"PixelFirstGameTutorial",true);
            Stretch(tutorialBackdrop.rectTransform,Vector2.zero,Vector2.one);
            tutorialBackdrop.raycastTarget=true;
            tutorialBox=CreateHudImage(tutorialBackdrop.transform,"TutorialBox");
            tutorialBox.raycastTarget=true;
            var parent=tutorialBox.transform;
            tutorialTitle=CreateFpsText(parent,"TutorialTitle",36,TextAlignmentOptions.Center);
            tutorialHeading=CreateFpsText(parent,"TutorialHeading",32,TextAlignmentOptions.Center);
            tutorialBody=CreateFpsText(parent,"TutorialBody",26,TextAlignmentOptions.Center);
            tutorialProgress=CreateFpsText(parent,"TutorialProgress",23,TextAlignmentOptions.Center);
            tutorialSkip=CreateTutorialButton(parent,"TutorialSkip",out tutorialSkipLabel,CloseFirstGameTutorial);
            tutorialNext=CreateTutorialButton(parent,"TutorialNext",out tutorialNextLabel,AdvanceFirstGameTutorial);
            for(int i=0;i<2;i++)
            {
                int index=i;
                tutorialCards[i]=CreateTutorialButton(parent,"TutorialCard"+i,out tutorialCardLabels[i],
                    ()=>RevealTutorialCard(index));
                tutorialCardFaces[i]=CreateHudImage(tutorialCards[i].transform,"TutorialSampleFace");
                tutorialCardFaces[i].preserveAspect=true;
            }
        }
        tutorialStep=0;
        tutorialRevealed[0]=tutorialRevealed[1]=false;
        tutorialUnderlying=safeRoot.GetComponent<CanvasGroup>();
        if(!tutorialUnderlying) tutorialUnderlying=safeRoot.gameObject.AddComponent<CanvasGroup>();
        tutorialUnderlyingInteractable=tutorialUnderlying.interactable;
        tutorialUnderlyingRaycasts=tutorialUnderlying.blocksRaycasts;
        tutorialUnderlying.interactable=false;
        tutorialUnderlying.blocksRaycasts=false;
        tutorialBackdrop.transform.SetAsLastSibling();
        ShowB5Panel(tutorialBackdrop.gameObject);
        LayoutFirstGameTutorial();
        RefreshFirstGameTutorial();
        var events=UnityEngine.EventSystems.EventSystem.current;
        if(events) events.SetSelectedGameObject(tutorialNext.gameObject);
        return true;
    }

    private Button CreateTutorialButton(Transform parent,string name,out TMP_Text label,UnityEngine.Events.UnityAction action)
    {
        var image=CreateHudImage(parent,name);
        image.raycastTarget=true;
        var button=image.gameObject.AddComponent<Button>();
        button.targetGraphic=image;
        button.onClick.AddListener(action);
        label=CreateFpsText(image.transform,"Label",28,TextAlignmentOptions.Center);
        return button;
    }

    private void LayoutFirstGameTutorial()
    {
        if(!tutorialBox || !safeRoot) return;
        var rect=tutorialBox.rectTransform;
        Place(rect,0,0,940,560);
        float scale=Mathf.Min(PhoneLayout ? 1f : .85f,
            (safeRoot.rect.width-24f)/940f,(safeRoot.rect.height-24f)/560f);
        rect.localScale=Vector3.one*Mathf.Max(.01f,scale);
        // Match the reported safe-area center rather than the physical screen center.
        rect.position=safeRoot.TransformPoint(safeRoot.rect.center);
        Place(tutorialTitle.rectTransform,0,231,880,60);
        Place(tutorialHeading.rectTransform,0,tutorialStep==0?29:123,850,55);
        Place(tutorialBody.rectTransform,0,tutorialStep==0?-61:10,840,tutorialStep==0?112:170);
        Place(tutorialProgress.rectTransform,0,-161,500,34);
        Place(tutorialSkip.transform as RectTransform,-218,-223,400,64);
        Place(tutorialNext.transform as RectTransform,218,-223,400,64);
        Place(tutorialSkipLabel.rectTransform,0,0,370,50);
        Place(tutorialNextLabel.rectTransform,0,0,370,50);
        for(int i=0;i<2;i++)
        {
            Place(tutorialCards[i].transform as RectTransform,i==0?-70:70,133,116,116);
            Place(tutorialCardFaces[i].rectTransform,0,0,85,85);
            Place(tutorialCardLabels[i].rectTransform,0,0,95,95);
            tutorialCardLabels[i].fontSizeMax=60;
        }
    }

    private void RefreshFirstGameTutorial()
    {
        if(!FirstGameTutorialOpen) return;
        bool dark=GameSettings.SelectedVisualTheme==VisualTheme.Dark;
        Color normal=dark ? new Color32(249,243,255,255) : PixelUiSkin.Ink;
        Color accent=dark ? PixelUiSkin.Gold : (Color)new Color32(92,52,132,255);
        tutorialBackdrop.color=new Color32(16,11,36,230);
        PixelUiSkin.Panel(tutorialBox,dark ? new Color32(76,58,116,255) : new Color32(215,197,241,255));
        tutorialTitle.text=A2Text("tutorial.title");
        tutorialTitle.color=accent;
        string[] titles={"tutorial.match","tutorial.rules","tutorial.controls","tutorial.ready"};
        tutorialHeading.text=A2Text(titles[tutorialStep]);
        tutorialHeading.color=normal;
        string key=tutorialStep==0 ? (tutorialRevealed[0] && tutorialRevealed[1] ? "tutorial.demo_match" : "tutorial.demo") :
            tutorialStep==1 ? (GameSettings.SelectedGameMode==GameMode.SinglePlayer ? "help.solo_body" :
                GameSettings.SelectedGameMode==GameMode.TwoPlayer ? "help.two_body" : "help.bot_body") :
            tutorialStep==2 ? (PhoneLayout ? "tutorial.touch_controls" : "tutorial.desktop_controls") :
            (GameSettings.SelectedGameMode==GameMode.SinglePlayer && GameSettings.ShowCardsAtStart
                ? "tutorial.ready_preview" : "tutorial.ready_body");
        tutorialBody.text=A2Text(key);
        tutorialBody.color=normal;
        tutorialProgress.text=(tutorialStep+1)+" / 4";
        tutorialProgress.color=normal;
        tutorialSkipLabel.text=A2Text("tutorial.skip");
        tutorialNextLabel.text=A2Text(tutorialStep==3 ? "tutorial.start" : "tutorial.next");
        tutorialSkipLabel.color=tutorialNextLabel.color=PixelUiSkin.Ink;
        PixelUiSkin.Button(tutorialSkip,PixelUiSkin.Lavender,false);
        PixelUiSkin.Button(tutorialNext,PixelUiSkin.Gold,false);
        for(int i=0;i<2;i++)
        {
            tutorialCards[i].gameObject.SetActive(tutorialStep==0);
            if(tutorialStep!=0) continue;
            PixelUiSkin.Button(tutorialCards[i],tutorialRevealed[i] ? PixelUiSkin.Gold : PixelUiSkin.Lavender,false);
            Sprite sample=hudGameManager.TutorialSampleSprite;
            tutorialCardFaces[i].sprite=sample;
            tutorialCardFaces[i].gameObject.SetActive(tutorialRevealed[i] && sample);
            tutorialCardFaces[i].color=Color.white;
            tutorialCardLabels[i].text=tutorialRevealed[i] ? "A" : "?";
            tutorialCardLabels[i].color=PixelUiSkin.Ink;
            tutorialCardLabels[i].gameObject.SetActive(!tutorialRevealed[i] || !sample);
        }
    }

    private void RevealTutorialCard(int index)
    {
        if(!FirstGameTutorialOpen || tutorialStep!=0) return;
        tutorialRevealed[index]=true;
        RefreshFirstGameTutorial();
    }

    private void AdvanceFirstGameTutorial()
    {
        if(!FirstGameTutorialOpen) return;
        if(tutorialStep==3)
        {
            CloseFirstGameTutorial();
            return;
        }
        tutorialStep++;
        LayoutFirstGameTutorial();
        RefreshFirstGameTutorial();
    }

    private void CloseFirstGameTutorial()
    {
        if(!FirstGameTutorialOpen) return;
        PlayerPrefs.SetInt("A4TutorialCompleted",1);
        PlayerPrefs.Save();
        tutorialBackdrop.gameObject.SetActive(false);
        if(tutorialUnderlying)
        {
            tutorialUnderlying.interactable=tutorialUnderlyingInteractable;
            tutorialUnderlying.blocksRaycasts=tutorialUnderlyingRaycasts;
        }
        var events=UnityEngine.EventSystems.EventSystem.current;
        if(events) events.SetSelectedGameObject(null);
    }

    private void CreateGameHud()
    {
        hudGameManager=FindFirstObjectByType<GameManager>();
        var top=Get("TopBarPanel");
        if(!top) return;
        string[] names={"TimeText","MoveText","ScoreText"};
        for(int i=0;i<3;i++)
        {
            TMP_Text label=null;
            if(hudGameManager)
                label=i==0 ? hudGameManager.timeText : i==1 ? hudGameManager.moveText : hudGameManager.scoreText;
            if(!label && Get(names[i])) label=Get(names[i]).GetComponent<TMP_Text>();
            hudTexts[i]=label;
            if(!label) continue;
            // Keep the original referenced text objects and their data bindings.
            if(label.transform.parent!=top) label.transform.SetParent(top,false);
            hudPanels[i]=CreateHudImage(top,"PixelHudPanel"+i);
            hudPanels[i].transform.SetAsFirstSibling();
            hudIcons[i]=CreateHudImage(hudPanels[i].transform,"PixelHudIcon"+i);
            hudIcons[i].preserveAspect=true;
            label.transform.SetAsLastSibling();
        }
        if(hudGameManager && hudGameManager.timeText)
            a3MatchInfo=CreateDifficultyLabel(safeRoot,hudGameManager.timeText,"PixelMatchContextTitleText",24,true);
        hudTimerTrack=CreateHudImage(top,"PixelHudTimerTrack");
        hudTimerFill=CreateHudImage(hudTimerTrack.transform,"PixelHudTimerFill");
        // Fixed fill geometry is initialized once; only the right edge changes with time.
        var fill=hudTimerFill.rectTransform;
        fill.anchorMin=Vector2.zero;
        fill.anchorMax=new Vector2(0,1);
        fill.pivot=new Vector2(0,.5f);
        fill.offsetMin=new Vector2(4,4);
        fill.offsetMax=new Vector2(4,-4);
        hudTimerTrack.gameObject.SetActive(!CompetitiveHud);
    }

    private void ApplyGameHudSkin(bool dark)
    {
        if(menu) return;
        Color textColor=dark ? new Color32(249,243,255,255) : PixelUiSkin.Ink;
        for(int i=0;i<3;i++)
        {
            if(hudTexts[i])
            {
                var label=hudTexts[i];
                label.color=textColor;
                label.raycastTarget=false;
                label.enableAutoSizing=true;
                label.fontSizeMin=12;
                label.fontSizeMax=26;
                label.fontStyle=FontStyles.Bold;
                label.alignment=TextAlignmentOptions.Center;
            }
            if(hudIcons[i])
                hudIcons[i].sprite=PixelUiSkin.HudIcon(CompetitiveHud ? (i==1 ? 4 : 3) : i);
        }
        if(hudTimerTrack) PixelUiSkin.Panel(hudTimerTrack,dark ? new Color32(57,43,88,255) : new Color32(143,119,184,255));
        lastHudPlayer=-1;
        lastHudRatio=-1f;
        a3HudLanguageSet=false;
        RefreshGameHud();
    }

    private void RefreshGameHud()
    {
        if(menu || !hudGameManager) return;
        if(a3MatchInfo && (!a3HudLanguageSet || a3HudLanguage!=GameSettings.SelectedLanguage))
        {
            a3HudLanguage=GameSettings.SelectedLanguage;
            a3HudLanguageSet=true;
            SetScoreLabel(a3MatchInfo,A2ModeName(GameSettings.SelectedGameMode)+(a3HudSideLayout ? "\\n" : "  ·  ")+
                hudGameManager.HudDifficultyName,
                GameSettings.SelectedVisualTheme==VisualTheme.Dark ? new Color32(249,243,255,255) : PixelUiSkin.Ink);
        }
        bool competitive=CompetitiveHud;
        bool dark=GameSettings.SelectedVisualTheme==VisualTheme.Dark;
        int player=competitive ? hudGameManager.HudCurrentPlayer : 0;
        bool startTurnHighlight = competitive && player == 1 &&
            !hudGameManager.HudGameEnded &&
            Time.time < b1TurnHighlightUntil;

        if(lastHudPlayer!=player || lastHudCompetitive!=competitive ||
            lastB1TurnHighlight!=startTurnHighlight)
        {
            lastHudPlayer=player;
            lastHudCompetitive=competitive;
            lastB1TurnHighlight=startTurnHighlight;
            Color normal=dark ? new Color32(76,58,116,255) : new Color32(215,197,241,255);
            Color active=dark ? new Color32(110,79,43,255) : new Color32(255,220,139,255);
            for(int i=0;i<3;i++)
            {
                bool highlighted=competitive && (i==1 || (player==1 && i==0) || (player==2 && i==2));
                Color panelColor = highlighted ? active : normal;
                if (i == 1 && startTurnHighlight)
                    panelColor = dark
                        ? new Color32(149,105,36,255)
                        : new Color32(255,202,82,255);

                if(hudPanels[i]) PixelUiSkin.Panel(hudPanels[i],panelColor);
                if(hudIcons[i]) hudIcons[i].color=dark ? (highlighted || !competitive ? PixelUiSkin.Gold : PixelUiSkin.Lavender) : PixelUiSkin.Ink;
            }
        }
        if(!competitive && hudTimerFill)
        {
            float ratio=hudGameManager.HudRemainingTimeRatio;
            if(Mathf.Abs(ratio-lastHudRatio)>0.0001f || (ratio==0f && lastHudRatio!=0f))
            {
                lastHudRatio=ratio;
                // Use an inner track with stable padding on both sides, not
                // a negative-width RectTransform when the timer reaches zero.
                float innerWidth=Mathf.Max(0,hudTimerTrack.rectTransform.rect.width-8f);
                var fill=hudTimerFill.rectTransform;
                fill.offsetMax=new Vector2(4+innerWidth*ratio,-4);
                hudTimerFill.enabled=ratio>0f;
            }
            // B3: a gentle color-only pulse, driven by gameplay time. It freezes
            // on pause, preserves the actual bar length and stops at the result.
            Color green=new Color32(139,211,155,255);
            Color red=new Color32(229,98,113,255);
            Color timerColor=ratio>=.5f
                ? Color.Lerp(PixelUiSkin.Gold,green,Mathf.InverseLerp(.5f,1f,ratio))
                : Color.Lerp(red,PixelUiSkin.Gold,Mathf.InverseLerp(.2f,.5f,ratio));
            if(hudGameManager.HudLowTimeWarning && GameSettings.VisualEffectsEnabled && GameSettings.SpatialMotionEnabled)
            {
                float pulse=.5f+.5f*Mathf.Sin(hudGameManager.HudElapsedTime*Mathf.PI*2f/1.2f);
                timerColor=Color.Lerp(timerColor,new Color32(255,174,161,255),pulse*.40f);
            }
            if(hudTimerFill.color!=timerColor) hudTimerFill.color=timerColor;
        }
    }


    private void CreateGameModal(Canvas canvas)
    {
        if(!hudGameManager || !safeRoot) return;
        var oldPause=hudGameManager.HudPausePanel;
        var oldResult=hudGameManager.HudGameOverPanel;
        Graphic source=hudGameManager.HudResultFontSource;
        if(!source) source=hudGameManager.timeText;
        // Fail safely: leave the serialized scene UI visible if required
        // references are missing or point at an unexpected parent.
        if(!oldPause || !oldResult || oldPause==oldResult || !source ||
           safeRoot.IsChildOf(oldPause.transform) || safeRoot.IsChildOf(oldResult.transform) ||
           oldPause.transform==safeRoot || oldResult.transform==safeRoot) return;

        gameModalBackdrop=CreateHudImage(canvas.transform,"PixelGameModalBackdrop",true);
        gameModalBackdrop.raycastTarget=true;
        Stretch(gameModalBackdrop.rectTransform,Vector2.zero,Vector2.one);
        gameModalBackdrop.color=new Color32(16,11,36,225);
        gameModalBox=CreateHudImage(gameModalBackdrop.transform,"PixelGameModalBox");
        gameModalBox.raycastTarget=true;
        var box=gameModalBox.rectTransform;
        gameModalIcon=CreateHudImage(box,"ResultIcon");
        gameModalIcon.preserveAspect=true;
        gameModalTitle=CreateDifficultyLabel(box,source,"ResultTitle",40,true);
        gameModalDivider=CreateHudImage(box,"TitleDivider");
        gameModalMessage=CreateDifficultyLabel(box,source,"PauseMessage",26,false);
        gameModalHero=CreateHudImage(box,"ResultHero");
        gameModalHeroLabel=CreateDifficultyLabel(gameModalHero.rectTransform,source,"ScoreHeading",22,true);
        gameModalHeroValue=CreateDifficultyLabel(gameModalHero.rectTransform,source,"ScoreValue",40,true);
        for(int i=0;i<4;i++)
        {
            gameModalStats[i]=CreateHudImage(box,"Stat"+i);
            gameModalStatLabels[i]=CreateDifficultyLabel(gameModalStats[i].rectTransform,source,"StatName",20,false);
            gameModalStatValues[i]=CreateDifficultyLabel(gameModalStats[i].rectTransform,source,"StatValue",24,true);
        }
        for(int i=0;i<2;i++)
        {
            gameModalPlayers[i]=CreateHudImage(box,"Player"+i);
            gameModalPlayerLabels[i]=CreateDifficultyLabel(gameModalPlayers[i].rectTransform,source,"PlayerName",25,true);
            gameModalPlayerValues[i]=CreateDifficultyLabel(gameModalPlayers[i].rectTransform,source,"PlayerScore",42,true);
        }
        gameModalNotice=CreateHudImage(box,"ResultNotice");
        gameModalNoticeText=CreateDifficultyLabel(gameModalNotice.rectTransform,source,"NoticeText",25,true);
        for(int i=0;i<3;i++)
        {
            a5RecordCards[i]=CreateHudImage(box,"A5RecordCard"+i,true);
            a5RecordLabels[i]=CreateDifficultyLabel(a5RecordCards[i].rectTransform,source,"RecordLabel",22,true);
            a5RecordValues[i]=CreateDifficultyLabel(a5RecordCards[i].rectTransform,source,"RecordValue",30,true);
        }
        gameModalAchievementBox=CreateHudImage(box,"NewAchievementBox");
        gameModalAchievementText=CreateDifficultyLabel(gameModalAchievementBox.rectTransform,source,"NewAchievements",22,false);
        gameModalResume=CreateScoreModalButton(box,source,"PixelGameResume",out gameModalResumeLabel);
        gameModalRestart=CreateScoreModalButton(box,source,"PixelGameRestart",out gameModalRestartLabel);
        gameModalMenu=CreateScoreModalButton(box,source,"PixelGameMainMenu",out gameModalMenuLabel);
        gameModalResume.onClick.AddListener(()=>{
            if(hudGameManager.HudConfirmationKind!=0) hudGameManager.CancelGameConfirmation();
            else hudGameManager.TogglePause();
        });
        gameModalRestart.onClick.AddListener(()=>{
            if(hudGameManager.HudConfirmationKind!=0) hudGameManager.ConfirmGameAction();
            else hudGameManager.RestartGame();
        });
        gameModalMenu.onClick.AddListener(hudGameManager.GoToMainMenu);

        // Do not remove the original panels, texts or Inspector callbacks.
        // Their activeSelf still drives the existing GameManager lifecycle.
        HideOriginalGameModal(oldPause);
        HideOriginalGameModal(oldResult);
        gameModalUnderlying=safeRoot.GetComponent<CanvasGroup>();
        if(!gameModalUnderlying) gameModalUnderlying=safeRoot.gameObject.AddComponent<CanvasGroup>();
        gameModalReady=true;
    }

    private static void HideOriginalGameModal(GameObject panel)
    {
        var group=panel.GetComponent<CanvasGroup>();
        if(!group) group=panel.AddComponent<CanvasGroup>();
        group.alpha=0f;
        group.interactable=false;
        group.blocksRaycasts=false;
    }

    private static string ModalText(string key,string tr,string en)
    {
        return AchievementText(key,tr,en);
    }

    // Prepare the existing full-canvas modal before accepting destructive actions.
    public bool PrepareGameConfirmation()
    {
        if(menu || !hudGameManager) return false;
        if(!gameModalReady && !gameModalCreationAttempted)
        {
            gameModalCreationAttempted=true;
            var canvas=GetComponent<Canvas>();
            if(canvas) CreateGameModal(canvas);
        }
        return gameModalReady;
    }

    public void RefreshGameFlowModal()
    {
        if(!menu) SyncGameModal();
    }

    private void SyncGameModal()
    {
        if(!hudGameManager) return;
        int kind=0;
        if(hudGameManager.HudGameEnded && hudGameManager.HudGameOverPanel &&
           hudGameManager.HudGameOverPanel.activeInHierarchy)
            kind=CompetitiveHud ? 4 : hudGameManager.HudGameWon ? 2 : 3;
        else if(hudGameManager.HudConfirmationKind!=0)
            kind=hudGameManager.HudConfirmationKind==1 ? 5 : 6;
        else if(hudGameManager.HudIsPaused && hudGameManager.HudPausePanel &&
                hudGameManager.HudPausePanel.activeInHierarchy)
            kind=1;

        if(!gameModalReady)
        {
            if(kind==0 || gameModalCreationAttempted) return;
            gameModalCreationAttempted=true;
            var canvas=GetComponent<Canvas>();
            if(canvas) CreateGameModal(canvas);
            if(!gameModalReady) return; // Preserve the original scene fallback.
        }

        if(kind==gameModalKind)
        {
            if(kind!=0 && (gameModalLanguage!=GameSettings.SelectedLanguage ||
                gameModalAutoPaused!=hudGameManager.HudAutoPaused))
                RefreshGameModalContent();
            return;
        }
        ResetB4ResultEffects();
        var events=UnityEngine.EventSystems.EventSystem.current;
        if(kind==0)
        {
            gameModalKind=0;
            HideB5Visual(gameModalBackdrop.gameObject);
            gameModalUnderlying.interactable=underlyingInteractable;
            gameModalUnderlying.blocksRaycasts=underlyingRaycasts;
            if(events)
            {
                var previous=gameModalPreviousSelection ? gameModalPreviousSelection.GetComponent<Selectable>() : null;
                events.SetSelectedGameObject(previous && previous.isActiveAndEnabled && previous.IsInteractable()
                    ? gameModalPreviousSelection : null);
            }
            gameModalPreviousSelection=null;
            return;
        }
        if(gameModalKind==0)
        {
            underlyingInteractable=gameModalUnderlying.interactable;
            underlyingRaycasts=gameModalUnderlying.blocksRaycasts;
            gameModalPreviousSelection=events ? events.currentSelectedGameObject : null;
            gameModalUnderlying.interactable=false;
            gameModalUnderlying.blocksRaycasts=false;
        }
        gameModalKind=kind;
        gameModalBackdrop.transform.SetAsLastSibling();
        ShowB5Panel(gameModalBackdrop.gameObject);
        RefreshGameModalContent();
        if(kind>=2 && kind<=4) BeginB4ResultEffects();
        if(events) events.SetSelectedGameObject(kind==1 || kind==5 || kind==6
            ? gameModalResume.gameObject : gameModalRestart.gameObject);
    }

    private void BeginB4ResultEffects()
    {
        var gm=hudGameManager;
        if(!gm || !gm.HudGameEnded || !GameSettings.SpatialMotionEnabled) return;
        bool competitive=gameModalKind==4;
        bool draw=competitive && gm.HudPlayer1Score==gm.HudPlayer2Score;
        b4Defeat=gameModalKind==3 || (competitive && GameSettings.SelectedGameMode==GameMode.Bot &&
            gm.HudPlayer2Score>gm.HudPlayer1Score);
        b4Celebrate=!draw && !b4Defeat;
        b4Record=gameModalKind==2 && gm.HudNewBestScore;
        b4Achievement=gameModalHasAchievements && !b4Defeat && !draw;
        b4ResultElapsed=0f;
        b4ResultPlaying=true;
        if(b4Celebrate && GameSettings.VisualEffectsEnabled)
        {
            for(int i=0;i<B4ConfettiCount;i++)
            {
                if(!b4Confetti[i]) b4Confetti[i]=CreateHudImage(gameModalBox.transform,"B4Confetti"+i,true);
                var r=b4Confetti[i].rectTransform;
                r.anchorMin=r.anchorMax=new Vector2(.5f,.5f);
                r.pivot=new Vector2(.5f,.5f);
                r.sizeDelta=new Vector2(5f+i%3*2f,5f+i%2*3f);
                r.localRotation=Quaternion.identity;
            }
        }
        if(b4Record && GameSettings.VisualEffectsEnabled)
        {
            for(int i=0;i<4;i++)
            {
                if(!b4RecordEdges[i]) b4RecordEdges[i]=CreateHudImage(gameModalNotice.transform,"B4RecordGlow"+i,true);
                var r=b4RecordEdges[i].rectTransform;
                if(i<2)
                {
                    r.anchorMin=new Vector2(0,i);
                    r.anchorMax=new Vector2(1,i);
                    r.pivot=new Vector2(.5f,i);
                    r.sizeDelta=new Vector2(-6,3);
                }
                else
                {
                    r.anchorMin=new Vector2(i-2,0);
                    r.anchorMax=new Vector2(i-2,1);
                    r.pivot=new Vector2(i-2,.5f);
                    r.sizeDelta=new Vector2(3,-6);
                }
                r.anchoredPosition=Vector2.zero;
            }
        }
        RenderB4ResultEffects();
    }

    private static float B4Pulse(float time,float start,float duration)
    {
        if(time<=start || time>=start+duration) return 0f;
        return Mathf.Sin(Mathf.PI*(time-start)/duration);
    }

    private void UpdateB4ResultEffects()
    {
        if(!b4ResultPlaying) return;
        if(!GameSettings.SpatialMotionEnabled || !gameModalBackdrop || !gameModalBackdrop.gameObject.activeInHierarchy ||
           gameModalKind<2 || gameModalKind>4 || !hudGameManager || !hudGameManager.HudGameEnded)
        {
            ResetB4ResultEffects();
            return;
        }
        // Results are UI, not gameplay; never modify Time.timeScale or score timing.
        if(!Application.isFocused) return;
        b4ResultElapsed+=Time.unscaledDeltaTime;
        if(b4ResultElapsed>=1.65f) { ResetB4ResultEffects(); return; }
        RenderB4ResultEffects();
    }

    private void RenderB4ResultEffects()
    {
        float t=b4ResultElapsed;
        float intro=Mathf.SmoothStep(0f,1f,Mathf.Clamp01(t/.3f));
        float pulse=B4Pulse(t,0f,.55f);
        float iconScale=b4Celebrate ? 1f+.23f*pulse : Mathf.Lerp(b4Defeat ? .82f : .92f,1f,intro);
        gameModalIcon.rectTransform.localScale=Vector3.one*iconScale;
        gameModalTitle.rectTransform.localScale=Vector3.one*(b4Celebrate ? 1f+.035f*pulse : Mathf.Lerp(.98f,1f,intro));
        if(b4Achievement && gameModalAchievementText)
            gameModalAchievementText.rectTransform.localScale=Vector3.one*(1f+.025f*B4Pulse(t,.45f,.65f));
        if(b4Record && gameModalNoticeText)
            gameModalNoticeText.rectTransform.localScale=Vector3.one*(1f+.035f*B4Pulse(t,.15f,.8f));

        // Small pixel confetti in the modal's empty side margins. No gameplay Random calls.
        Rect bounds=gameModalBox.rectTransform.rect;
        for(int i=0;i<B4ConfettiCount;i++)
        {
            var particle=b4Confetti[i];
            if(!particle) continue;
            float progress=(t-(i/2)*.035f)/1.1f;
            bool visible=GameSettings.VisualEffectsEnabled && b4Celebrate && progress>=0f && progress<1f;
            if(particle.gameObject.activeSelf!=visible) particle.gameObject.SetActive(visible);
            if(!visible) continue;
            float side=i%2==0?-1f:1f;
            float x=side*(bounds.width*.5f-24f+7f*Mathf.Sin(progress*5f+i));
            float y=bounds.height*(.43f-.76f*progress)-12f*(i%4);
            particle.rectTransform.anchoredPosition=new Vector2(x,y);
            particle.rectTransform.localRotation=Quaternion.Euler(0,0,(i%2==0?1f:-1f)*progress*180f+i*15f);
            Color c=i%3==0?new Color32(244,196,48,255):i%3==1?new Color32(175,144,237,255):new Color32(139,235,164,255);
            c.a=Mathf.Clamp01((1f-progress)*4f);
            particle.color=c;
        }
        float glow=B4Pulse(t,.12f,.95f);
        foreach(var edge in b4RecordEdges)
        {
            if(!edge) continue;
            bool visible=GameSettings.VisualEffectsEnabled && b4Record && glow>0f;
            if(edge.gameObject.activeSelf!=visible) edge.gameObject.SetActive(visible);
            if(visible) edge.color=new Color(1f,.79f,.19f,glow);
        }
    }

    private void ResetB4ResultEffects()
    {
        b4ResultPlaying=b4Celebrate=b4Defeat=b4Record=b4Achievement=false;
        b4ResultElapsed=0f;
        if(gameModalIcon) gameModalIcon.rectTransform.localScale=Vector3.one;
        if(gameModalTitle) gameModalTitle.rectTransform.localScale=Vector3.one;
        if(gameModalNoticeText) gameModalNoticeText.rectTransform.localScale=Vector3.one;
        if(gameModalAchievementText) gameModalAchievementText.rectTransform.localScale=Vector3.one;
        foreach(var particle in b4Confetti) if(particle) particle.gameObject.SetActive(false);
        foreach(var edge in b4RecordEdges) if(edge) edge.gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        ResetB4ResultEffects();
    }

    private void LayoutGameModal()
    {
        if(!gameModalReady || gameModalKind==0) return;
        bool confirm=gameModalKind==5 || gameModalKind==6;
        bool pause=gameModalKind==1, competitive=gameModalKind==4;
        float w=pause || confirm ? 760f : 920f;
        bool compare=gameModalKind==2;
        float h=confirm ? 340f : pause ? 480f : gameModalHasAchievements ? 650f : 560f;
        if(compare) h+=80f;
        Stretch(gameModalBackdrop.rectTransform,Vector2.zero,Vector2.one);
        var center=gameModalBackdrop.rectTransform.InverseTransformPoint(safeRoot.TransformPoint(safeRoot.rect.center));
        Place(gameModalBox.rectTransform,center.x,center.y,w,h);
        float scale=Mathf.Max(.01f,Mathf.Min(PhoneLayout ? 1f : .95f,
            (safeRoot.rect.width-20)/w,(safeRoot.rect.height-20)/h));
        gameModalBox.rectTransform.localScale=Vector3.one*scale;
        if(confirm)
        {
            Place(gameModalIcon.rectTransform,0,126,40,40);
            Place(gameModalTitle.rectTransform,0,80,690,48);
            Place(gameModalDivider.rectTransform,0,49,660,3);
            Place(gameModalMessage.rectTransform,0,-1,660,80);
            Place(gameModalResume.GetComponent<RectTransform>(),-170,-105,300,62);
            Place(gameModalRestart.GetComponent<RectTransform>(),170,-105,300,62);
            return;
        }
        if(pause)
        {
            Place(gameModalIcon.rectTransform,0,185,46,46);
            Place(gameModalTitle.rectTransform,0,126,690,56);
            Place(gameModalDivider.rectTransform,0,88,660,3);
            Place(gameModalMessage.rectTransform,0,42,660,54);
            Place(gameModalResume.GetComponent<RectTransform>(),0,-30,500,58);
            Place(gameModalRestart.GetComponent<RectTransform>(),0,-100,500,58);
            Place(gameModalMenu.GetComponent<RectTransform>(),0,-170,500,58);
            return;
        }
        float shift=(h-650f)*.5f;
        Place(gameModalIcon.rectTransform,0,284+shift,46,46);
        Place(gameModalTitle.rectTransform,0,236+shift,850,54);
        Place(gameModalDivider.rectTransform,0,199+shift,820,3);
        Place(gameModalHero.rectTransform,0,145+shift,820,82);
        Place(gameModalHeroLabel.rectTransform,0,20,760,26);
        Place(gameModalHeroValue.rectTransform,0,competitive ? 0 : -17,760,competitive ? 62 : 43);
        if(competitive)
        {
            for(int i=0;i<2;i++)
            {
                Place(gameModalPlayers[i].rectTransform,i==0?-210:210,48+shift,400,94);
                Place(gameModalPlayerLabels[i].rectTransform,0,25,370,30);
                Place(gameModalPlayerValues[i].rectTransform,0,-17,370,46);
            }
            for(int i=0;i<3;i++)
            {
                Place(gameModalStats[i].rectTransform,(i-1)*276,-40+shift,268,62);
                Place(gameModalStatLabels[i].rectTransform,0,15,244,24);
                Place(gameModalStatValues[i].rectTransform,0,-12,244,28);
            }
        }
        else
        {
            for(int i=0;i<4;i++)
            {
                Place(gameModalStats[i].rectTransform,i%2==0?-210:210,61-i/2*66+shift,400,58);
                Place(gameModalStatLabels[i].rectTransform,-94,0,184,46);
                Place(gameModalStatValues[i].rectTransform,97,0,180,46);
            }
            Place(gameModalNotice.rectTransform,0,-76+shift,820,58);
            Place(gameModalNoticeText.rectTransform,0,0,780,50);
        }
        if(compare)
        {
            for(int i=0;i<3;i++)
            {
                Place(a5RecordCards[i].rectTransform,(i-1)*276,-147+shift,268,70);
                Place(a5RecordLabels[i].rectTransform,0,17,248,28);
                Place(a5RecordValues[i].rectTransform,0,-14,248,32);
            }
        }
        Place(gameModalAchievementBox.rectTransform,0,(competitive?-143:compare?-244:-168)+shift,820,108);
        Place(gameModalAchievementText.rectTransform,0,0,780,96);
        Place(gameModalRestart.GetComponent<RectTransform>(),-210,-h*.5f+51,400,64);
        Place(gameModalMenu.GetComponent<RectTransform>(),210,-h*.5f+51,400,64);
    }

    private void RefreshGameModalContent()
    {
        if(!gameModalReady || gameModalKind==0 || !hudGameManager) return;
        var gm=hudGameManager;
        bool pause=gameModalKind==1, win=gameModalKind==2, loss=gameModalKind==3, competitive=gameModalKind==4;
        bool dark=GameSettings.SelectedVisualTheme==VisualTheme.Dark;
        bool english=GameSettings.SelectedLanguage==Language.English;
        gameModalLanguage=GameSettings.SelectedLanguage;
        gameModalAutoPaused=gm.HudAutoPaused;
        if(gameModalKind==5 || gameModalKind==6)
        {
            RefreshGameConfirmationContent();
            return;
        }
        gameModalMenu.gameObject.SetActive(true);
        var culture=System.Globalization.CultureInfo.GetCultureInfo(english ? "en-US" : "tr-TR");
        Color text=dark ? new Color32(249,243,255,255) : PixelUiSkin.Ink;
        Color muted=dark ? new Color32(220,204,246,255) : new Color32(74,49,113,255);
        Color gold=dark ? PixelUiSkin.Gold : new Color32(133,84,10,255);
        Color red=dark ? new Color32(255,168,188,255) : new Color32(142,36,65,255);
        Color panel=dark ? new Color32(76,58,116,255) : new Color32(215,197,241,255);
        Color row=dark ? new Color32(51,37,87,255) : new Color32(244,234,255,255);
        Color goldRow=dark ? new Color32(105,76,40,255) : new Color32(255,225,151,255);
        Color redRow=dark ? new Color32(107,55,78,255) : new Color32(255,207,220,255);
        bool draw=competitive && gm.HudPlayer1Score==gm.HudPlayer2Score;
        PixelUiSkin.Panel(gameModalBox,panel);
        gameModalBackdrop.color=new Color32(16,11,36,225);
        gameModalDivider.color=dark ? new Color32(143,122,191,160) : new Color32(111,86,163,135);
        // A competitive match ending is not necessarily a player victory.
        bool botDefeat=competitive && GameSettings.SelectedGameMode==GameMode.Bot &&
            gm.HudPlayer2Score>gm.HudPlayer1Score;
        var resultMask=PixelUiSkin.ResultIcon(draw ? 5 : botDefeat ? 3 : gameModalKind);
        if(loss || botDefeat || draw)
        {
            gameModalIcon.sprite=resultMask;
            gameModalIcon.color=loss || botDefeat ? red : muted;
        }
        else PixelUiSkin.GoldIcon(gameModalIcon,resultMask,dark);
        string title=pause ? ModalText("pause.title","Oyun Duraklatıldı","Game Paused") :
            competitive ? ModalText("game.match_result","Maç Sonucu","Match Result") :
            win ? ModalText("game.won","Kazandın!","You Won!") : ModalText("game.lost","Kaybettin!","You Lost!");
        SetScoreLabel(gameModalTitle,title.ToUpper(culture),win ? gold : loss || botDefeat ? red : text);
        gameModalMessage.gameObject.SetActive(pause);
        gameModalHero.gameObject.SetActive(!pause);
        gameModalHeroLabel.gameObject.SetActive(!competitive);
        gameModalNotice.gameObject.SetActive(!pause && !competitive);
        foreach(var card in a5RecordCards) card.gameObject.SetActive(win);
        gameModalResume.gameObject.SetActive(pause);
        for(int i=0;i<4;i++) gameModalStats[i].gameObject.SetActive(!pause && (!competitive || i<3));
        for(int i=0;i<2;i++) gameModalPlayers[i].gameObject.SetActive(competitive);
        string achievementText=pause || loss ? "" : gm.HudNewAchievements;
        gameModalHasAchievements=!string.IsNullOrWhiteSpace(achievementText);
        gameModalAchievementBox.gameObject.SetActive(gameModalHasAchievements);
        SetScoreLabel(gameModalMessage,gm.HudAutoPaused
            ? ModalText("game.auto_pause_message","Oyun otomatik duraklatıldı. Hazır olduğunda devam et.","Game paused automatically. Resume when ready.")
            : ModalText("result.pause_message","Hazır olduğunda oyuna devam edebilirsin.","Continue whenever you are ready."),muted);
        if(!pause)
        {
            PixelUiSkin.Panel(gameModalHero,row);
            string time=gm.HudElapsedTime.ToString("F1",culture)+" "+ModalText("game.second_short","sn","sec");
            string difficulty=gm.HudDifficultyName;
            string moves=gm.HudMoveCount.ToString(culture);
            if(competitive)
            {
                bool bot=GameSettings.SelectedGameMode==GameMode.Bot;
                string p1=bot ? ModalText("game.you","Sen","You") : ModalText("game.player1","Oyuncu 1","Player 1");
                string p2=bot ? ModalText("game.bot","Bot","Bot") : ModalText("game.player2","Oyuncu 2","Player 2");
                string winner=draw ? ModalText("game.draw","Sonuç: Berabere","Result: Draw") :
                    ModalText("game.winner","Kazanan","Winner")+": "+(gm.HudPlayer1Score>gm.HudPlayer2Score ? p1 : p2);
                SetScoreLabel(gameModalHeroValue,winner,draw ? text : botDefeat ? red : gold);
                for(int i=0;i<2;i++)
                {
                    bool highlighted=!draw && (i==0 ? gm.HudPlayer1Score>gm.HudPlayer2Score : gm.HudPlayer2Score>gm.HudPlayer1Score);
                    PixelUiSkin.Panel(gameModalPlayers[i],highlighted ? (botDefeat ? redRow : goldRow) : row);
                    SetScoreLabel(gameModalPlayerLabels[i],i==0?p1:p2,text);
                    SetScoreLabel(gameModalPlayerValues[i],(i==0?gm.HudPlayer1Score:gm.HudPlayer2Score).ToString(culture),highlighted?(botDefeat?red:gold):text);
                }
                SetGameModalStat(0,ModalText("game.difficulty","Zorluk","Difficulty"),difficulty,row,muted,text);
                SetGameModalStat(1,ModalText("game.time","Süre","Time"),time,row,muted,text);
                SetGameModalStat(2,ModalText("game.moves","Hamle","Moves"),moves,row,muted,text);
            }
            else
            {
                SetScoreLabel(gameModalHeroLabel,ModalText("result.total_score","TOPLAM SKOR","TOTAL SCORE"),muted);
                SetScoreLabel(gameModalHeroValue,gm.HudResultScore.ToString("N0",culture),win?gold:red);
                SetGameModalStat(0,ModalText("game.difficulty","Zorluk","Difficulty"),difficulty,row,muted,text);
                SetGameModalStat(1,ModalText("game.time","Süre","Time"),time,row,muted,text);
                SetGameModalStat(2,ModalText("game.moves","Hamle","Moves"),moves+" / "+gm.HudMoveLimit,row,muted,text);
                SetGameModalStat(3,ModalText("game.used_hint","Kullanılan İpucu","Used Hints"),gm.HudUsedHints.ToString(culture),row,muted,text);
                string best=ModalText("game.best_score","En İyi Skor","Best Score")+": "+gm.HudBestScore.ToString("N0",culture);
                string notice=loss ? gm.HudLoseReason+"\n"+best : A2Text(gm.HudRecordStatusKey);
                PixelUiSkin.Panel(gameModalNotice,loss?redRow:gm.HudNewBestScore?goldRow:row);
                SetScoreLabel(gameModalNoticeText,notice,loss?red:gm.HudNewBestScore?gold:text);
                if(win)
                {
                    bool hadRecord=gm.HudHadPreviousRecord;
                    int delta=gm.HudScoreDifference;
                    Color green=dark ? new Color32(139,235,164,255) : new Color32(24,105,54,255);
                    string[] labels={"result.previous_record","result.current_score","result.score_difference"};
                    string[] values={
                        hadRecord ? gm.HudPreviousBestScore.ToString("N0",culture) : "-",
                        gm.HudResultScore.ToString("N0",culture),
                        hadRecord ? delta.ToString("+#,0;-#,0;0",culture) : "-"
                    };
                    for(int i=0;i<3;i++)
                    {
                        PixelUiSkin.Panel(a5RecordCards[i],i==1 && gm.HudNewBestScore ? goldRow : row);
                        SetScoreLabel(a5RecordLabels[i],A2Text(labels[i]),muted);
                        Color valueColor=i==2 && hadRecord ? (delta>0?green:delta<0?red:text) :
                            i==1 && gm.HudNewBestScore ? gold : text;
                        SetScoreLabel(a5RecordValues[i],values[i],valueColor);
                    }
                }
            }
            PixelUiSkin.Panel(gameModalAchievementBox,goldRow);
            SetScoreLabel(gameModalAchievementText,achievementText,text);
        }
        PixelUiSkin.Button(gameModalResume,PixelUiSkin.Gold);
        PixelUiSkin.Button(gameModalRestart,pause ? PixelUiSkin.Lavender : PixelUiSkin.Gold);
        PixelUiSkin.Button(gameModalMenu,PixelUiSkin.Lavender);
        SetScoreLabel(gameModalResumeLabel,ModalText("game.resume","Devam Et","Resume"),PixelUiSkin.Ink);
        SetScoreLabel(gameModalRestartLabel,pause ? ModalText("game.restart","Yeniden Başlat","Restart") : ModalText("result.play_again","Yeniden Oyna","Play Again"),PixelUiSkin.Ink);
        SetScoreLabel(gameModalMenuLabel,ModalText("game.main_menu","Ana Menü","Main Menu"),PixelUiSkin.Ink);
        if(pause)
        {
            gameModalResume.navigation=new Navigation {mode=Navigation.Mode.Explicit,selectOnDown=gameModalRestart};
            gameModalRestart.navigation=new Navigation {mode=Navigation.Mode.Explicit,selectOnUp=gameModalResume,selectOnDown=gameModalMenu};
            gameModalMenu.navigation=new Navigation {mode=Navigation.Mode.Explicit,selectOnUp=gameModalRestart};
        }
        else
        {
            gameModalRestart.navigation=new Navigation {mode=Navigation.Mode.Explicit,selectOnRight=gameModalMenu};
            gameModalMenu.navigation=new Navigation {mode=Navigation.Mode.Explicit,selectOnLeft=gameModalRestart};
        }
        LayoutGameModal();
    }

    private void RefreshGameConfirmationContent()
    {
        bool restart=gameModalKind==5;
        bool dark=GameSettings.SelectedVisualTheme==VisualTheme.Dark;
        Color text=dark ? new Color32(249,243,255,255) : PixelUiSkin.Ink;
        Color muted=dark ? new Color32(220,204,246,255) : new Color32(74,49,113,255);
        PixelUiSkin.Panel(gameModalBox,dark ? new Color32(76,58,116,255) : new Color32(215,197,241,255));
        gameModalDivider.color=dark ? new Color32(143,122,191,160) : new Color32(111,86,163,135);
        PixelUiSkin.GoldIcon(gameModalIcon,PixelUiSkin.ResultIcon(1),dark);
        SetScoreLabel(gameModalTitle,restart ? A2Text("game.confirm_restart_title") : A2Text("game.confirm_menu_title"),text);
        SetScoreLabel(gameModalMessage,restart ? A2Text("game.confirm_restart_message") : A2Text("game.confirm_menu_message"),muted);
        gameModalMessage.gameObject.SetActive(true);
        gameModalHero.gameObject.SetActive(false);
        gameModalNotice.gameObject.SetActive(false);
        foreach(var card in a5RecordCards) card.gameObject.SetActive(false);
        gameModalAchievementBox.gameObject.SetActive(false);
        for(int i=0;i<4;i++) gameModalStats[i].gameObject.SetActive(false);
        for(int i=0;i<2;i++) gameModalPlayers[i].gameObject.SetActive(false);
        gameModalHasAchievements=false;
        gameModalResume.gameObject.SetActive(true);
        gameModalRestart.gameObject.SetActive(true);
        gameModalMenu.gameObject.SetActive(false);
        PixelUiSkin.Button(gameModalResume,PixelUiSkin.Lavender);
        PixelUiSkin.Button(gameModalRestart,DifficultyColors[3]);
        SetScoreLabel(gameModalResumeLabel,A2Text("game.confirm_cancel"),PixelUiSkin.Ink);
        SetScoreLabel(gameModalRestartLabel,A2Text(restart ? "game.restart" : "game.main_menu"),PixelUiSkin.Ink);
        gameModalResume.navigation=new Navigation {mode=Navigation.Mode.Explicit,selectOnRight=gameModalRestart};
        gameModalRestart.navigation=new Navigation {mode=Navigation.Mode.Explicit,selectOnLeft=gameModalResume};
        LayoutGameModal();
    }

    private void SetGameModalStat(int index,string label,string value,Color row,Color muted,Color text)
    {
        PixelUiSkin.Panel(gameModalStats[index],row);
        SetScoreLabel(gameModalStatLabels[index],label,muted);
        SetScoreLabel(gameModalStatValues[index],value,text);
    }

    private void CreateBackgroundPattern()
    {
        var background=Get("Background");
        if(!background || elements.ContainsKey("PixelBackgroundPattern")) return;
        var pattern=new GameObject("PixelBackgroundPattern",typeof(RectTransform),typeof(Image)).GetComponent<Image>();
        pattern.transform.SetParent(background,false);
        pattern.sprite=PixelUiSkin.BackgroundPattern;
        pattern.type=Image.Type.Tiled;
        pattern.pixelsPerUnitMultiplier=1.0f;
        pattern.raycastTarget=false;
        Stretch(pattern.rectTransform,Vector2.zero,Vector2.one);
        elements.Add("PixelBackgroundPattern",pattern.rectTransform);
    }

    private void CreateSettingsBackdrop()
    {
        if(!safeRoot || elements.ContainsKey("PixelSettingsBackdrop")) return;
        var backdrop=new GameObject("PixelSettingsBackdrop",typeof(RectTransform),typeof(Image)).GetComponent<Image>();
        backdrop.transform.SetParent(safeRoot,false);
        backdrop.raycastTarget=true;
        Stretch(backdrop.rectTransform,Vector2.zero,Vector2.one);
        backdrop.rectTransform.offsetMin=new Vector2(-160,-160);
        backdrop.rectTransform.offsetMax=new Vector2(160,160);
        backdrop.gameObject.SetActive(false);
        elements.Add("PixelSettingsBackdrop",backdrop.rectTransform);
    }

    private void CreateSettingsTitleDivider()
    {
        var popup=Get("SettingsPopupPanel");
        if(!popup || elements.ContainsKey("PixelSettingsTitleDivider")) return;

        var divider=new GameObject("PixelSettingsTitleDivider",typeof(RectTransform),typeof(Image)).GetComponent<Image>();
        divider.transform.SetParent(popup,false);
        divider.raycastTarget=false;
        elements.Add("PixelSettingsTitleDivider",divider.rectTransform);
    }

    private void CreateExtraSettings()
    {
        var popup=Get("SettingsPopupPanel");
        if(!popup || masterSlider) return;
        for(int i=0;i<settingsGroups.Length;i++)
        {
            settingsGroups[i]=CreateHudImage(popup,"PixelSettingsGroup"+i);
            settingsGroups[i].transform.SetAsFirstSibling();
            settingsHeadings[i]=CreateFpsText(popup,"PixelSettingsGroupTitle"+i,23,TextAlignmentOptions.Center);
        }
        masterLabel=CreateFpsText(popup,"PixelMasterVolumeLabel",23,TextAlignmentOptions.Center);
        masterValue=CreateFpsText(popup,"PixelMasterVolumeValue",22,TextAlignmentOptions.Center);
        var root=new GameObject("PixelMasterSlider",typeof(RectTransform)).GetComponent<RectTransform>();
        root.SetParent(popup,false);
        var background=CreateHudImage(root,"Background");
        Stretch(background.rectTransform,Vector2.zero,Vector2.one);
        background.raycastTarget=true;
        background.rectTransform.offsetMin=new Vector2(11,10);
        background.rectTransform.offsetMax=new Vector2(-11,-10);

        var fillArea=new GameObject("Fill Area",typeof(RectTransform)).GetComponent<RectTransform>();
        fillArea.SetParent(root,false);
        Stretch(fillArea,Vector2.zero,Vector2.one);
        fillArea.offsetMin=new Vector2(11,10);
        fillArea.offsetMax=new Vector2(-11,-10);
        var fill=CreateHudImage(fillArea,"Fill");
        Stretch(fill.rectTransform,Vector2.zero,Vector2.one);

        var handleArea=new GameObject("Handle Slide Area",typeof(RectTransform)).GetComponent<RectTransform>();
        handleArea.SetParent(root,false);
        Stretch(handleArea,Vector2.zero,Vector2.one);
        handleArea.offsetMin=new Vector2(11,0);
        handleArea.offsetMax=new Vector2(-11,0);
        var handle=CreateHudImage(handleArea,"Handle");
        Place(handle.rectTransform,0,0,22,32);
        handle.raycastTarget=true;
        masterSlider=root.gameObject.AddComponent<Slider>();
        masterSlider.fillRect=fill.rectTransform;
        masterSlider.handleRect=handle.rectTransform;
        masterSlider.targetGraphic=handle;
        masterSlider.minValue=0f;
        masterSlider.maxValue=1f;
        masterSlider.SetValueWithoutNotify(GameSettings.MasterVolume);
        masterSlider.onValueChanged.AddListener(value=>{
            GameSettings.SetMasterVolume(value);
            masterValue.text=Mathf.RoundToInt(GameSettings.MasterVolume*100f).ToString();
        });

        muteToggle=CreateExtraToggle(popup,"PixelMuteToggle",out muteLabel);
        muteToggle.onValueChanged.AddListener(GameSettings.SetMuted);
        tooltipsToggle=CreateExtraToggle(popup,"PixelTooltipsToggle",out tooltipsLabel);
        tooltipsToggle.onValueChanged.AddListener(value=>{
            GameSettings.SetTooltipsEnabled(value);
            if(pixelTooltips) pixelTooltips.ApplyPreference();
        });
        System.Action<bool>[] setters = { GameSettings.SetAnimationsEnabled, GameSettings.SetVisualEffectsEnabled,
            GameSettings.SetVibrationEnabled, GameSettings.SetReducedMotion, GameSettings.SetStartCountdownEnabled };
        for(int i=0;i<b7Toggles.Length;i++)
        {
            int index=i;
            b7Toggles[i]=CreateExtraToggle(popup,"PixelB7_"+B7Keys[i],out b7Labels[i]);
            b7Toggles[i].onValueChanged.AddListener(value=>setters[index](value));
        }
        b7Toggles[2].gameObject.SetActive(GameSettings.ShowVibrationPreference);
        settingsVersion=CreateFpsText(popup,"PixelSettingsVersion",18,TextAlignmentOptions.Center);
        settingsResetNote=CreateFpsText(popup,"PixelSettingsResetNote",18,TextAlignmentOptions.Center);
        var resetImage=CreateHudImage(popup,"PixelSettingsReset");
        resetImage.raycastTarget=true;
        settingsResetButton=resetImage.gameObject.AddComponent<Button>();
        settingsResetButton.targetGraphic=resetImage;
        settingsResetLabel=CreateFpsText(resetImage.transform,"Label",26,TextAlignmentOptions.Center);
        settingsResetButton.onClick.AddListener(OnSettingsResetClicked);
        RefreshExtraSettings();
    }

    private static Toggle CreateExtraToggle(RectTransform parent,string name,out TMP_Text label)
    {
        var root=CreateHudImage(parent,name);
        root.color=Color.clear;
        root.raycastTarget=true;
        var toggle=root.gameObject.AddComponent<Toggle>();
        var bg=CreateHudImage(root.transform,"Background");
        bg.raycastTarget=true;
        var check=CreateHudImage(bg.transform,"Checkmark");
        check.sprite=PixelUiSkin.Checkmark;
        check.preserveAspect=true;
        toggle.targetGraphic=bg;
        toggle.graphic=check;
        label=CreateFpsText(root.transform,"Label",21,TextAlignmentOptions.MidlineLeft);
        return toggle;
    }

    private void OnSettingsResetClicked()
    {
        if(resetConfirmUntil<=0f || Time.unscaledTime>=resetConfirmUntil)
        {
            resetConfirmUntil=Time.unscaledTime+6f;
            RefreshExtraSettings();
            return;
        }
        resetConfirmUntil=0f;
        var manager=FindFirstObjectByType<MenuManager>();
        if(manager) manager.ResetSettingsToDefaults();
        RefreshFpsOptions();
        RefreshFpsCounterSettings();
        RefreshExtraSettings();
    }

    private void RefreshExtraSettings()
    {
        if(!masterSlider) return;
        for(int i=0;i<settingsHeadings.Length;i++)
            if(settingsHeadings[i]) settingsHeadings[i].text=TooltipManager.Translate(SettingsGroupKeys[i]);
        bool[] values = { GameSettings.AnimationsEnabled, GameSettings.VisualEffectsEnabled,
            GameSettings.VibrationEnabled, GameSettings.ReducedMotion, GameSettings.StartCountdownEnabled };
        for(int i=0;i<b7Toggles.Length;i++)
        {
            if(!b7Toggles[i]) continue;
            b7Labels[i].text=TooltipManager.Translate("settings."+B7Keys[i]);
            b7Toggles[i].SetIsOnWithoutNotify(values[i]);
        }
        masterLabel.text=TooltipManager.Translate("settings.master_volume");
        masterSlider.SetValueWithoutNotify(GameSettings.MasterVolume);
        masterValue.text=Mathf.RoundToInt(GameSettings.MasterVolume*100f).ToString();
        muteLabel.text=TooltipManager.Translate("settings.mute");
        muteToggle.SetIsOnWithoutNotify(GameSettings.IsMuted);
        tooltipsLabel.text=TooltipManager.Translate("settings.tooltips");
        tooltipsToggle.SetIsOnWithoutNotify(GameSettings.TooltipsEnabled);
        settingsVersion.text="v"+Application.version;
        settingsResetNote.text=TooltipManager.Translate("settings.reset_note");
        if(settingsResetLabel)
            SetScoreLabel(settingsResetLabel,TooltipManager.Translate(resetConfirmUntil>0f ?
                "settings.reset_confirm" : "settings.reset_defaults"),PixelUiSkin.Ink);
    }

    private void ApplyExtraSettingsSkin(bool dark)
    {
        if(!masterSlider) return;
        Color heading=dark ? PixelUiSkin.Gold : (Color)new Color32(92,52,132,255);
        for(int i=0;i<settingsGroups.Length;i++)
        {
            if(settingsGroups[i])
                PixelUiSkin.Panel(settingsGroups[i],dark ? new Color32(51,37,87,255) : new Color32(239,226,252,255));
            if(settingsHeadings[i])
            {
                settingsHeadings[i].color=heading;
                PixelUiSkin.SetFont(settingsHeadings[i],PixelUiSkin.TextWeight.Bold);
            }
        }
        if(settingsResetButton) PixelUiSkin.Button(settingsResetButton,PixelUiSkin.Lavender);
        RefreshExtraSettings();
    }

    private void CreateFpsSelector()
    {
        var popup=Get("SettingsPopupPanel");
        if(!popup || fpsDropdown) return;

        fpsLabel=CreateFpsText(popup,"PixelFpsLabel",22,TextAlignmentOptions.MidlineLeft);
        fpsDropdownImage=CreateHudImage(popup,"PixelFpsDropdown");
        fpsDropdownImage.raycastTarget=true;
        fpsDropdown=fpsDropdownImage.gameObject.AddComponent<TMP_Dropdown>();
        fpsDropdown.targetGraphic=fpsDropdownImage;
        fpsDropdown.alphaFadeSpeed=0.05f;

        var root=fpsDropdownImage.rectTransform;
        fpsCaption=CreateFpsText(root,"PixelFpsCaption",22,TextAlignmentOptions.MidlineLeft);
        Stretch(fpsCaption.rectTransform,Vector2.zero,Vector2.one);
        fpsCaption.rectTransform.offsetMin=new Vector2(14,3);
        fpsCaption.rectTransform.offsetMax=new Vector2(-36,-3);
        fpsArrow=CreateFpsText(root,"PixelFpsArrow",22,TextAlignmentOptions.Center);
        fpsArrow.text="v";
        var arrow=fpsArrow.rectTransform;
        arrow.anchorMin=arrow.anchorMax=new Vector2(1,.5f);
        arrow.pivot=new Vector2(1,.5f);
        arrow.anchoredPosition=new Vector2(-6,0);
        arrow.sizeDelta=new Vector2(30,34);

        // Open upward from the low settings row. Six 42-unit options fit in
        // the existing dialog; TMP shrinks the list for fewer options.
        fpsTemplateImage=CreateHudImage(root,"Template",true);
        fpsTemplateImage.raycastTarget=true;
        var template=fpsTemplateImage.rectTransform;
        template.anchorMin=new Vector2(0,1);
        template.anchorMax=new Vector2(1,1);
        template.pivot=new Vector2(.5f,0);
        template.anchoredPosition=new Vector2(0,4);
        template.sizeDelta=new Vector2(0,264);

        var content=new GameObject("Content",typeof(RectTransform)).GetComponent<RectTransform>();
        content.SetParent(template,false);
        content.anchorMin=new Vector2(0,1);
        content.anchorMax=new Vector2(1,1);
        content.pivot=new Vector2(.5f,1);
        content.anchoredPosition=Vector2.zero;
        content.sizeDelta=new Vector2(0,54);

        fpsItemImage=CreateHudImage(content,"Item");
        fpsItemImage.raycastTarget=true;
        var item=fpsItemImage.rectTransform;
        item.anchorMin=new Vector2(0,1);
        item.anchorMax=new Vector2(1,1);
        item.pivot=new Vector2(.5f,1);
        item.anchoredPosition=new Vector2(0,-6);
        item.sizeDelta=new Vector2(-12,42);
        var toggle=item.gameObject.AddComponent<Toggle>();
        toggle.targetGraphic=fpsItemImage;
        fpsCheck=CreateHudImage(item,"Checkmark");
        fpsCheck.sprite=PixelUiSkin.Checkmark;
        fpsCheck.preserveAspect=true;
        fpsCheck.raycastTarget=false;
        var check=fpsCheck.rectTransform;
        check.anchorMin=check.anchorMax=new Vector2(0,.5f);
        check.pivot=new Vector2(0,.5f);
        check.anchoredPosition=new Vector2(10,0);
        check.sizeDelta=new Vector2(20,20);
        toggle.graphic=fpsCheck;
        toggle.SetIsOnWithoutNotify(false);
        fpsItemLabel=CreateFpsText(item,"PixelFpsItem",21,TextAlignmentOptions.MidlineLeft);
        Stretch(fpsItemLabel.rectTransform,Vector2.zero,Vector2.one);
        fpsItemLabel.rectTransform.offsetMin=new Vector2(38,2);
        fpsItemLabel.rectTransform.offsetMax=new Vector2(-8,-2);
        fpsItemLabel.text="60 FPS";

        fpsDropdown.template=template;
        fpsDropdown.captionText=fpsCaption;
        fpsDropdown.itemText=fpsItemLabel;
        fpsDropdown.onValueChanged.AddListener(OnFpsSelected);
        RefreshFpsOptions();
    }

    private bool IsFpsDropdownItem(Toggle toggle)
    {
        return (fpsDropdown && toggle.transform.IsChildOf(fpsDropdown.transform)) ||
               (fpsCornerDropdown && toggle.transform.IsChildOf(fpsCornerDropdown.transform));
    }

    private void CreateFpsCounterSettings()
    {
        var popup=Get("SettingsPopupPanel");
        if(!popup || !fpsDropdown || showFpsToggle) return;

        var toggleRoot=CreateHudImage(popup,"PixelShowFpsToggle");
        toggleRoot.color=Color.clear;
        toggleRoot.raycastTarget=true;
        showFpsToggle=toggleRoot.gameObject.AddComponent<Toggle>();
        var bg=CreateHudImage(toggleRoot.transform,"Background");
        bg.raycastTarget=true;
        var check=CreateHudImage(bg.transform,"Checkmark");
        check.sprite=PixelUiSkin.Checkmark;
        check.preserveAspect=true;
        showFpsToggle.targetGraphic=bg;
        showFpsToggle.graphic=check;
        showFpsLabel=CreateFpsText(toggleRoot.transform,"Label",21,TextAlignmentOptions.MidlineLeft);
        showFpsToggle.SetIsOnWithoutNotify(PerformanceManager.ShowFps);
        showFpsToggle.onValueChanged.AddListener(OnShowFpsChanged);

        fpsCornerLabel=CreateFpsText(popup,"PixelFpsCornerLabel",22,TextAlignmentOptions.MidlineLeft);
        fpsCornerDropdown=Instantiate(fpsDropdown,popup,false);
        fpsCornerDropdown.name="PixelFpsCornerDropdown";
        // A separate event prevents the position selector from changing the FPS limit.
        fpsCornerDropdown.onValueChanged=new TMP_Dropdown.DropdownEvent();
        fpsCornerDropdown.onValueChanged.AddListener(OnFpsCornerSelected);
        var arrow=fpsCornerDropdown.transform.Find("PixelFpsArrow");
        if(arrow) fpsCornerArrow=arrow.GetComponent<TMP_Text>();
        fpsCornerDropdown.template.sizeDelta=new Vector2(0,180);
        RefreshFpsCounterSettings();
    }

    private void OnShowFpsChanged(bool show)
    {
        PerformanceManager.SetShowFps(show);
        RefreshFpsCounterSettings();
    }

    private void OnFpsCornerSelected(int index)
    {
        if(index>=0 && index<FpsCornerKeys.Length)
            PerformanceManager.SetCounterCorner((PerformanceManager.FpsCorner)index);
    }

    private void RefreshFpsCounterSettings()
    {
        if(!showFpsToggle || !fpsCornerDropdown) return;
        bool show=PerformanceManager.ShowFps;
        showFpsToggle.SetIsOnWithoutNotify(show);
        showFpsLabel.text=TooltipManager.Translate("settings.show_fps");
        fpsCornerLabel.text=TooltipManager.Translate("settings.fps_corner");
        var language=GameSettings.SelectedLanguage;
        if(!fpsCounterLanguageSet || fpsCounterLanguage!=language)
        {
            fpsCounterLanguage=language;
            fpsCounterLanguageSet=true;
            var labels=new List<string>(FpsCornerKeys.Length);
            foreach(string key in FpsCornerKeys) labels.Add(TooltipManager.Translate(key));
            fpsCornerDropdown.ClearOptions();
            fpsCornerDropdown.AddOptions(labels);
        }
        fpsCornerDropdown.SetValueWithoutNotify((int)PerformanceManager.CounterCorner);
        fpsCornerDropdown.RefreshShownValue();
        fpsCornerDropdown.interactable=show;
        bool dark=GameSettings.SelectedVisualTheme==VisualTheme.Dark;
        Color color=dark ? (Color)new Color32(249,243,255,255) : PixelUiSkin.Ink;
        fpsCornerLabel.color=show ? color : Color.Lerp(color, dark ? new Color32(76,58,116,255) : new Color32(215,197,241,255), .35f);
    }

    private void ApplyFpsCounterSkin(bool dark)
    {
        if(!showFpsToggle || !fpsCornerDropdown) return;
        Color color=dark ? (Color)new Color32(249,243,255,255) : PixelUiSkin.Ink;
        PixelUiSkin.Toggle(showFpsToggle,color);
        PixelUiSkin.ResizeToggle(showFpsToggle,PhoneLayout);
        PixelUiSkin.SetFont(showFpsLabel,PixelUiSkin.TextWeight.SemiBold);
        PixelUiSkin.SetFont(fpsCornerLabel,PixelUiSkin.TextWeight.SemiBold);
        PixelUiSkin.Panel(fpsCornerDropdown.GetComponent<Image>(),PixelUiSkin.Lavender);
        PixelUiSkin.Panel(fpsCornerDropdown.template.GetComponent<Image>(),dark ? new Color32(76,58,116,255) : new Color32(215,197,241,255));
        var item=fpsCornerDropdown.itemText.GetComponentInParent<Toggle>(true);
        if(item)
        {
            PixelUiSkin.Panel(item.GetComponent<Image>(),new Color32(232,219,255,255));
            item.colors=fpsDropdown.colors;
            if(item.graphic) item.graphic.color=PixelUiSkin.Ink;
        }
        fpsCornerDropdown.colors=fpsDropdown.colors;
        foreach(var text in new[]{fpsCornerDropdown.captionText,fpsCornerDropdown.itemText,fpsCornerArrow})
        {
            if(!text) continue;
            text.color=PixelUiSkin.Ink;
            PixelUiSkin.SetFont(text,PixelUiSkin.TextWeight.SemiBold);
        }
        RefreshFpsCounterSettings();
    }

    private static TMP_Text CreateFpsText(Transform parent,string name,int size,TextAlignmentOptions alignment)
    {
        var go=new GameObject(name,typeof(RectTransform));
        go.transform.SetParent(parent,false);
        var text=go.AddComponent<TextMeshProUGUI>();
        text.raycastTarget=false;
        text.richText=false;
        text.enableAutoSizing=true;
        text.fontSizeMin=14;
        text.fontSizeMax=size;
        text.fontSize=size;
        text.alignment=alignment;
        PixelUiSkin.SetFont(text,PixelUiSkin.TextWeight.SemiBold);
        return text;
    }

    private void RefreshFpsOptions()
    {
        if(!fpsDropdown) return;
        var options=PerformanceManager.GetFrameRateOptions();
        var language=GameSettings.SelectedLanguage;
        fpsLabel.text=TooltipManager.Translate("settings.fps_limit");
        bool changed=fpsOptions==null || fpsOptions.Length!=options.Length || fpsLanguage!=language;
        if(!changed)
            for(int i=0;i<options.Length;i++) if(options[i]!=fpsOptions[i]) {changed=true;break;}
        if(changed)
        {
            fpsOptions=options;
            fpsLanguage=language;
            var labels=new List<string>(options.Length);
            foreach(int fps in options)
                labels.Add(fps<0 ? TooltipManager.Translate("settings.fps_unlimited") : fps+" FPS");
            fpsDropdown.ClearOptions();
            fpsDropdown.AddOptions(labels);
        }
        int selected=System.Array.IndexOf(fpsOptions,PerformanceManager.SelectedFrameRate);
        fpsDropdown.SetValueWithoutNotify(Mathf.Max(0,selected));
        fpsDropdown.RefreshShownValue();
    }

    private void OnFpsSelected(int index)
    {
        if(fpsOptions==null || index<0 || index>=fpsOptions.Length) return;
        if(!PerformanceManager.SetFrameRate(fpsOptions[index])) RefreshFpsOptions();
    }

    private void ApplyFpsSkin(bool dark)
    {
        if(!fpsDropdown) return;
        PixelUiSkin.Panel(fpsDropdownImage,PixelUiSkin.Lavender);
        PixelUiSkin.Panel(fpsTemplateImage,dark ? new Color32(76,58,116,255) : new Color32(215,197,241,255));
        PixelUiSkin.Panel(fpsItemImage,new Color32(232,219,255,255));
        var colors=fpsDropdown.colors;
        colors.normalColor=Color.white;
        colors.highlightedColor=new Color32(255,245,210,255);
        colors.pressedColor=new Color32(206,187,229,255);
        colors.selectedColor=colors.highlightedColor;
        colors.fadeDuration=.05f;
        fpsDropdown.colors=colors;
        var toggle=fpsItemImage.GetComponent<Toggle>();
        toggle.colors=colors;
        fpsCheck.color=PixelUiSkin.Ink;
        fpsCaption.color=fpsArrow.color=fpsItemLabel.color=PixelUiSkin.Ink;
        fpsLabel.color=dark ? new Color32(249,243,255,255) : PixelUiSkin.Ink;
        foreach(var text in new[]{fpsLabel,fpsCaption,fpsArrow,fpsItemLabel})
            PixelUiSkin.SetFont(text,PixelUiSkin.TextWeight.SemiBold);
        RefreshFpsOptions();
    }

    private void CreateGear()
    {
        var r=Get("SettingsButtonTopRight");
        if(!r) return;
        foreach(var text in r.GetComponentsInChildren<Text>(true)) text.gameObject.SetActive(false);
        var icon=new GameObject("PixelGear",typeof(RectTransform),typeof(Image)).GetComponent<Image>();
        icon.transform.SetParent(r,false); icon.sprite=PixelUiSkin.Gear; icon.raycastTarget=false;
        Place(icon.rectTransform,0,0,36,36);
    }

    private void ApplySkin()
    {
        lastTheme=GameSettings.SelectedVisualTheme;
        bool dark=lastTheme==VisualTheme.Dark;
        var background=Get("Background");
        if(background && background.TryGetComponent<Image>(out var bg)) bg.color=dark
            ? new Color32(32,23,67,255)
            : (menu ? new Color32(232,226,246,255) : new Color32(239,232,252,255));
        var bgPattern=Get("PixelBackgroundPattern");
        if(bgPattern && bgPattern.TryGetComponent<Image>(out var pat)) pat.color=dark
            ? new Color(0.72f,0.64f,0.94f,0.045f) : new Color(0.46f,0.36f,0.72f,0.11f);
        var backdrop=Get("PixelSettingsBackdrop");
        if(backdrop && backdrop.TryGetComponent<Image>(out var bd)) bd.color=dark
            ? new Color32(16,11,36,215) : new Color32(214,204,240,220);
        var menuHeader=Get("MenuHeader");
        if(menuHeader && menuHeader.TryGetComponent<PixelMenuHeader>(out var headerComp)) headerComp.RefreshTheme();
        foreach(string name in new[]{"MainButtonsPanel","DifficultyPanel","ScoresPanel","AchievementsPanel","SettingsPopupPanel","PausePanel","GameOverBox"})
        {
            var r=Get(name);
            if(r) PixelUiSkin.Panel(r.GetComponent<Image>(),dark ? new Color32(76,58,116,255) : new Color32(215,197,241,255));
        }
        Color textColor=dark ? new Color32(249,243,255,255) : PixelUiSkin.Ink;
        foreach(var text in GetComponentsInChildren<TMP_Text>(true)) {text.color=textColor;text.raycastTarget=false;}
        foreach(var text in GetComponentsInChildren<Text>(true)) {text.color=textColor;text.raycastTarget=false;}
        foreach(var button in GetComponentsInChildren<Button>(true))
        {
            if(button.GetComponent<Card>()) continue;
            int difficultyIndex=System.Array.IndexOf(DifficultyButtons,button.name);
            if(menu && (button==quickPlayButton || System.Array.IndexOf(a2ModeButtons,button)>=0))
                PixelUiSkin.Button(button,PixelUiSkin.Gold,false);
            else if(menu && difficultyIndex>=0)
                PixelUiSkin.Button(button,DifficultyColors[difficultyIndex],difficultyCards[difficultyIndex]==null);
            else
                PixelUiSkin.Button(button,IsPrimaryButton(button.name));
        }
        var settingsPopup=Get("SettingsPopupPanel");
        if(settingsPopup)
        {
            foreach(var slider in settingsPopup.GetComponentsInChildren<Slider>(true)) PixelUiSkin.Slider(slider,dark);
            foreach(var toggle in settingsPopup.GetComponentsInChildren<Toggle>(true))
            {
                if(IsFpsDropdownItem(toggle)) continue;
                PixelUiSkin.Toggle(toggle,textColor);
                // Theme/language refresh must not reset the larger mobile checkmark.
                PixelUiSkin.ResizeToggle(toggle,PhoneLayout);
            }
        }
        foreach(var card in GetComponentsInChildren<Card>(true)) PixelUiSkin.Card(card);
        foreach(string n in new[]{"TimeText","MoveText","ScoreText"})
        {
            var r=Get(n); if(!r) continue;
            TextSize(r,28);
        }
        if(Get("Board") && Get("Board").TryGetComponent<Image>(out var board)) board.color=Color.clear;
        if(Get("TopBarPanel") && Get("TopBarPanel").TryGetComponent<Image>(out var top)) top.color=Color.clear;
        foreach(string n in new[]{"LanguageTitleText","CardThemeTitleText","VisualThemeTitleText","MusicVolumeLabelText","SfxVolumeLabelText"}) TextSize(Get(n),24);
        var settingsTitle=Get("SettingsTitleText");
        if(settingsTitle)
        {
            TextSize(settingsTitle,30);
            if(settingsTitle.TryGetComponent<TMP_Text>(out var tmpTitle))
                tmpTitle.fontStyle |= FontStyles.Bold;
            if(settingsTitle.TryGetComponent<Text>(out var legacyTitle))
                legacyTitle.fontStyle=FontStyle.Bold;
        }
        var divider=Get("PixelSettingsTitleDivider");
        if(divider && divider.TryGetComponent<Image>(out var line))
            line.color=dark ? new Color32(143,122,191,160) : new Color32(111,86,163,135);

        var difficultyTitle=Get("DifficultyTitleText");
        if(difficultyTitle)
        {
            TextSize(difficultyTitle,38);
            if(difficultyTitle.TryGetComponent<TMP_Text>(out var tmpDifficultyTitle))
                tmpDifficultyTitle.fontStyle |= FontStyles.Bold;
            if(difficultyTitle.TryGetComponent<Text>(out var legacyDifficultyTitle))
                legacyDifficultyTitle.fontStyle=FontStyle.Bold;
        }
        var difficultyDivider=Get("PixelDifficultyTitleDivider");
        if(difficultyDivider && difficultyDivider.TryGetComponent<Image>(out var difficultyLine))
            difficultyLine.color=dark ? new Color32(143,122,191,160) : new Color32(111,86,163,135);
        RefreshDifficultyCards();
        ApplyScoreSkin(dark);
        ApplyAchievementSkin(dark);
        ApplyGameHudSkin(dark);
        ApplyMobileControlPanelSkin(dark);
        if(gameModalReady && gameModalKind!=0) RefreshGameModalContent();
        ApplyTypography();
        ApplyFpsSkin(dark);
        ApplyFpsCounterSkin(dark);
        ApplyExtraSettingsSkin(dark);
        ApplyA2Skin(dark);
        if(FirstGameTutorialOpen) RefreshFirstGameTutorial();
        if(pixelTooltips) pixelTooltips.RefreshRaycasts();

        SyncSettingsModal();
    }

    // Stage 9: explicit targets; no changes to existing click listeners or game rules.
    private void AddTooltip(string objectName,string titleKey,string messageKey,bool touch=true)
    {
        var rect=Get(objectName);
        if(rect) pixelTooltips.Register(rect.gameObject,titleKey,messageKey,touch);
    }

    private void RegisterTooltips()
    {
        if(!pixelTooltips) return;
        // Only explain controls and statistics that benefit from extra context.
        if(menu)
        {
            if(quickPlayButton) pixelTooltips.Register(quickPlayButton.gameObject,"main.quick_play","tooltip.quick_play");
            if(howToPlayButton) pixelTooltips.Register(howToPlayButton.gameObject,"main.how_to_play","tooltip.how_to_play");
            AddTooltip("ShowCardsAtStartToggle","settings.show_cards","tooltip.show_cards_start");
            if(masterSlider) pixelTooltips.Register(masterSlider.gameObject,"settings.master_volume","tooltip.master_volume");
            if(muteToggle) pixelTooltips.Register(muteToggle.gameObject,"settings.mute","tooltip.mute");
            if(tooltipsToggle) pixelTooltips.Register(tooltipsToggle.gameObject,"settings.tooltips","tooltip.tooltips");
            if(settingsResetButton) pixelTooltips.Register(settingsResetButton.gameObject,"settings.reset_defaults","tooltip.reset_defaults");
            for(int i=0;i<b7Toggles.Length;i++)
                if(b7Toggles[i]) pixelTooltips.Register(b7Toggles[i].gameObject,"settings."+B7Keys[i],"tooltip."+B7Keys[i]);
            if(fpsLabel) pixelTooltips.Register(fpsLabel.gameObject,"settings.fps_limit","tooltip.fps_limit");
            if(showFpsToggle) pixelTooltips.Register(showFpsToggle.gameObject,"settings.show_fps","tooltip.show_fps");
            if(fpsCornerLabel) pixelTooltips.Register(fpsCornerLabel.gameObject,"settings.fps_corner","tooltip.fps_corner");
            RegisterAchievementTooltips();
        }
        else
        {
            AddTooltip("HintButton","game.hint","tooltip.hint");
            for(int i=0;i<hudPanels.Length;i++)
            {
                int index=i;
                if(hudPanels[i]) pixelTooltips.Register(hudPanels[i].gameObject,
                    ()=>TooltipManager.Translate(HudTooltipTitle(index)),
                    ()=>TooltipManager.Translate(CompetitiveHud ? (index==1 ? "tooltip.turn" : "tooltip.pairs") :
                        index==0 ? "tooltip.time" : index==1 ? "tooltip.moves" : "tooltip.score"));
            }
            if(hudTimerTrack) pixelTooltips.Register(hudTimerTrack.gameObject,"game.time","tooltip.time");
        }
    }

    private bool achievementTooltipsRegistered;
    private void RegisterAchievementTooltips()
    {
        if(!pixelTooltips || !achievementsReady || achievementTooltipsRegistered) return;
        achievementTooltipsRegistered=true;
        pixelTooltips.Register(achievementProgress.gameObject,"achievements.title","tooltip.achievement_progress");
        pixelTooltips.Register(achievementTrack.gameObject,"achievements.title","tooltip.achievement_progress");
        foreach(var view in achievementViews)
        {
            var item=view;
            pixelTooltips.Register(item.Background.gameObject,
                ()=>AchievementManager.GetAchievementName(item.Key),
                ()=>AchievementManager.GetVisibleDescription(item.Key)+"\n"+
                    TooltipManager.Translate(AchievementManager.HasAchievement(item.Key)?"common.opened":"common.locked"));
        }
    }

    private string HudTooltipTitle(int index)
    {
        if(!CompetitiveHud) return index==0?"game.time":index==1?"game.moves":"game.score";
        if(index==1) return "game.turn";
        if(GameSettings.SelectedGameMode==GameMode.Bot) return index==0?"game.you":"game.bot";
        return index==0?"game.player1":"game.player2";
    }

    private static PixelUiSkin.TextWeight GeneratedTextWeight(string name,bool bold)
    {
        switch(name)
        {
            case "Name":
            case "PlayerName":
            case "PixelAchievementProgress":
            case "PixelScoreDifficultyHeading":
            case "PixelScoreValueHeading":
            case "ScoreHeading":
                return PixelUiSkin.TextWeight.Medium;
            case "Label":
            case "Status":
            case "NoticeText":
                return PixelUiSkin.TextWeight.SemiBold;
            default:
                return bold ? PixelUiSkin.TextWeight.Bold : PixelUiSkin.TextWeight.Regular;
        }
    }

    private void ApplyTypography()
    {
        var header=Get("MenuHeader");
        var hiddenTitle=Get("TitleText");
        foreach(var label in GetComponentsInChildren<TMP_Text>(true))
            ApplySceneFont(label,header,hiddenTitle);
        foreach(var label in GetComponentsInChildren<Text>(true))
            ApplySceneFont(label,header,hiddenTitle);
        // Explicit roles override button ancestry for the multi-label difficulty cards.
        foreach(var view in difficultyCards)
        {
            if(view==null) continue;
            PixelUiSkin.SetFont(view.Title,PixelUiSkin.TextWeight.Bold);
            PixelUiSkin.SetFont(view.Details,PixelUiSkin.TextWeight.Regular);
            PixelUiSkin.SetFont(view.Limits,PixelUiSkin.TextWeight.Regular);
        }
        foreach(var view in achievementViews)
        {
            PixelUiSkin.SetFont(view.Title,PixelUiSkin.TextWeight.Medium);
            PixelUiSkin.SetFont(view.Description,PixelUiSkin.TextWeight.Regular);
            PixelUiSkin.SetFont(view.Status,PixelUiSkin.TextWeight.SemiBold);
        }
        foreach(var label in hudTexts)
            PixelUiSkin.SetFont(label,PixelUiSkin.TextWeight.Bold);
    }

    private static void ApplySceneFont(Graphic label,RectTransform header,RectTransform hiddenTitle)
    {
        if(!label) return;
        if((header && label.transform.IsChildOf(header)) ||
           (hiddenTitle && label.transform.IsChildOf(hiddenTitle)) ||
           label.GetComponentInParent<Card>(true)) return;
        string n=label.name;
        // Labels inside existing buttons stay semibold on all refresh paths.
        if(label.GetComponentInParent<Button>(true))
        {
            PixelUiSkin.SetFont(label,PixelUiSkin.TextWeight.SemiBold);
            return;
        }
        switch(n)
        {
            case "LevelName": case "BestScore": case "ResetTitle":
            case "ResultTitle": case "ScoreValue": case "StatValue": case "PlayerScore":
            case "TimeText": case "MoveText": case "ScoreText": case "EmptyFilter":
                PixelUiSkin.SetFont(label,PixelUiSkin.TextWeight.Bold);
                return;
            case "Name": case "PlayerName": case "PixelAchievementProgress":
            case "PixelScoreDifficultyHeading": case "PixelScoreValueHeading": case "ScoreHeading":
            case "MusicVolumeLabelText": case "SfxVolumeLabelText":
            case "MusicVolumeValueText": case "SfxVolumeValueText":
                PixelUiSkin.SetFont(label,PixelUiSkin.TextWeight.Medium);
                return;
            case "Status": case "NoticeText":
                PixelUiSkin.SetFont(label,PixelUiSkin.TextWeight.SemiBold);
                return;
        }
        PixelUiSkin.SetFont(label,n.EndsWith("TitleText",System.StringComparison.Ordinal)
            ? PixelUiSkin.TextWeight.Bold : PixelUiSkin.TextWeight.Regular);
    }

    private static bool IsPrimaryButton(string n)
    {
        if(n=="SinglePlayerButton" || n=="TwoPlayerButton" || n=="BotButton" ||
            n=="HintButton" || n=="PauseButton" || n=="CloseSettingsButton") return true;
        if(n=="TurkishLanguageButton") return GameSettings.SelectedLanguage==Language.Turkish;
        if(n=="EnglishLanguageButton") return GameSettings.SelectedLanguage==Language.English;
        if(n=="ShapesThemeButton") return GameSettings.SelectedCardTheme==CardTheme.Shapes;
        if(n=="AnimalsThemeButton") return GameSettings.SelectedCardTheme==CardTheme.Animals;
        if(n=="FruitsThemeButton") return GameSettings.SelectedCardTheme==CardTheme.Fruits;
        if(n=="EmojisThemeButton") return GameSettings.SelectedCardTheme==CardTheme.Emojis;
        if(n=="LightThemeButton") return GameSettings.SelectedVisualTheme==VisualTheme.Light;
        if(n=="DarkThemeButton") return GameSettings.SelectedVisualTheme==VisualTheme.Dark;
        return false;
    }

    private static void TextSize(RectTransform rect,int max)
    {
        if(!rect) return;
        var tmp=rect.GetComponent<TMP_Text>();
        if(tmp) {tmp.enableAutoSizing=true;tmp.fontSizeMin=16;tmp.fontSizeMax=max;tmp.alignment=TextAlignmentOptions.Center;}
        var legacy=rect.GetComponent<Text>();
        if(legacy) {legacy.resizeTextForBestFit=true;legacy.resizeTextMinSize=16;legacy.resizeTextMaxSize=max;}
    }
}
