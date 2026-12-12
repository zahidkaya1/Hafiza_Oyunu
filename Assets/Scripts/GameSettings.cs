using UnityEngine;

public enum GameMode
{
    SinglePlayer,
    TwoPlayer,
    Bot
}

public enum CardTheme
{
    Shapes,
    Animals,
    Fruits,
    Emojis
}

public enum VisualTheme
{
    Light,
    Dark
}

public enum Language
{
    Turkish,
    English
}

public static class GameSettings
{
    public static GameMode SelectedGameMode = GameMode.SinglePlayer;

    // Last launched match, not the currently browsed menu selection.
    private const string LastModeKey = "LastPlayedGameMode";
    private const string LastDifficultyKey = "LastPlayedDifficultyIndex";
    public static GameMode LastPlayedMode
    {
        get
        {
            int raw = PlayerPrefs.GetInt(LastModeKey, (int)GameMode.SinglePlayer);
            return System.Enum.IsDefined(typeof(GameMode), raw)
                ? (GameMode)raw : GameMode.SinglePlayer;
        }
    }
    public static int LastPlayedDifficultyIndex
    {
        get
        {
            int raw = PlayerPrefs.GetInt(LastDifficultyKey, 1);
            return raw >= 0 && raw < 4 ? raw : 1;
        }
    }
    public static bool HasLastPlayedGame => PlayerPrefs.HasKey(LastModeKey) && PlayerPrefs.HasKey(LastDifficultyKey);

    public static void RememberPlayedGame(GameMode mode, int difficultyIndex)
    {
        if (!System.Enum.IsDefined(typeof(GameMode), mode) || difficultyIndex < 0 || difficultyIndex > 3) return;
        PlayerPrefs.SetInt(LastModeKey, (int)mode);
        PlayerPrefs.SetInt(LastDifficultyKey, difficultyIndex);
        PlayerPrefs.Save();
    }

    public static int Rows = 4;
    public static int Columns = 5;
    public static string DifficultyName = "Orta - 4x5";

    public static float TimeLimit = 70f;
    public static int MoveLimit = 30;

    public static Language SelectedLanguage = Language.Turkish;

    public static CardTheme SelectedCardTheme = CardTheme.Shapes;
    public static VisualTheme SelectedVisualTheme = VisualTheme.Dark;

    public static float MasterVolume = 1f;
    public static bool IsMuted = false;
    public static bool TooltipsEnabled = true;
    public static bool VibrationEnabled = true;
    public static bool AnimationsEnabled = true;
    public static bool VisualEffectsEnabled = true;
    public static bool ReducedMotion = false;
    public static bool StartCountdownEnabled = true;

    // Reduced motion keeps gentle opacity transitions, but removes spatial motion.
    public static bool SpatialMotionEnabled => AnimationsEnabled && !ReducedMotion;
    public static bool ShowVibrationPreference
    {
        get
        {
#if UNITY_ANDROID
            return true; // Also allows preference testing in the Android-target Editor.
#else
            return false;
#endif
        }
    }
    public static bool HideLockedAchievementDescriptions = false;
    public static float MusicVolume = 0.8f;
    public static float SfxVolume = 0.8f;
    public static bool IsFullscreen = false;

    // Tek kişilik modda oyun başında kartlar kısa süre gösterilsin mi?
    public static bool ShowCardsAtStart = true;

