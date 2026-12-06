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

    public static int Rows = 4;
    public static int Columns = 4;
    public static string DifficultyName = "Orta - 4x4";

    public static float TimeLimit = 80f;
    public static int MoveLimit = 30;

    public static Language SelectedLanguage = Language.Turkish;

    public static CardTheme SelectedCardTheme = CardTheme.Shapes;
    public static VisualTheme SelectedVisualTheme = VisualTheme.Light;

    public static float MusicVolume = 0.8f;
    public static float SfxVolume = 0.8f;
    public static bool IsFullscreen = false;

    // Tek kişilik modda oyun başında kartlar kısa süre gösterilsin mi?
    public static bool ShowCardsAtStart = true;
    public static bool UseTopRightSettingsButton = true;

    public static void LoadSettings()
    {
        bool wasCorrupted = false;

        wasCorrupted |= LoadEnumSetting("CardTheme", CardTheme.Shapes, out SelectedCardTheme);
        wasCorrupted |= LoadEnumSetting("VisualTheme", VisualTheme.Light, out SelectedVisualTheme);

        wasCorrupted |= LoadFloatSetting("MusicVolume", 0.8f, out MusicVolume);
        wasCorrupted |= LoadFloatSetting("SfxVolume", 0.8f, out SfxVolume);

        wasCorrupted |= LoadBoolSetting("Fullscreen", false, out IsFullscreen);
        ApplyDisplayMode(IsFullscreen);

        wasCorrupted |= LoadBoolSetting("ShowCardsAtStart", true, out ShowCardsAtStart);
        wasCorrupted |= LoadBoolSetting("UseTopRightSettingsButton", true, out UseTopRightSettingsButton);

        wasCorrupted |= LoadEnumSetting("Language", Language.Turkish, out SelectedLanguage);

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

    public static void SetUseTopRightSettingsButton(bool enabled)
    {
        UseTopRightSettingsButton = enabled;
        PlayerPrefs.SetInt("UseTopRightSettingsButton", enabled ? 1 : 0);
        PlayerPrefs.Save();
    }
    public static void SetLanguage(Language language)
    {
        SelectedLanguage = language;
        PlayerPrefs.SetInt("Language", (int)language);
        PlayerPrefs.Save();
    }

}
