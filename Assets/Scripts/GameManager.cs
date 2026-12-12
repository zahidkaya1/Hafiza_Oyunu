using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("Board")]
    public Transform boardParent;
    public Card cardPrefab;

    [Header("Board Layout")]
    [SerializeField] private GridLayoutGroup boardGrid;

    [Header("Theme Sprites")]
    public List<Sprite> shapeSprites;
    public List<Sprite> animalSprites;
    public List<Sprite> fruitSprites;
    public List<Sprite> emojiSprites;

    private List<Sprite> activeSprites;

    [Header("Grid Settings")]
    public int rows = 4;
    public int columns = 5;
    public float mismatchDelay = 0.8f;

    [Header("Mismatch Feedback")]
    [SerializeField, Min(0f)] private float mismatchShakeDuration = 0.32f;
    [SerializeField, Min(0f)] private float mismatchShakeAngle = 5f;

    private Transform shakingFirst;
    private Transform shakingSecond;
    private Quaternion shakingFirstRotation;
    private Quaternion shakingSecondRotation;

    [Header("Start Preview")]
    [SerializeField] private bool showCardsAtStart = true;

    [SerializeField] private float easyPreviewDuration = 1.2f;
    [SerializeField] private float mediumPreviewDuration = 1.1f;
    [SerializeField] private float hardPreviewDuration = 0.9f;
    [SerializeField] private float veryHardPreviewDuration = 0.8f;

    private float previewDuration;

    // B1: preparation is separate from the timed game and its score.
    private const float DealCardDuration = .18f;
    private const float DealCardInterval = .025f;
    private const float CountdownNumberDuration = 1f;
    private const float CountdownGoDuration = .35f;
    private bool b1Preparing;

    [Header("UI")]
    public TMP_Text timeText;
    public TMP_Text moveText;
    public TMP_Text scoreText;

    [Header("Hint UI")]
    [SerializeField] private GameObject hintButton;
    [SerializeField] private TMP_Text hintButtonTMPText;
    [SerializeField] private Text hintButtonLegacyText;

    [Header("Hint Settings")]
    [SerializeField] private float hintShowDuration = 0.3f;
    [SerializeField, Min(0f)] private float hintCooldownDuration = 3f;

    private int hintCount;
    private int initialHintCount;
    private bool hintActive;
    private float hintCooldownRemaining;

    [Header("Game Over UI")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text gameOverTitleText;
    [SerializeField] private TMP_Text gameOverInfoText;
    [SerializeField] private TMP_Text gameOverAchievementText;

    [Header("In Game Buttons")]
    [SerializeField] private GameObject restartButton;
    [SerializeField] private GameObject mainMenuButton;

    [Header("Pause UI")]
    [SerializeField] private GameObject pauseButton;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private TMP_Text pauseButtonTMPText;
    [SerializeField] private Text pauseButtonLegacyText;

    private bool isPaused;
    // A3: keep the in-progress board and its scaled coroutines intact.
    private bool a3BoardReady, appSuspended, focusLost, autoPaused;
    private bool pausedBeforeConfirmation;
    private int confirmationKind; // 0 none, 1 restart, 2 main menu
    public int HudConfirmationKind => confirmationKind;
    public bool HudAutoPaused => autoPaused;
    public bool AcceptGameplayShortcuts => a3BoardReady && !sceneLoading && !initializingBoard &&
        !appSuspended && !focusLost;
    public Sprite TutorialSampleSprite => activeSprites != null && activeSprites.Count > 0
        ? activeSprites[0] : null;
    private bool sceneLoading;
    private bool initializingBoard;
    private PixelGameUI pixelUI;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip flipSound;
    [SerializeField] private AudioClip matchSound;
    [SerializeField] private AudioClip mismatchSound;
    [SerializeField] private AudioClip winSound;
    [SerializeField] private AudioClip loseSound;

    // B6: keep authored clips; synthesize only missing and new cues.
    private enum FeedbackCue { Deal, Flip, Match, Mismatch, Countdown, Go, Hint, Win, Lose, Draw, Record, Achievement }
    private readonly Dictionary<FeedbackCue, AudioClip> feedbackClips = new Dictionary<FeedbackCue, AudioClip>();
    private AudioSource feedbackSource;
    private bool feedbackAudioUnavailable;
    private int feedbackEpoch;
    private bool HumanTurn => !IsBotMode() || currentPlayer == 1;
#if UNITY_ANDROID && !UNITY_EDITOR
    private bool hapticWarningLogged, hapticPlayed;
#endif

    private float elapsedTime;
    private int lastDisplayedTimeTenths = -1;
    private string cachedTimerText = "";
    private int moveCount;
    private int score;

    private int bestScore;
    private int previousBestScore;
    private bool isNewBestScore;

    private float timeLimit;
    private int moveLimit;

    private int player1Score;
    private int player2Score;
    private int currentPlayer = 1;

    // Read-only presentation data for PixelGameUI. No gameplay state is modified.
    public float HudRemainingTimeRatio => timeLimit > 0f
        ? Mathf.Clamp01((timeLimit - elapsedTime) / timeLimit) : 0f;
    public bool HudLowTimeWarning => !IsCompetitiveMode() && gameStarted && !gameEnded &&
        timeLimit - elapsedTime <= 10f && timeLimit - elapsedTime > 0f;
    public int HudCurrentPlayer => currentPlayer;

    // Stage 7: read-only result data. The original scene objects remain the
    // source of modal visibility and existing public actions remain unchanged.
    public GameObject HudPausePanel => pausePanel;
    public GameObject HudGameOverPanel => gameOverPanel;
    public TMP_Text HudResultFontSource => gameOverTitleText;
    public bool HudIsPaused => isPaused;
    public bool HudGameEnded => gameEnded;
    public bool HudGameWon => isGameWonState;
    public int HudResultScore => score;
    public int HudBestScore => GetBestScore();
    public bool HudNewBestScore => isNewBestScore;
    public int HudPreviousBestScore => previousBestScore;
    public bool HudHadPreviousRecord => previousBestScore > 0;
    public int HudScoreDifference => score - previousBestScore;
    // Use the pre-save snapshot, not the record already updated in PlayerPrefs.
    public string HudRecordStatusKey => isNewBestScore
        ? (HudHadPreviousRecord ? "game.new_record" : "result.first_record")
        : !HudHadPreviousRecord ? "result.no_record"
        : HudScoreDifference == 0 ? "result.record_equal" : "result.record_below";
    public float HudElapsedTime => elapsedTime;
    public int HudMoveCount => moveCount;
    public int HudMoveLimit => moveLimit;
    public int HudUsedHints => Mathf.Max(0, initialHintCount - hintCount);
    public int HudPlayer1Score => player1Score;
    public int HudPlayer2Score => player2Score;
    public string HudDifficultyName => GetLocalizedDifficultyName();
    public string HudLoseReason => string.IsNullOrEmpty(lastLoseReasonState) ? "" : T(lastLoseReasonState);
    public string HudNewAchievements => GetUnlockedAchievementResultText();

    private bool gameStarted;
    private bool gameEnded;

    private Card first;
    private Card second;
    private bool inputLocked;

    private int matchedPairs;
    private int totalPairs;
    private int wrongMatchCount;
    private string unlockedAchievementText;
    private bool usedLastPairHint;

    private bool isGameWonState;
    private string lastLoseReasonState;

    private const int MaxVisibleAchievements = 2;

    private float lastBoardWidth = -1f;
    private float lastBoardHeight = -1f;
    private int lastRows = -1;
    private int lastColumns = -1;
    private bool lastPhoneLayout;
    private bool UsesPhoneLayout => pixelUI != null ? pixelUI.UsesPhoneLayout : Application.isMobilePlatform;
    private Coroutine deferredLayoutCoroutine;

    // Reuse buffers instead of allocating temporary lists during gameplay.
    // Capacities cover the current largest board (28 cards / 14 pairs).
    private readonly List<Card> allCards = new List<Card>(28);
    private readonly Dictionary<int, List<Card>> botMemory = new Dictionary<int, List<Card>>(14);
    private readonly List<int> botKeysToRemove = new List<int>(14);
    private readonly List<Card> botAvailableCards = new List<Card>(28);
    private readonly List<int> boardCardIds = new List<int>(28);
    private Coroutine botTurnCoroutine;

    private bool IsTwoPlayerMode()
    {
        return GameSettings.SelectedGameMode == GameMode.TwoPlayer;
    }

    private bool IsBotMode()
    {
        return GameSettings.SelectedGameMode == GameMode.Bot;
    }

    private bool IsCompetitiveMode()
    {
        return IsTwoPlayerMode() || IsBotMode();
    }

    private void Awake()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    private IEnumerator Start()
    {
        initializingBoard = true;
        if (LanguageManager.Instance != null)
        {
            LanguageManager.Instance.OnLanguageChanged += HandleLanguageChanged;
        }

        rows = GameSettings.Rows;
        columns = GameSettings.Columns;
        timeLimit = GameSettings.TimeLimit;
        moveLimit = GameSettings.MoveLimit;
        previewDuration = GetPreviewDurationByDifficulty();

        SetupGameModeUI();
        SelectCardTheme();
        if (pausePanel != null) pausePanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        isPaused = false;
        Time.timeScale = 1f;
        UpdatePauseButtonText();
        ResetValues();

        // Render the prepared HUD before creating all card objects in the next frame.
        // Initialize values first so the timer bar starts full, not at zero.
        pixelUI = PixelGameUI.Install(false);
        yield return null;
        if (sceneLoading) yield break;

        // Tutorial uses a separate demo, before any real card or preview is created.
        if (pixelUI && PlayerPrefs.GetInt("A4TutorialCompleted", 0) != 1 &&
            pixelUI.OpenFirstGameTutorial())
        {
            while (pixelUI && pixelUI.FirstGameTutorialOpen && !sceneLoading)
                yield return null;
            if (sceneLoading) yield break;
        }

        ApplyGridLayout();
        initializingBoard = false;
        CreateBoard(false);
        a3BoardReady = true;
        ApplyBackgroundPause();
        UpdateHintUI();
    }

    private void OnDestroy()
    {
        StopFeedback();
        foreach (AudioClip clip in feedbackClips.Values)
            if (clip) Destroy(clip);
        feedbackClips.Clear();
        StopBotTurnCoroutine();
        if (botMemory != null)
        {
            botMemory.Clear();
        }

        if (LanguageManager.Instance != null)
        {
            LanguageManager.Instance.OnLanguageChanged -= HandleLanguageChanged;
        }
    }

    private void HandleLanguageChanged()
    {
        UpdateAllUI();
        RefreshLocalizedTexts();
        RefreshGameOverTexts();
    }

    private bool IsEasyDifficulty()
    {
        string d = GameSettings.DifficultyName ?? "";
        return d.Contains("Kolay") || d.Contains("Easy") || (rows == 3 && columns == 4);
    }

    private bool IsMediumDifficulty()
    {
        string d = GameSettings.DifficultyName ?? "";
        return d.Contains("Orta") || d.Contains("Medium") || (rows == 4 && columns == 5);
    }

    private bool IsVeryHardDifficulty()
    {
        string d = GameSettings.DifficultyName ?? "";
        return d.Contains("Çok Zor") || d.Contains("Very Hard") || (rows == 7 && columns == 4) || (rows == 4 && columns == 7);
    }

    private bool IsHardDifficulty()
    {
        string d = GameSettings.DifficultyName ?? "";
        return ((d.Contains("Zor") || d.Contains("Hard")) && !IsVeryHardDifficulty()) || (rows == 4 && columns == 6);
    }

    private float GetPreviewDurationByDifficulty()
    {
        if (IsEasyDifficulty())
        {
            return easyPreviewDuration;
        }

        if (IsMediumDifficulty())
        {
            return mediumPreviewDuration;
        }

        if (IsVeryHardDifficulty())
        {
            return veryHardPreviewDuration;
        }

        if (IsHardDifficulty())
        {
            return hardPreviewDuration;
        }

        return 2f;
    }

    private int GetHintCountByDifficulty()
    {
        if (IsEasyDifficulty())
        {
            return 3;
        }

        if (IsMediumDifficulty())
        {
            return 2;
        }

        if (IsVeryHardDifficulty())
        {
            return 1;
        }

        if (IsHardDifficulty())
        {
            return 1;
        }

        return 2;
    }

    private int CalculateFinalScore()
    {
        int baseScore = GetBaseScoreByDifficulty();

        int timePenalty = Mathf.RoundToInt(elapsedTime * 20f);
        int movePenalty = moveCount * 120;

        int usedHints = Mathf.Max(0, initialHintCount - hintCount);
        int hintPenalty = usedHints * 800;

        int finalScore = baseScore - timePenalty - movePenalty - hintPenalty;

        return Mathf.Max(0, finalScore);
    }

    private int GetBaseScoreByDifficulty()
    {
        if (IsEasyDifficulty())
        {
            return 8000;
        }

        if (IsMediumDifficulty())
        {
            return 12000;
        }

        if (IsVeryHardDifficulty())
        {
            return 24000;
        }

        if (IsHardDifficulty())
        {
            return 18000;
        }

        return 10000;
    }

    private string GetBestScoreKey()
    {
        return "BestScore_" + GameSettings.DifficultyName;
    }

    private int GetBestScore()
    {
        int saved = Mathf.Max(0, PlayerPrefs.GetInt(GetBestScoreKey(), 0));
        // The original 7x4 board used a different key. Never replace its record
        // with a lower 4x7 score; both keys remain readable.
        if (IsVeryHardDifficulty())
            saved = Mathf.Max(saved, PlayerPrefs.GetInt("BestScore_Çok Zor - 7x4", 0),
                PlayerPrefs.GetInt("BestScore_Çok Zor - 4x7", 0));
        return saved;
    }

    private bool SaveBestScoreIfNeeded(int currentScore)
    {
        int savedBestScore = GetBestScore();
        previousBestScore = savedBestScore;

        if (currentScore > savedBestScore)
        {
            PlayerPrefs.SetInt(GetBestScoreKey(), currentScore);
            PlayerPrefs.Save();

            bestScore = currentScore;
            return true;
        }

        bestScore = savedBestScore;
        return false;
    }

    // Only rebuild the visible timer text when its displayed value changes.
    private void RefreshTimerText(float remainingTime, bool force = false)
    {
        if (timeText == null)
            return;

        int tenths = Mathf.RoundToInt(Mathf.Max(0f, remainingTime) * 10f);

        if (force || tenths != lastDisplayedTimeTenths)
        {
            lastDisplayedTimeTenths = tenths;
            cachedTimerText = (remainingTime <= 10f ? "! " : "") + T("game.time") + "\n" +
                (tenths / 10f).ToString("F1") + " " +
                T("game.second_short");
        }

        if (timeText.text != cachedTimerText)
        {
            timeText.text = cachedTimerText;
        }
    }

    private void Update()
    {
        if (sceneLoading || initializingBoard) return;

        CheckResolutionOrLayoutChange();

        if (isPaused)
        {
            return;
        }

        // Cooldown must also tick before the player's first move.
        // The pause guard above freezes it with the rest of the game.
        if (!gameEnded && hintCooldownRemaining > 0f)
        {
            int previousSeconds = Mathf.CeilToInt(hintCooldownRemaining);
            hintCooldownRemaining = Mathf.Max(0f, hintCooldownRemaining - Time.deltaTime);
            if (Mathf.CeilToInt(hintCooldownRemaining) != previousSeconds)
            {
                UpdateHintUI();
            }
        }

        if (!gameStarted || gameEnded)
        {
            return;
        }

        elapsedTime += Time.deltaTime;

        if (IsCompetitiveMode())
        {
            return;
        }

        float remainingTime = Mathf.Max(0, timeLimit - elapsedTime);

        RefreshTimerText(remainingTime);

        if (remainingTime <= 0)
        {
            LoseGame("game.reason_time_over");
        }
    }

    private void SetupGameModeUI()
    {
        player1Score = 0;
        player2Score = 0;
        currentPlayer = 1;

        if (timeText != null)
        {
            timeText.gameObject.SetActive(true);
            timeText.raycastTarget = false;
        }

        if (moveText != null)
        {
            moveText.gameObject.SetActive(true);
            moveText.raycastTarget = false;
        }

        if (scoreText != null)
        {
            scoreText.gameObject.SetActive(true);
            scoreText.raycastTarget = false;
        }
    }

    private void UpdateCompetitiveUI()
    {
        if (!IsCompetitiveMode())
        {
            return;
        }

        if (IsBotMode())
        {
            if (timeText != null)
            {
                timeText.text = (currentPlayer == 1 ? "> " : "") + T("game.you") + "\n" + player1Score;
            }

            if (moveText != null)
            {
                moveText.text = currentPlayer == 1
                    ? T("game.turn") + "\n" + T("game.you")
                    : T("game.turn") + "\n" + T("game.bot");
            }

            if (scoreText != null)
            {
                scoreText.text = (currentPlayer == 2 ? "> " : "") + T("game.bot") + "\n" + player2Score;
            }

            return;
        }

        if (timeText != null)
        {
            timeText.text = (currentPlayer == 1 ? "> " : "") + T("game.player1") + "\n" + player1Score;
        }

        if (moveText != null)
        {
            string currentPlayerText = currentPlayer == 1
                ? T("game.player1")
                : T("game.player2");

            moveText.text = T("game.turn") + "\n" + currentPlayerText;
        }

        if (scoreText != null)
        {
            scoreText.text = (currentPlayer == 2 ? "> " : "") + T("game.player2") + "\n" + player2Score;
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

    private void RefreshLocalizedTexts()
    {
        if (LanguageManager.Instance != null)
        {
            LanguageManager.Instance.RefreshAllTexts();
        }

        if (gameOverPanel != null && gameOverPanel.activeSelf)
        {
            RefreshGameOverTexts();
        }
    }

    private string GetLocalizedDifficultyName()
    {
        if (IsEasyDifficulty())
        {
            return T("difficulty.easy") + " - 3x4";
        }

        if (IsMediumDifficulty())
        {
            return T("difficulty.medium") + " - 4x5";
        }

        if (IsVeryHardDifficulty())
        {
            return T("difficulty.very_hard") + " - 4x7";
        }

        if (IsHardDifficulty())
        {
            return T("difficulty.hard") + " - 4x6";
        }

        return GameSettings.DifficultyName;
    }

    private float PlaySound(AudioClip clip, FeedbackCue fallback)
    {
        if (appSuspended || focusLost || sceneLoading || GameSettings.IsMuted || GameSettings.SfxVolume <= 0f)
            return 0f;
        if (audioSource && audioSource.isActiveAndEnabled && clip)
        {
            audioSource.PlayOneShot(clip, GameSettings.SfxVolume);
            return clip.length / Mathf.Max(.01f, Mathf.Abs(audioSource.pitch));
        }
        return PlayCue(fallback);
    }

    private float PlayCue(FeedbackCue cue)
    {
        if (appSuspended || focusLost || sceneLoading || GameSettings.IsMuted ||
            GameSettings.SfxVolume <= 0f || feedbackAudioUnavailable) return 0f;
        try
        {
            if (!feedbackSource)
            {
                feedbackSource = gameObject.AddComponent<AudioSource>();
                feedbackSource.playOnAwake = false;
                feedbackSource.spatialBlend = 0f;
                if (audioSource) feedbackSource.outputAudioMixerGroup = audioSource.outputAudioMixerGroup;
            }
            if (!feedbackClips.TryGetValue(cue, out AudioClip clip))
            {
                clip = BuildFeedbackClip(cue);
                feedbackClips.Add(cue, clip);
            }
            if (!clip) return 0f;
            feedbackSource.PlayOneShot(clip, Mathf.Clamp01(GameSettings.SfxVolume) * .65f);
            return clip.length;
        }
        catch (System.Exception ex)
        {
            feedbackAudioUnavailable = true;
            Debug.LogWarning("MemoryMZ feedback audio unavailable: " + ex.Message);
            return 0f;
        }
    }

    // Fixed original motifs, no gameplay RNG, no streaming or per-frame allocations.
    private static AudioClip BuildFeedbackClip(FeedbackCue cue)
    {
        float[] notes;
        float noteDuration = .065f;
        switch (cue)
        {
            case FeedbackCue.Deal: notes = new[] { 330f, 440f, 550f }; noteDuration = .045f; break;
            case FeedbackCue.Flip: notes = new[] { 510f }; noteDuration = .045f; break;
            case FeedbackCue.Match: notes = new[] { 523f, 784f }; break;
            case FeedbackCue.Mismatch: notes = new[] { 330f, 220f }; break;
            case FeedbackCue.Countdown: notes = new[] { 660f }; break;
            case FeedbackCue.Go: notes = new[] { 660f, 880f }; break;
            case FeedbackCue.Hint: notes = new[] { 440f, 660f, 880f }; noteDuration = .055f; break;
            case FeedbackCue.Win: notes = new[] { 523f, 659f, 784f, 1047f }; break;
            case FeedbackCue.Lose: notes = new[] { 392f, 330f, 262f }; noteDuration = .085f; break;
            case FeedbackCue.Draw: notes = new[] { 440f, 440f }; noteDuration = .085f; break;
            case FeedbackCue.Record: notes = new[] { 659f, 880f, 1047f }; break;
            default: notes = new[] { 784f, 988f, 1175f }; break;
        }
        const int rate = 22050;
        int length = Mathf.RoundToInt(rate * noteDuration);
        float[] samples = new float[length * notes.Length];
        for (int n = 0; n < notes.Length; n++)
        {
            for (int i = 0; i < length; i++)
            {
                float t = i / (float)rate;
                float envelope = Mathf.Clamp01(t / .005f) * Mathf.Clamp01((length - 1 - i) / (rate * .018f));
                float phase = 2f * Mathf.PI * notes[n] * t;
                samples[n * length + i] = .20f * envelope * (.8f * Mathf.Sin(phase) + .2f * Mathf.Sin(phase * 3f));
            }
        }
        AudioClip clip = AudioClip.Create("MemoryMZ_" + cue, samples.Length, 1, rate, false);
        if (!clip || !clip.SetData(samples, 0))
        {
            if (clip) Destroy(clip);
            return null;
        }
        return clip;
    }

    private IEnumerator PlayResultExtras(float delay, bool record, bool achievement)
    {
        int epoch = feedbackEpoch;
        if (delay > 0f) yield return new WaitForSecondsRealtime(delay + .08f);
        if (epoch != feedbackEpoch || sceneLoading || !gameEnded || appSuspended || focusLost) yield break;
        if (record)
        {
            float length = PlayCue(FeedbackCue.Record);
            if (length > 0f) yield return new WaitForSecondsRealtime(length + .08f);
        }
        if (achievement && epoch == feedbackEpoch && !sceneLoading && gameEnded && !appSuspended && !focusLost)
            PlayCue(FeedbackCue.Achievement);
    }

    private enum HapticCue { Flip, Match, Mismatch, Go, Win }

    private void VibrateFeedback(HapticCue cue)
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (!GameSettings.VibrationEnabled || appSuspended || focusLost || isPaused || sceneLoading) return;
        bool systemAllows = false;
        try
        {
            using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
            {
                if (activity == null) return;
                using (var resolver = activity.Call<AndroidJavaObject>("getContentResolver"))
                using (var settings = new AndroidJavaClass("android.provider.Settings$System"))
                {
                    if (settings.CallStatic<int>("getInt", resolver, "haptic_feedback_enabled", 1) == 0) return;
                    systemAllows = true;
                }
                using (var vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator"))
                using (var effectClass = new AndroidJavaClass("android.os.VibrationEffect"))
                {
                    if (vibrator == null || !vibrator.Call<bool>("hasVibrator")) return;
                    if (activity.Call<int>("checkSelfPermission", "android.permission.VIBRATE") != 0)
                        throw new System.InvalidOperationException("VIBRATE permission missing from Android manifest.");
                    long[] pattern = cue == HapticCue.Mismatch ? new long[] { 0, 22, 55, 22 } :
                        cue == HapticCue.Win ? new long[] { 0, 35, 65, 50, 70, 75 } : null;
                    long duration = cue == HapticCue.Flip ? 12L : cue == HapticCue.Go ? 25L : 32L;
                    using (var effect = pattern != null
                        ? effectClass.CallStatic<AndroidJavaObject>("createWaveform", pattern, -1)
                        : effectClass.CallStatic<AndroidJavaObject>("createOneShot", duration, -1))
                    {
                        vibrator.Call("vibrate", effect);
                        hapticPlayed = true;
                    }
                }
            }
        }
        catch (System.Exception ex)
        {
            // Unity detects this API and adds VIBRATE to its generated manifest.
            // Do not repeat a fallback if the device/bridge fails on later events.
            if (!hapticWarningLogged)
            {
                hapticWarningLogged = true;
                Debug.LogWarning("MemoryMZ native haptics unavailable: " + ex.Message);
                if (systemAllows)
                    try { Handheld.Vibrate(); hapticPlayed = true; } catch (System.Exception) { }
            }
        }
#endif
    }

    private void StopFeedback()
    {
        feedbackEpoch++;
        if (feedbackSource) feedbackSource.Stop();
#if UNITY_ANDROID && !UNITY_EDITOR
        if (!hapticPlayed) return;
        hapticPlayed = false;
        try
        {
            using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
            {
                if (activity == null) return;
                using (var vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator"))
                    if (vibrator != null) vibrator.Call("cancel");
            }
        }
        catch (System.Exception) { }
#endif
    }

    private void StopBotTurnCoroutine()
    {
        if (botTurnCoroutine != null)
        {
            StopCoroutine(botTurnCoroutine);
            botTurnCoroutine = null;
        }
    }

    private void TriggerBotTurn()
    {
        StopBotTurnCoroutine();
        if (IsBotMode() && currentPlayer == 2 && !gameEnded && gameStarted && !isPaused)
        {
            botTurnCoroutine = StartCoroutine(BotTurn());
        }
    }

    private void CleanBotMemory()
    {
        if (botMemory == null) return;

        botKeysToRemove.Clear();

        foreach (var kvp in botMemory)
        {
            List<Card> cardList = kvp.Value;
            if (cardList == null)
            {
                botKeysToRemove.Add(kvp.Key);
                continue;
            }

            for (int i = cardList.Count - 1; i >= 0; i--)
            {
                Card card = cardList[i];
                if (card == null || card.IsMatched)
                    cardList.RemoveAt(i);
            }

            if (cardList.Count == 0)
            {
                botKeysToRemove.Add(kvp.Key);
            }
        }

        foreach (int key in botKeysToRemove)
        {
            botMemory.Remove(key);
        }
        botKeysToRemove.Clear();
    }

    private void RemoveFromBotMemory(Card card)
    {
        if (card == null || botMemory == null) return;

        if (botMemory.TryGetValue(card.id, out List<Card> list))
        {
            list.Remove(card);
            if (list.Count == 0)
            {
                botMemory.Remove(card.id);
            }
        }
    }

    private void RememberCard(Card card)
    {
        if (!IsBotMode()) return;
        if (card == null || card.IsMatched) return;

        CleanBotMemory();

        if (!botMemory.TryGetValue(card.id, out List<Card> remembered))
        {
            remembered = new List<Card>(2);
            botMemory.Add(card.id, remembered);
        }

        if (!remembered.Contains(card))
        {
            remembered.Add(card);
        }
    }

    private bool ShouldBotUseMemory()
    {
        if (!IsBotMode())
        {
            return false;
        }

        return Random.value < GetBotMemoryChance();
    }

    private float GetBotMemoryChance()
    {
        if (IsEasyDifficulty())
        {
            return 0f;
        }

        if (IsMediumDifficulty())
        {
            return 0.45f;
        }

        if (IsVeryHardDifficulty())
        {
            return 0.95f;
        }

        if (IsHardDifficulty())
        {
            return 0.75f;
        }

        return 0.5f;
    }

    private float GetBotThinkDelay()
    {
        if (IsEasyDifficulty())
        {
            return 1.1f;
        }

        if (IsMediumDifficulty())
        {
            return 0.9f;
        }

        if (IsVeryHardDifficulty())
        {
            return 0.45f;
        }

        if (IsHardDifficulty())
        {
            return 0.65f;
        }

        return 0.8f;
    }

    private float GetBotSecondCardDelay()
    {
        if (IsEasyDifficulty())
        {
            return 0.7f;
        }

        if (IsMediumDifficulty())
        {
            return 0.55f;
        }

        if (IsVeryHardDifficulty())
        {
            return 0.3f;
        }

        if (IsHardDifficulty())
        {
            return 0.4f;
        }

        return 0.5f;
    }

    private bool TryFindKnownPair(List<Card> availableCards, out Card cardA, out Card cardB)
    {
        cardA = null;
        cardB = null;

        CleanBotMemory();

        foreach (var entry in botMemory)
        {
            Card firstKnown = null;
            foreach (Card card in entry.Value)
            {
                if (card != null && !card.IsMatched && !card.IsFlipped && availableCards.Contains(card))
                {
                    if (firstKnown == null)
                    {
                        firstKnown = card;
                    }
                    else
                    {
                        cardA = firstKnown;
                        cardB = card;
                        return true;
                    }
                }
            }
        }

        return false;
    }

    private Card TryFindKnownMatchFor(Card firstCard, List<Card> availableCards)
    {
        if (firstCard == null || botMemory == null ||
            !botMemory.TryGetValue(firstCard.id, out List<Card> remembered)) return null;
        foreach (Card card in remembered)
        {
            if (card != null && card != firstCard && !card.IsMatched && !card.IsFlipped && availableCards.Contains(card))
            {
                return card;
            }
        }

        return null;
    }

    private void CheckResolutionOrLayoutChange()
    {
        if (boardParent == null) return;
        RectTransform boardRect = boardParent as RectTransform;
        if (boardRect == null) return;

        float currentWidth = boardRect.rect.width;
        float currentHeight = boardRect.rect.height;

        if (Mathf.Abs(currentWidth - lastBoardWidth) > 1f ||
            Mathf.Abs(currentHeight - lastBoardHeight) > 1f ||
            lastRows != rows ||
            lastColumns != columns || lastPhoneLayout != UsesPhoneLayout)
        {
            ApplyGridLayout();
        }
    }

    private void ApplyGridLayout()
    {
        if (boardParent == null)
        {
            Debug.LogError("boardParent (Board Parent) atanmamış veya bulunamadı!");
            return;
        }

        if (boardGrid == null)
        {
            boardGrid = boardParent.GetComponent<GridLayoutGroup>();
        }

        if (boardGrid == null)
        {
            Debug.LogError("Board üzerinde GridLayoutGroup bulunamadı!");
            return;
        }

        RectTransform boardRect = boardParent as RectTransform;

        if (boardRect == null)
        {
            Debug.LogError("Board üzerinde RectTransform bulunamadı!");
            return;
        }

        if (rows <= 0 || columns <= 0)
        {
            return;
        }

        // Kart alanının boyutlarını yerel olarak güncelle.
        boardRect.ForceUpdateRectTransforms();

        if (boardRect.rect.width <= 0f || boardRect.rect.height <= 0f)
        {
            Canvas.ForceUpdateCanvases();
        }

        float width = boardRect.rect.width;
        float height = boardRect.rect.height;

        if (width <= 0f || height <= 0f)
        {
            if (deferredLayoutCoroutine == null)
            {
                deferredLayoutCoroutine = StartCoroutine(DeferredApplyGridLayout());
            }
            return;
        }

        lastBoardWidth = width;
        lastBoardHeight = height;
        lastRows = rows;
        lastColumns = columns;
        bool phone = UsesPhoneLayout;
        lastPhoneLayout = phone;

        boardGrid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        boardGrid.constraintCount = columns;
        boardGrid.childAlignment = TextAnchor.MiddleCenter;

        float padX = boardGrid.padding.left + boardGrid.padding.right;
        float padY = boardGrid.padding.top + boardGrid.padding.bottom;
        float spacingVal = (rows * columns <= 16) ? 18f : 14f;
        if (phone)
        {
            // Scale spacing to the actual limiting axis of this board.
            float slot = Mathf.Min((width - padX) / columns, (height - padY) / rows);
            spacingVal = Mathf.Clamp(slot * .075f, 4f, 14f);
        }
        boardGrid.spacing = new Vector2(spacingVal, spacingVal);

        float availableWidth = width - padX - ((columns - 1) * boardGrid.spacing.x);
        float availableHeight = height - padY - ((rows - 1) * boardGrid.spacing.y);

        if (availableWidth <= 0f || availableHeight <= 0f)
        {
            return;
        }

        float cellWidth = availableWidth / columns;
        float cellHeight = availableHeight / rows;

        float calculatedSize = Mathf.Min(cellWidth, cellHeight);
        float maxCellSize = (rows * columns <= 12) ? 170f : 150f;
        // Mobile can use the available area instead of the desktop size cap.
        float finalSize = phone ? Mathf.Floor(calculatedSize) : Mathf.Min(calculatedSize, maxCellSize);

        if (finalSize > 0f)
        {
            boardGrid.cellSize = new Vector2(finalSize, finalSize);
        }
    }

    private IEnumerator DeferredApplyGridLayout()
    {
        yield return null;
        deferredLayoutCoroutine = null;
        ApplyGridLayout();
    }

    private void SelectCardTheme()
    {
        switch (GameSettings.SelectedCardTheme)
        {
            case CardTheme.Animals:
                activeSprites = animalSprites;
                break;

            case CardTheme.Fruits:
                activeSprites = fruitSprites;
                break;

            case CardTheme.Emojis:
                activeSprites = emojiSprites;
                break;

            case CardTheme.Shapes:
            default:
                activeSprites = shapeSprites;
                break;
        }

        if (activeSprites == null)
        {
            Debug.LogError("Aktif kart teması bulunamadı!");
        }
    }

    // B2: presentation-only query; it does not start a turn or mutate game state.
    public bool CanShowCardInteraction(Card card)
    {
        return card && !card.IsMatched && !card.IsFlipped &&
            !sceneLoading && !initializingBoard && !b1Preparing && !appSuspended && !focusLost &&
            !isPaused && !inputLocked && !hintActive && !gameEnded &&
            !(IsBotMode() && currentPlayer == 2);
    }

    public void OnCardClicked(Card card)
    {
        if (sceneLoading || initializingBoard || b1Preparing || appSuspended || focusLost) return;

        if (isPaused) return;
        if (inputLocked) return;
        if (hintActive) return;
        if (card == null) return;
        if (card.IsMatched) return;
        if (card.IsFlipped) return;
        if (gameEnded) return;

        if (IsBotMode() && currentPlayer == 2)
        {
            return;
        }

        if (!gameStarted)
        {
            StartGame();
        }

        card.ShowFront();
        PlaySound(flipSound, FeedbackCue.Flip);
        VibrateFeedback(HapticCue.Flip);
        RememberCard(card);

        if (first == null)
        {
            first = card;
            return;
        }

        second = card;
        inputLocked = true;

        moveCount++;

        if (!IsCompetitiveMode() && moveText != null)
        {
            moveText.text = T("game.moves") + $"\n{moveCount}/{moveLimit}";
        }

        StartCoroutine(CheckMatch());
    }

    private void StartGame()
    {
        gameStarted = true;
        gameEnded = false;

        elapsedTime = 0f;
        moveCount = 0;
        score = 0;
        isNewBestScore = false;

        UpdateAllUI();

        Debug.Log("Oyun başladı");
    }

    private IEnumerator CheckMatch()
    {
        if (first == null || second == null)
        {
            first = null;
            second = null;
            inputLocked = false;
            yield break;
        }

        yield return new WaitForSeconds(0.25f);

        while (isPaused && !gameEnded && !sceneLoading) yield return null;
        if (gameEnded) yield break;

        if (first.id == second.id)
        {
            PlaySound(matchSound, FeedbackCue.Match);
            if (HumanTurn) VibrateFeedback(HapticCue.Match);

            first.SetMatched();
            second.SetMatched();

            RemoveFromBotMemory(first);
            RemoveFromBotMemory(second);

            matchedPairs++;

            if (IsCompetitiveMode())
            {
                if (currentPlayer == 1)
                {
                    player1Score++;
                }
                else
                {
                    player2Score++;
                }

                UpdateCompetitiveUI();
            }

            if (matchedPairs >= totalPairs)
            {
                yield return new WaitForSeconds(0.4f);
                while (isPaused && !gameEnded && !sceneLoading) yield return null;
                if (gameEnded || sceneLoading) yield break;
                EndGame();
                yield break;
            }
        }
        else
        {
            wrongMatchCount++;

            PlaySound(mismatchSound, FeedbackCue.Mismatch);
            if (HumanTurn) VibrateFeedback(HapticCue.Mismatch);
            first.SetMismatchIndicator();
            second.SetMismatchIndicator();

            yield return WaitWithMismatchShake();

            while (isPaused && !gameEnded && !sceneLoading) yield return null;
            if (gameEnded) yield break;

            if (first != null)
            {
                first.ShowBack();
            }

            if (second != null)
            {
                second.ShowBack();
            }

            if (IsCompetitiveMode())
            {
                currentPlayer = currentPlayer == 1 ? 2 : 1;
                UpdateCompetitiveUI();
            }
        }

        if (!IsCompetitiveMode() && moveCount >= moveLimit && matchedPairs < totalPairs)
        {
            LoseGame("game.reason_move_over");
            yield break;
        }

        first = null;
        second = null;

        if (IsBotMode() && currentPlayer == 2)
        {
            inputLocked = true;
        }
        else
        {
            inputLocked = false;
        }

        if (IsBotMode() && currentPlayer == 2 && !gameEnded)
        {
            TriggerBotTurn();
        }
    }

    private IEnumerator BotTurn()
    {
        if (gameEnded || !gameStarted || isPaused || !IsBotMode() || currentPlayer != 2)
        {
            yield break;
        }

        inputLocked = true;

        yield return new WaitForSeconds(GetBotThinkDelay());

        while (isPaused && !gameEnded && !sceneLoading) yield return null;

        if (gameEnded || !gameStarted || isPaused || currentPlayer != 2)
        {
            yield break;
        }

        CleanBotMemory();

        List<Card> availableCards = botAvailableCards;
        availableCards.Clear();

        foreach (Card card in allCards)
        {
            if (card != null && !card.IsMatched && !card.IsFlipped)
            {
                availableCards.Add(card);
            }
        }

        if (availableCards.Count < 2)
        {
            availableCards.Clear();
            if (IsCompetitiveMode() && currentPlayer == 1)
            {
                inputLocked = false;
            }
            botTurnCoroutine = null;
            yield break;
        }

        Card botFirst = null;
        Card botSecond = null;

        bool usedFullKnownPair = ShouldBotUseMemory() && TryFindKnownPair(availableCards, out botFirst, out botSecond);

        if (!usedFullKnownPair)
        {
            int firstIndex = Random.Range(0, availableCards.Count);
            botFirst = availableCards[firstIndex];
            availableCards.RemoveAt(firstIndex);

            if (ShouldBotUseMemory())
            {
                Card knownMatch = TryFindKnownMatchFor(botFirst, availableCards);
                if (knownMatch != null)
                {
                    botSecond = knownMatch;
                }
            }

            if (botSecond == null)
            {
                int secondIndex = Random.Range(0, availableCards.Count);
                botSecond = availableCards[secondIndex];
            }
        }

        // No references in the reusable buffer are needed across coroutine yields.
        availableCards.Clear();

        if (botFirst == null || botSecond == null || botFirst == botSecond)
        {
            if (IsCompetitiveMode() && currentPlayer == 1)
            {
                inputLocked = false;
            }
            botTurnCoroutine = null;
            yield break;
        }

        first = botFirst;
        first.ShowFront();
        PlaySound(flipSound, FeedbackCue.Flip);
        RememberCard(first);

        yield return new WaitForSeconds(GetBotSecondCardDelay());

        while (isPaused && !gameEnded && !sceneLoading) yield return null;

        if (gameEnded || !gameStarted || isPaused || currentPlayer != 2)
        {
            botTurnCoroutine = null;
            yield break;
        }

        second = botSecond;
        second.ShowFront();
        PlaySound(flipSound, FeedbackCue.Flip);
        RememberCard(second);

        moveCount++;

        botTurnCoroutine = null;
        yield return StartCoroutine(CheckMatch());
    }

    private void CheckAchievements()
    {
        unlockedAchievementText = "";

        bool playerHasWin =
            !IsCompetitiveMode() ||
            (IsBotMode() && player1Score > player2Score) ||
            (IsTwoPlayerMode() && player1Score != player2Score);

        if (!playerHasWin)
        {
            return;
        }

        TryUnlockAchievement(AchievementManager.FirstWin);

        int totalWinCount = AchievementManager.RegisterWin();

        if (totalWinCount >= 5)
        {
            TryUnlockAchievement(AchievementManager.FifthWin);
        }

        if (!IsCompetitiveMode())
        {
            int usedHints = Mathf.Max(0, initialHintCount - hintCount);
            float remainingTime = Mathf.Max(0f, timeLimit - elapsedTime);

            if (usedHints == 0)
            {
                TryUnlockAchievement(AchievementManager.NoHintWin);
            }

            if (wrongMatchCount == 0)
            {
                TryUnlockAchievement(AchievementManager.PerfectMemory);
            }

            if (wrongMatchCount <= 2)
            {
                TryUnlockAchievement(AchievementManager.FlawlessMaster);
            }

            if (wrongMatchCount == 0 && usedHints == 0)
            {
                TryUnlockAchievement(AchievementManager.PerfectGame);
            }

            if (elapsedTime <= 30f)
            {
                TryUnlockAchievement(AchievementManager.FastPlayer);
            }

            if (remainingTime <= 5f)
            {
                TryUnlockAchievement(AchievementManager.LastBreath);
            }

            if (moveCount <= totalPairs + 1)
            {
                TryUnlockAchievement(AchievementManager.MoveMaster);
            }

            if (usedLastPairHint)
            {
                TryUnlockAchievement(AchievementManager.LastResort);
            }

            if (GameSettings.SelectedVisualTheme == VisualTheme.Dark)
            {
                TryUnlockAchievement(AchievementManager.DarkMemory);
            }

            if (!GameSettings.ShowCardsAtStart)
            {
                TryUnlockAchievement(AchievementManager.NoPreviewWin);

                if (IsHardDifficulty() || IsVeryHardDifficulty())
                {
                    TryUnlockAchievement(AchievementManager.HardPath);
                }
            }

            UnlockDifficultyAchievements();
            UnlockThemeAchievements();
        }

        if (IsBotMode() && player1Score > player2Score)
        {
            TryUnlockAchievement(AchievementManager.BeatBot);

            if (player2Score == 0)
            {
                TryUnlockAchievement(AchievementManager.FlawlessBotWin);
            }
        }

        if (IsTwoPlayerMode() && player1Score != player2Score)
        {
            TryUnlockAchievement(AchievementManager.DuelWinner);
        }
    }

    private void UnlockDifficultyAchievements()
    {
        AchievementManager.MarkDifficultyWin(GameSettings.DifficultyName);

        if (IsVeryHardDifficulty())
        {
            TryUnlockAchievement(AchievementManager.VeryHardModeConqueror);
        }
        else if (IsHardDifficulty())
        {
            TryUnlockAchievement(AchievementManager.HardModeMaster);
        }

        if (AchievementManager.HasWonAllDifficulties())
        {
            TryUnlockAchievement(AchievementManager.AllDifficultiesMaster);
        }
    }

    private void UnlockThemeAchievements()
    {
        AchievementManager.MarkThemeWin(GameSettings.SelectedCardTheme);

        bool isHardOrVeryHard = IsHardDifficulty() || IsVeryHardDifficulty();

        if (isHardOrVeryHard)
        {
            AchievementManager.MarkHardThemeWin(GameSettings.SelectedCardTheme);
        }

        if (AchievementManager.HasWonAllThemes())
        {
            TryUnlockAchievement(AchievementManager.ThemeCollector);
        }

        if (AchievementManager.HasWonAllHardThemes())
        {
            TryUnlockAchievement(AchievementManager.ThemeMaster);
        }
    }

    private void TryUnlockAchievement(string achievementKey)
    {
        bool unlockedNow = AchievementManager.UnlockAchievement(achievementKey);

        if (unlockedNow)
        {
            unlockedAchievementText += "\n" + achievementKey;
        }
    }

    private void EndGame()
    {
        gameEnded = true;
        gameStarted = false;
        inputLocked = true;
        isGameWonState = true;
        StopBotTurnCoroutine();
        CleanBotMemory();

        bool draw = IsCompetitiveMode() && player1Score == player2Score;
        bool defeat = IsBotMode() && player2Score > player1Score;
        float resultSoundLength = draw ? PlayCue(FeedbackCue.Draw) : defeat
            ? PlaySound(loseSound, FeedbackCue.Lose) : PlaySound(winSound, FeedbackCue.Win);
        if (!draw && !defeat) VibrateFeedback(HapticCue.Win);

        if (!IsCompetitiveMode())
        {
            score = CalculateFinalScore();
            isNewBestScore = SaveBestScoreIfNeeded(score);
        }
        else
        {
            score = 0;
            isNewBestScore = false;
        }

        if (!IsCompetitiveMode() && scoreText != null)
        {
            scoreText.text = T("game.score") + "\n" + score;
        }
        CheckAchievements();
        bool record = !IsCompetitiveMode() && isNewBestScore;
        bool achievement = !string.IsNullOrWhiteSpace(unlockedAchievementText);
        if (record || achievement)
            StartCoroutine(PlayResultExtras(resultSoundLength, record, achievement));

        PrepareGameOverUI();
        RefreshGameOverTexts();

        Debug.Log("Oyun bitti");
    }

    private void UpdateAchievementUI()
    {
        if (gameOverAchievementText == null) return;

        string achText = GetUnlockedAchievementResultText();
        if (!string.IsNullOrEmpty(achText))
        {
            gameOverAchievementText.text = achText;
            gameOverAchievementText.gameObject.SetActive(true);
        }
        else
        {
            gameOverAchievementText.text = "";
            gameOverAchievementText.gameObject.SetActive(false);
        }
    }

    private string GetUnlockedAchievementResultText()
    {
        if (string.IsNullOrWhiteSpace(unlockedAchievementText))
        {
            return "";
        }

        string[] lines = unlockedAchievementText.Split(new char[] { '\n', '\r' }, System.StringSplitOptions.RemoveEmptyEntries);
        List<string> achievementNames = new List<string>();

        foreach (string line in lines)
        {
            string trimmed = line.Trim();
            if (!string.IsNullOrEmpty(trimmed))
            {
                achievementNames.Add(AchievementManager.GetAchievementName(trimmed));
            }
        }

        if (achievementNames.Count == 0)
        {
            return "";
        }

        string result = T("game.new_achievement");

        int visibleCount = Mathf.Min(MaxVisibleAchievements, achievementNames.Count);

        for (int i = 0; i < visibleCount; i++)
        {
            result += "\n" + achievementNames[i];
        }

        int remainingCount = achievementNames.Count - visibleCount;

        if (remainingCount > 0)
        {
            result += "\n+" + remainingCount + " " + T("game.more_achievements");
        }

        return result;
    }

    private void PrepareGameOverUI()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
        RefreshLocalizedTexts();

        if (restartButton != null)
        {
            restartButton.SetActive(false);
        }

        if (mainMenuButton != null)
        {
            mainMenuButton.SetActive(false);
        }

        if (pauseButton != null)
        {
            pauseButton.SetActive(false);
        }

        UpdateHintUI();
    }

    // Use local rotation, not position: GridLayoutGroup controls card positions.
    // The feedback runs within the existing mismatch wait, never on top of it.
    private IEnumerator WaitWithMismatchShake()
    {
        ResetMismatchShake();
        float delay = Mathf.Max(0f, mismatchDelay);
        float duration = Mathf.Min(delay, Mathf.Max(0f, mismatchShakeDuration));
        float angle = Mathf.Max(0f, mismatchShakeAngle);
        if (!GameSettings.SpatialMotionEnabled || duration <= 0f || angle <= 0f || first == null || second == null)
        {
            yield return new WaitForSeconds(delay);
            yield break;
        }

        shakingFirst = first.transform;
        shakingSecond = second.transform;
        shakingFirstRotation = shakingFirst.localRotation;
        shakingSecondRotation = shakingSecond.localRotation;

        float elapsed = 0f;
        while (elapsed < delay && !gameEnded)
        {
            if (GameSettings.SpatialMotionEnabled && elapsed < duration)
            {
                float progress = Mathf.Clamp01(elapsed / duration);
                float envelope = (1f - progress) * (1f - progress);
                float offset = Mathf.Sin(progress * Mathf.PI * 5f) * Mathf.Min(angle, 5f) * envelope;
                if (shakingFirst != null)
                    shakingFirst.localRotation = shakingFirstRotation * Quaternion.Euler(0f, 0f, offset);
                if (shakingSecond != null)
                    shakingSecond.localRotation = shakingSecondRotation * Quaternion.Euler(0f, 0f, -offset);
            }
            else
            {
                ResetMismatchShake();
            }

            yield return null;
            elapsed += Time.deltaTime;
        }

        ResetMismatchShake();
    }

    private void ResetMismatchShake()
    {
        if (shakingFirst != null) shakingFirst.localRotation = shakingFirstRotation;
        if (shakingSecond != null) shakingSecond.localRotation = shakingSecondRotation;
        shakingFirst = null;
        shakingSecond = null;
    }

    private void LoseGame(string reasonKey)
    {
        if (gameEnded) return;

        gameEnded = true;
        gameStarted = false;
        inputLocked = true;
        isGameWonState = false;
        lastLoseReasonState = reasonKey;
        ResetMismatchShake();
        StopBotTurnCoroutine();
        CleanBotMemory();

        PlaySound(loseSound, FeedbackCue.Lose);

        score = 0;

        if (scoreText != null)
        {
            scoreText.text = T("game.score") + "\n0";
        }

        PrepareGameOverUI();
        RefreshGameOverTexts();

        Debug.Log("Oyun kaybedildi: " + T(reasonKey));
    }

    private void RefreshGameOverTexts()
    {
        if (gameOverPanel == null || !gameOverPanel.activeSelf) return;

        if (isGameWonState)
        {
            if (gameOverTitleText != null)
            {
                gameOverTitleText.text = IsCompetitiveMode() ? T("game.match_result") : T("game.won");
            }

            if (gameOverInfoText != null)
            {
                if (IsCompetitiveMode())
                {
                    string winnerText;

                    if (IsBotMode())
                    {
                        if (player1Score > player2Score) winnerText = T("game.winner") + ": " + T("game.you");
                        else if (player2Score > player1Score) winnerText = T("game.winner") + ": " + T("game.bot");
                        else winnerText = T("game.draw");
                    }
                    else
                    {
                        if (player1Score > player2Score) winnerText = T("game.winner") + ": " + T("game.player1");
                        else if (player2Score > player1Score) winnerText = T("game.winner") + ": " + T("game.player2");
                        else winnerText = T("game.draw");
                    }

                    string player1Label = IsBotMode() ? T("game.you") : T("game.player1");
                    string player2Label = IsBotMode() ? T("game.bot") : T("game.player2");

                    gameOverInfoText.text =
                        winnerText + "\n\n" +
                        player1Label + ": " + player1Score + "    " + player2Label + ": " + player2Score + "\n" +
                        T("game.difficulty") + ": " + GetLocalizedDifficultyName() + "\n" +
                        T("game.time") + ": " + elapsedTime.ToString("F1") + " " + T("game.second_short") + "  |  " +
                        T("game.moves") + ": " + moveCount;
                }
                else
                {
                    int usedHints = Mathf.Max(0, initialHintCount - hintCount);

                    var culture = System.Globalization.CultureInfo.GetCultureInfo(
                        GameSettings.SelectedLanguage == Language.English ? "en-US" : "tr-TR");
                    string recordText = "\n" + T(HudRecordStatusKey) +
                        "\n" + T("result.previous_record") + ": " +
                        (HudHadPreviousRecord ? previousBestScore.ToString("N0", culture) : "-") +
                        "  |  " + T("result.score_difference") + ": " +
                        (HudHadPreviousRecord ? HudScoreDifference.ToString("+#,0;-#,0;0", culture) : "-") +
                        "\n" + T("game.best_score") + ": " + bestScore.ToString("N0", culture);

                    gameOverInfoText.text =
                        T("game.difficulty") + ": " + GetLocalizedDifficultyName() + "\n" +
                        T("game.time") + ": " + elapsedTime.ToString("F1") + " " + T("game.second_short") + "\n" +
                        T("game.moves") + ": " + moveCount + "/" + moveLimit + "\n" +
                        T("game.used_hint") + ": " + usedHints + "\n" +
                        T("game.score") + ": " + score +
                        recordText;
                }
            }

            UpdateAchievementUI();
        }
        else
        {
            if (gameOverTitleText != null)
            {
                gameOverTitleText.text = T("game.lost");
            }

            if (gameOverInfoText != null)
            {
                int usedHints = Mathf.Max(0, initialHintCount - hintCount);
                int savedBestScore = GetBestScore();

                gameOverInfoText.text =
                    T("game.reason") + ": " + HudLoseReason + "\n" +
                    T("game.difficulty") + ": " + GetLocalizedDifficultyName() + "\n" +
                    T("game.time") + ": " + elapsedTime.ToString("F1") + " " + T("game.second_short") + "\n" +
                    T("game.moves") + ": " + moveCount + "/" + moveLimit + "\n" +
                    T("game.used_hint") + ": " + usedHints + "\n" +
                    T("game.score") + ": 0\n" +
                    T("game.best_score") + ": " + savedBestScore;
            }

            if (gameOverAchievementText != null)
            {
                gameOverAchievementText.text = "";
                gameOverAchievementText.gameObject.SetActive(false);
            }
        }
    }

    private void CreateBoard(bool resetState = true)
    {
        if (cardPrefab == null)
        {
            Debug.LogError("cardPrefab (Kart Prefab) atanmamış veya bulunamadı!");
            return;
        }

        if (boardParent == null)
        {
            Debug.LogError("boardParent (Board Parent) atanmamış veya bulunamadı!");
            return;
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        ClearBoard();
        allCards.Clear();

        int totalCards = rows * columns;
        totalPairs = totalCards / 2;

        if (activeSprites == null || activeSprites.Count < totalPairs)
        {
            Debug.LogError("Seçilen kart temasında yeterli ikon yok!");
            return;
        }

        List<int> ids = boardCardIds;
        ids.Clear();

        for (int i = 0; i < totalPairs; i++)
        {
            ids.Add(i);
            ids.Add(i);
        }

        Shuffle(ids);

        foreach (int id in ids)
        {
            Card c = Instantiate(cardPrefab, boardParent);
            c.transform.localScale = Vector3.one;
            c.Setup(id, activeSprites[id]);
            allCards.Add(c);
        }
        ids.Clear();

        if (resetState) ResetValues();

        ThemeApplier themeApplier = FindFirstObjectByType<ThemeApplier>();
        if (themeApplier != null)
        {
            themeApplier.ApplyBoardCards(allCards, pixelUI != null);
        }
        else if (pixelUI != null)
        {
            foreach (Card card in allCards) PixelUiSkin.Card(card);
        }

        if (pixelUI) pixelUI.ClearStartTurnHighlight();

        b1Preparing = true;
        inputLocked = true;
        foreach (Card card in allCards)
            if (card) card.BeginStartPreparation();
        UpdateHintUI();
        StartCoroutine(PrepareBoardAtStart());
    }

    private bool CanContinuePreparation => b1Preparing && !sceneLoading && !gameEnded;

    private IEnumerator PrepareBoardAtStart()
    {
        // All cards already occupy their final layout slots. No gameplay RNG is consumed.
        float dealDuration = DealCardDuration + Mathf.Max(0, allCards.Count - 1) * DealCardInterval;
        float elapsed = 0f;
        while (isPaused && CanContinuePreparation) yield return null;
        if (!CanContinuePreparation) yield break;
        if (GameSettings.SpatialMotionEnabled) PlayCue(FeedbackCue.Deal);
        while (GameSettings.SpatialMotionEnabled && elapsed < dealDuration && CanContinuePreparation)
        {
            for (int i = 0; i < allCards.Count; i++)
                if (allCards[i]) allCards[i].SetDealProgress((elapsed - i * DealCardInterval) / DealCardDuration);
            yield return null;
            if (!isPaused) elapsed += Time.deltaTime;
        }
        while (isPaused && CanContinuePreparation) yield return null;
        if (!CanContinuePreparation) yield break;
        foreach (Card card in allCards)
            if (card) card.SetDealProgress(1f);

        if (showCardsAtStart && GameSettings.ShowCardsAtStart &&
            GameSettings.SelectedGameMode == GameMode.SinglePlayer)
            yield return PreviewCardsAtStart();
        if (!CanContinuePreparation) yield break;

        // Skip the countdown if the presentation is unavailable, rather than
        // forcing an invisible three-second input lock on the fallback UI.
        if (pixelUI && !IsCompetitiveMode() && GameSettings.StartCountdownEnabled)
        {
            for (int step = 3; step >= 0; step--)
            {
                while (isPaused && CanContinuePreparation) yield return null;
                if (!CanContinuePreparation) yield break;
                if (!pixelUI || !pixelUI.ShowStartCountdown(step)) break;
                PlayCue(step > 0 ? FeedbackCue.Countdown : FeedbackCue.Go);
                if (step == 0) VibrateFeedback(HapticCue.Go);
                yield return new WaitForSeconds(step > 0 ? CountdownNumberDuration : CountdownGoDuration);
            }
        }
        while (isPaused && CanContinuePreparation) yield return null;
        if (!CanContinuePreparation) yield break;

        EndBoardPreparation();
        inputLocked = false;
        // StartGame() remains exclusive to the first valid card click.
        UpdateAllUI();

        if (pixelUI && IsCompetitiveMode())
            pixelUI.ShowStartTurnHighlight();
    }

    private void EndBoardPreparation()
    {
        if (!b1Preparing) return;
        b1Preparing = false;
        if (pixelUI) pixelUI.HideStartCountdown();
        foreach (Card card in allCards)
            if (card) card.EndStartPreparation();
    }

    private bool AnyCardFlipAnimating()
    {
        foreach (Card card in allCards)
            if (card && card.IsFlipAnimating) return true;
        return false;
    }

    private IEnumerator PreviewCardsAtStart()
    {

        foreach (Card card in allCards)
        {
            if (card != null && !card.IsMatched)
            {
                card.ShowFront();
            }
        }

        yield return new WaitForSeconds(previewDuration);

        // Retain the existing preview interval, but never reverse an unfinished flip.
        while (CanContinuePreparation && (isPaused || AnyCardFlipAnimating())) yield return null;
        if (!CanContinuePreparation) yield break;

        foreach (Card card in allCards)
        {
            if (card != null && !card.IsMatched)
            {
                card.ShowBack();
            }
        }

        // The countdown must not obscure any still-open preview faces.
        // Keep input locked until the whole preparation has completed.
        while (CanContinuePreparation && (isPaused || AnyCardFlipAnimating())) yield return null;
    }

    private void ResetValues()
    {
        first = null;
        second = null;
        inputLocked = false;

        matchedPairs = 0;
        wrongMatchCount = 0;
        unlockedAchievementText = "";
        usedLastPairHint = false;

        isGameWonState = false;
        lastLoseReasonState = "";

        if (gameOverAchievementText != null)
        {
            gameOverAchievementText.text = "";
            gameOverAchievementText.gameObject.SetActive(false);
        }

        elapsedTime = 0f;
        moveCount = 0;
        score = 0;
        bestScore = GetBestScore();
        previousBestScore = bestScore;
        isNewBestScore = false;

        initialHintCount = GetHintCountByDifficulty();
        hintCount = initialHintCount;
        hintActive = false;
        hintCooldownRemaining = 0f;

        gameStarted = false;
        gameEnded = false;

        player1Score = 0;
        player2Score = 0;
        currentPlayer = 1;
        StopBotTurnCoroutine();
        botAvailableCards.Clear();
        botKeysToRemove.Clear();
        if (botMemory != null)
        {
            botMemory.Clear();
        }

        UpdateAllUI();
    }

    private void UpdateAllUI()
    {
        if (IsCompetitiveMode())
        {
            UpdateCompetitiveUI();
            UpdateHintUI();
            return;
        }

        float remainingTime = Mathf.Max(0, timeLimit - elapsedTime);

        RefreshTimerText(remainingTime, true);

        if (moveText != null)
        {
            moveText.text = T("game.moves") + $"\n{moveCount}/{moveLimit}";
        }

        if (scoreText != null)
        {
            scoreText.text = T("game.score") + "\n" + score;
        }

        UpdateHintUI();
    }

    private void UpdateHintUI()
    {
        bool shouldShowHintUI =
            GameSettings.SelectedGameMode == GameMode.SinglePlayer &&
            !isPaused &&
            !gameEnded;

        if (hintButton != null)
        {
            hintButton.SetActive(shouldShowHintUI);
            Button button = hintButton.GetComponent<Button>();
            if (button != null)
            {
                button.interactable = shouldShowHintUI && hintCount > 0 &&
                    !initializingBoard && !b1Preparing && !hintActive && hintCooldownRemaining <= 0f;
            }
        }

        string hintMessage = T("game.hint") + ": " + hintCount;
        if (hintCount > 0 && hintCooldownRemaining > 0f)
        {
            hintMessage += " (" + Mathf.CeilToInt(hintCooldownRemaining) +
                " " + T("game.second_short") + ")";
        }

        if (hintButtonTMPText != null)
        {
            hintButtonTMPText.text = hintMessage;
        }

        if (hintButtonLegacyText != null)
        {
            hintButtonLegacyText.text = hintMessage;
        }
    }

    public void UseHint()
    {
        if (sceneLoading || initializingBoard || b1Preparing || appSuspended || focusLost) return;

        if (isPaused)
        {
            return;
        }

        if (GameSettings.SelectedGameMode != GameMode.SinglePlayer)
        {
            return;
        }

        if (gameEnded || inputLocked || hintActive || hintCooldownRemaining > 0f)
        {
            return;
        }

        if (hintCount <= 0)
        {
            return;
        }

        // Normalde açık kart varken ipucu çalışmasın.
        // Ancak son çift kaldıysa ve 1 kart açıksa, sadece onun eşini gösterebilir.
        if (first != null || second != null)
        {
            if (CanUseLastPairHint())
            {
                StartCoroutine(ShowLastPairHint());
            }

            return;
        }

        StartCoroutine(ShowHintPair());
    }

    private bool CanUseLastPairHint()
    {
        if (first == null || second != null)
        {
            return false;
        }

        if (first.IsMatched || !first.IsFlipped)
        {
            return false;
        }

        int unmatchedCount = 0;
        Card matchingClosedCard = null;

        foreach (Card card in allCards)
        {
            if (card == null || card.IsMatched)
            {
                continue;
            }

            unmatchedCount++;

            if (card != first && !card.IsFlipped && card.id == first.id)
            {
                matchingClosedCard = card;
            }
        }

        return unmatchedCount == 2 && matchingClosedCard != null;
    }

    private IEnumerator ShowLastPairHint()
    {
        hintActive = true;
        inputLocked = true;

        Card matchingClosedCard = null;

        foreach (Card card in allCards)
        {
            if (card == null || card.IsMatched)
            {
                continue;
            }

            if (card != first && !card.IsFlipped && card.id == first.id)
            {
                matchingClosedCard = card;
                break;
            }
        }

        if (matchingClosedCard == null)
        {
            inputLocked = false;
            hintActive = false;
            yield break;
        }

        hintCount--;
        PlayCue(FeedbackCue.Hint);
        usedLastPairHint = true;
        UpdateHintUI();

        matchingClosedCard.ShowFront();
        matchingClosedCard.ShowHintFeedback();

        yield return new WaitForSeconds(hintShowDuration);

        while (isPaused && !gameEnded && !sceneLoading) yield return null;

        if (matchingClosedCard != null && !matchingClosedCard.IsMatched)
        {
            matchingClosedCard.ShowBack();
        }

        inputLocked = false;
        hintActive = false;

        BeginHintCooldown();
    }

    private IEnumerator ShowHintPair()
    {
        hintActive = true;
        inputLocked = true;

        Card firstHintCard = null;
        Card secondHintCard = null;

        for (int i = 0; i < allCards.Count; i++)
        {
            Card currentCard = allCards[i];

            if (currentCard == null || currentCard.IsMatched || currentCard.IsFlipped)
            {
                continue;
            }

            for (int j = i + 1; j < allCards.Count; j++)
            {
                Card possiblePair = allCards[j];

                if (possiblePair == null || possiblePair.IsMatched || possiblePair.IsFlipped)
                {
                    continue;
                }

                if (currentCard.id == possiblePair.id)
                {
                    firstHintCard = currentCard;
                    secondHintCard = possiblePair;
                    break;
                }
            }

            if (firstHintCard != null && secondHintCard != null)
            {
                break;
            }
        }

        if (firstHintCard == null || secondHintCard == null)
        {
            inputLocked = false;
            hintActive = false;
            yield break;
        }

        hintCount--;
        PlayCue(FeedbackCue.Hint);
        UpdateHintUI();

        firstHintCard.ShowFront();
        secondHintCard.ShowFront();
        firstHintCard.ShowHintFeedback();
        secondHintCard.ShowHintFeedback();

        yield return new WaitForSeconds(hintShowDuration);

        while (isPaused && !gameEnded && !sceneLoading) yield return null;

        if (firstHintCard != null && !firstHintCard.IsMatched)
        {
            firstHintCard.ShowBack();
        }

        if (secondHintCard != null && !secondHintCard.IsMatched)
        {
            secondHintCard.ShowBack();
        }

        first = null;
        second = null;

        inputLocked = false;
        hintActive = false;

        BeginHintCooldown();
    }

    // Called only after a successful hint has started closing its revealed cards.
    // Do not lock card input during the cooldown or charge any additional hints.
    private void BeginHintCooldown()
    {
        hintCooldownRemaining = !gameEnded && hintCount > 0
            ? Mathf.Max(0f, hintCooldownDuration) : 0f;
        UpdateHintUI();
    }

    private void ClearBoard()
    {
        if (boardParent == null) return;

        for (int i = boardParent.childCount - 1; i >= 0; i--)
        {
            var oldCard = boardParent.GetChild(i).gameObject;
            oldCard.SetActive(false);
            Destroy(oldCard);
        }
    }

    private void Shuffle(List<int> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int j = Random.Range(i, list.Count);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        StopFeedback();
        EndBoardPreparation();
        ResetMismatchShake();
        a3BoardReady = false;
        if (isPaused) Time.timeScale = 1f;
    }

    private void OnApplicationPause(bool paused)
    {
        appSuspended = paused;
        if (paused) StopFeedback();
        ApplyBackgroundPause();
    }

    private void OnApplicationFocus(bool focused)
    {
        focusLost = !focused;
        if (!focused) StopFeedback();
        ApplyBackgroundPause();
    }

    private void ApplyBackgroundPause()
    {
        if (!a3BoardReady || sceneLoading || initializingBoard || gameEnded ||
            (!appSuspended && !focusLost)) return;
        // Never resume automatically when the application regains focus.
        if (confirmationKind != 0)
        {
            autoPaused = true;
            return;
        }
        if (!isPaused)
        {
            autoPaused = true;
            PauseGame();
        }
    }

    private void RequestConfirmation(int kind)
    {
        if (sceneLoading || initializingBoard || confirmationKind != 0) return;
        if (!pixelUI || !pixelUI.PrepareGameConfirmation())
        {
            Debug.LogWarning("Game confirmation UI unavailable. Current game preserved.");
            return;
        }
        pausedBeforeConfirmation = isPaused;
        confirmationKind = kind;
        if (!isPaused) PauseGame();
        pixelUI.RefreshGameFlowModal();
    }

    public void CancelGameConfirmation()
    {
        if (confirmationKind == 0 || sceneLoading) return;
        confirmationKind = 0;
        if (!pausedBeforeConfirmation && !autoPaused && !appSuspended && !focusLost)
            ResumeGame();
        if (pixelUI) pixelUI.RefreshGameFlowModal();
    }

    public void ConfirmGameAction()
    {
        if (confirmationKind == 0 || sceneLoading || initializingBoard) return;
        if (appSuspended || focusLost) return;
        int action = confirmationKind;
        confirmationKind = 0;
        if (action == 1) RestartGameInternal();
        else if (action == 2) GoToMainMenuInternal();
        if (pixelUI) pixelUI.RefreshGameFlowModal();
    }

    public void TogglePause()
    {
        if (sceneLoading || initializingBoard || confirmationKind != 0) return;

        if (gameEnded)
        {
            return;
        }

        if (isPaused)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }

    private void PauseGame()
    {
        StopFeedback();
        isPaused = true;
        Time.timeScale = 0f;

        if (pausePanel != null)
        {
            pausePanel.SetActive(true);
        }

        RefreshLocalizedTexts();
        UpdatePauseButtonText();
        UpdateHintUI();
    }

    private void ResumeGame()
    {
        if (appSuspended || focusLost || confirmationKind != 0) return;
        autoPaused = false;
        isPaused = false;
        Time.timeScale = 1f;

        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }

        UpdatePauseButtonText();
        UpdateHintUI();
    }

    private void UpdatePauseButtonText()
    {
        string buttonText = isPaused ? T("game.resume") : T("game.pause");

        if (pauseButtonTMPText != null)
        {
            pauseButtonTMPText.text = buttonText;
        }

        if (pauseButtonLegacyText != null)
        {
            pauseButtonLegacyText.text = buttonText;
        }
    }

    public void GoToMainMenu()
    {
        if (sceneLoading || initializingBoard || confirmationKind != 0) return;
        if (gameEnded) GoToMainMenuInternal();
        else RequestConfirmation(2);
    }

    private void GoToMainMenuInternal()
    {
        if (sceneLoading) return;

        if (!Application.CanStreamedLevelBeLoaded("MainMenu"))
        {
            Debug.LogError("MainMenu sahnesi yüklenemiyor. Build Profiles sahne listesini kontrol et.");
            return;
        }

        sceneLoading = true;
        try
        {
            if (PixelGameUI.LoadSceneWithB5Fade("MainMenu") == null)
            {
                sceneLoading = false;
                Debug.LogError("MainMenu sahnesi için yükleme başlatılamadı.");
                return;
            }
        }
        catch (System.Exception exception)
        {
            sceneLoading = false;
            Debug.LogException(exception);
            return;
        }

        // Freeze the outgoing game before restoring time for the incoming scene.
        StopAllCoroutines();
        StopFeedback();
        EndBoardPreparation();
        botTurnCoroutine = null;
        deferredLayoutCoroutine = null;
        ResetMismatchShake();
        Time.timeScale = 1f;
    }


    public void RestartGame()
    {
        if (sceneLoading || initializingBoard || confirmationKind != 0) return;
        if (gameEnded) RestartGameInternal();
        else RequestConfirmation(1);
    }

    private void RestartGameInternal()
    {
        if (sceneLoading || initializingBoard) return;
        initializingBoard = true;

        StopAllCoroutines();
        StopFeedback();
        EndBoardPreparation();
        botTurnCoroutine = null;
        deferredLayoutCoroutine = null;
        ResetMismatchShake();

        autoPaused = false;
        confirmationKind = 0;
        isPaused = false;
        Time.timeScale = 1f;

        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }

        if (pauseButton != null)
        {
            pauseButton.SetActive(true);
        }

        UpdatePauseButtonText();

        if (restartButton != null)
        {
            restartButton.SetActive(true);
        }

        if (mainMenuButton != null)
        {
            mainMenuButton.SetActive(true);
        }

        SetupGameModeUI();
        ApplyGridLayout();
        CreateBoard();
        initializingBoard = false;
        ApplyBackgroundPause();
        UpdateHintUI();
    }
}