    public static void LoadSettings()
    {
        bool wasCorrupted = false;

        wasCorrupted |= LoadEnumSetting("CardTheme", CardTheme.Shapes, out SelectedCardTheme);
        wasCorrupted |= LoadEnumSetting("VisualTheme", VisualTheme.Dark, out SelectedVisualTheme);

        wasCorrupted |= LoadFloatSetting("MasterVolume", 1f, out MasterVolume);
        wasCorrupted |= LoadBoolSetting("IsMuted", false, out IsMuted);
        wasCorrupted |= LoadBoolSetting("TooltipsEnabled", true, out TooltipsEnabled);
        wasCorrupted |= LoadBoolSetting("VibrationEnabled", true, out VibrationEnabled);
        wasCorrupted |= LoadBoolSetting("AnimationsEnabled", true, out AnimationsEnabled);
        wasCorrupted |= LoadBoolSetting("VisualEffectsEnabled", true, out VisualEffectsEnabled);
        wasCorrupted |= LoadBoolSetting("ReducedMotion", false, out ReducedMotion);
        wasCorrupted |= LoadBoolSetting("StartCountdownEnabled", true, out StartCountdownEnabled);
        wasCorrupted |= LoadBoolSetting("HideLockedAchievementDescriptions", false, out HideLockedAchievementDescriptions);
        wasCorrupted |= LoadFloatSetting("MusicVolume", 0.8f, out MusicVolume);
        wasCorrupted |= LoadFloatSetting("SfxVolume", 0.8f, out SfxVolume);

        wasCorrupted |= LoadBoolSetting("Fullscreen", false, out IsFullscreen);
        ApplyDisplayMode(IsFullscreen);

        wasCorrupted |= LoadBoolSetting("ShowCardsAtStart", true, out ShowCardsAtStart);

        if (PlayerPrefs.HasKey("UseTopRightSettingsButton"))
        {
            PlayerPrefs.DeleteKey("UseTopRightSettingsButton");
            wasCorrupted = true;
        }

        wasCorrupted |= LoadEnumSetting("Language", Language.Turkish, out SelectedLanguage);

        ApplyMasterAudio();

        if (wasCorrupted)
        {
            PlayerPrefs.Save();
        }
    }

    private static bool LoadBoolSetting(string key, bool defaultValue, out bool resultValue)
    {
        int rawVal = PlayerPrefs.GetInt(key, defaultValue ? 1 : 0);
        if (rawVal == 0 || rawVal == 1)
        {
            resultValue = rawVal == 1;
            return false;
        }

        resultValue = defaultValue;
        PlayerPrefs.SetInt(key, defaultValue ? 1 : 0);
        return true;
    }

    private static bool LoadFloatSetting(string key, float defaultValue, out float resultValue)
    {
        float rawVal = PlayerPrefs.GetFloat(key, defaultValue);
        if (float.IsNaN(rawVal) || float.IsInfinity(rawVal))
        {
            resultValue = Mathf.Clamp01(defaultValue);
            PlayerPrefs.SetFloat(key, resultValue);
            return true;
        }

        float clampedVal = Mathf.Clamp01(rawVal);
        resultValue = clampedVal;

        if (Mathf.Abs(clampedVal - rawVal) > 0.0001f)
        {
            PlayerPrefs.SetFloat(key, clampedVal);
            return true;
        }

        return false;
    }

    private static bool LoadEnumSetting<T>(string key, T defaultValue, out T resultValue) where T : System.Enum
    {
        int rawVal = PlayerPrefs.GetInt(key, System.Convert.ToInt32(defaultValue));
        if (System.Enum.IsDefined(typeof(T), rawVal))
        {
            resultValue = (T)System.Enum.ToObject(typeof(T), rawVal);
            return false;
        }

        resultValue = defaultValue;
        PlayerPrefs.SetInt(key, System.Convert.ToInt32(defaultValue));
        return true;
    }

    public static void SetCardTheme(CardTheme theme)
    {
        SelectedCardTheme = theme;
        PlayerPrefs.SetInt("CardTheme", (int)theme);
        PlayerPrefs.Save();
    }

    public static void SetVisualTheme(VisualTheme theme)
    {
        SelectedVisualTheme = theme;
        PlayerPrefs.SetInt("VisualTheme", (int)theme);
        PlayerPrefs.Save();
    }

    public static void ApplyMasterAudio()
    {
        AudioListener.volume = IsMuted ? 0f : Mathf.Clamp01(MasterVolume);
    }

    public static void SetMasterVolume(float volume)
    {
        if (float.IsNaN(volume) || float.IsInfinity(volume)) return;
        MasterVolume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat("MasterVolume", MasterVolume);
        PlayerPrefs.Save();
        ApplyMasterAudio();
    }

    public static void SetMuted(bool muted)
    {
        IsMuted = muted;
        PlayerPrefs.SetInt("IsMuted", muted ? 1 : 0);
        PlayerPrefs.Save();
        ApplyMasterAudio();
    }

    public static void SetAnimationsEnabled(bool enabled)
    {
        AnimationsEnabled = enabled;
        PlayerPrefs.SetInt("AnimationsEnabled", enabled ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static void SetVisualEffectsEnabled(bool enabled)
    {
        VisualEffectsEnabled = enabled;
        PlayerPrefs.SetInt("VisualEffectsEnabled", enabled ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static void SetReducedMotion(bool enabled)
    {
        ReducedMotion = enabled;
        PlayerPrefs.SetInt("ReducedMotion", enabled ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static void SetStartCountdownEnabled(bool enabled)
    {
        StartCountdownEnabled = enabled;
        PlayerPrefs.SetInt("StartCountdownEnabled", enabled ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static void SetVibrationEnabled(bool enabled)
    {
        VibrationEnabled = enabled;
        PlayerPrefs.SetInt("VibrationEnabled", enabled ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static void SetTooltipsEnabled(bool enabled)
    {
        TooltipsEnabled = enabled;
        PlayerPrefs.SetInt("TooltipsEnabled", enabled ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static void SetHideLockedAchievementDescriptions(bool hidden)
    {
        HideLockedAchievementDescriptions = hidden;
        PlayerPrefs.SetInt("HideLockedAchievementDescriptions", hidden ? 1 : 0);
        PlayerPrefs.Save();
    }

    // Explicit preference allowlist: never delete scores or achievement data.
    public static void ResetPreferences()
    {
        string[] keys = {
            "CardTheme", "VisualTheme", "MusicVolume", "SfxVolume",
            "MasterVolume", "IsMuted", "TooltipsEnabled", "Fullscreen", "VibrationEnabled",
            "ShowCardsAtStart", "UseTopRightSettingsButton", "Language", "HideLockedAchievementDescriptions",
            "AnimationsEnabled", "VisualEffectsEnabled", "ReducedMotion", "StartCountdownEnabled"
        };
        foreach (string key in keys) PlayerPrefs.DeleteKey(key);
        PerformanceManager.ResetPreferences();
        PlayerPrefs.Save();
        LoadSettings();
    }

    public static void SetMusicVolume(float volume)
    {
        MusicVolume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat("MusicVolume", MusicVolume);
        PlayerPrefs.Save();
    }

    public static void SetSfxVolume(float volume)
    {
        SfxVolume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat("SfxVolume", SfxVolume);
        PlayerPrefs.Save();
    }

    public static Vector2Int GetNativeDisplayResolution()
    {
        int width = Display.main.systemWidth;
        int height = Display.main.systemHeight;

        if (width <= 0 || height <= 0)
        {
            width = Screen.currentResolution.width;
            height = Screen.currentResolution.height;
        }

        if (width <= 0 || height <= 0)
        {
            width = 1920;
            height = 1080;
        }

        return new Vector2Int(width, height);
    }

    private static void ApplyDisplayMode(bool enabled)
    {
        if (Application.isMobilePlatform)
        {
            Screen.autorotateToPortrait = false;
            Screen.autorotateToPortraitUpsideDown = false;
            Screen.autorotateToLandscapeLeft = true;
            Screen.autorotateToLandscapeRight = true;
            Screen.orientation = ScreenOrientation.AutoRotation;
            return;
        }
        if (enabled)
        {
            Vector2Int nativeRes = GetNativeDisplayResolution();
            Screen.SetResolution(nativeRes.x, nativeRes.y, FullScreenMode.FullScreenWindow);
        }
        else
        {
            Screen.SetResolution(1280, 720, FullScreenMode.Windowed);
        }
    }

    public static void SetFullscreen(bool enabled)
    {
        IsFullscreen = enabled;
        ApplyDisplayMode(enabled);

        PlayerPrefs.SetInt("Fullscreen", enabled ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static void SetShowCardsAtStart(bool enabled)
    {
        ShowCardsAtStart = enabled;
        PlayerPrefs.SetInt("ShowCardsAtStart", enabled ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static void SetLanguage(Language language)
    {
        SelectedLanguage = language;
        PlayerPrefs.SetInt("Language", (int)language);
        PlayerPrefs.Save();
    }

}
