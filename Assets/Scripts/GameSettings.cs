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

    // Tek kiþilik modda oyun baþýnda kartlar kýsa süre gösterilsin mi?
    public static bool ShowCardsAtStart = true;
    public static bool UseTopRightSettingsButton = true;

    public static void LoadSettings()
    {
        SelectedCardTheme = (CardTheme)PlayerPrefs.GetInt("CardTheme", (int)CardTheme.Shapes);
        SelectedVisualTheme = (VisualTheme)PlayerPrefs.GetInt("VisualTheme", (int)VisualTheme.Light);

        MusicVolume = PlayerPrefs.GetFloat("MusicVolume", 0.8f);
        SfxVolume = PlayerPrefs.GetFloat("SfxVolume", 0.8f);

        IsFullscreen = PlayerPrefs.GetInt("Fullscreen", 0) == 1;
        Screen.fullScreen = IsFullscreen;

        ShowCardsAtStart = PlayerPrefs.GetInt("ShowCardsAtStart", 1) == 1;
        UseTopRightSettingsButton = PlayerPrefs.GetInt("UseTopRightSettingsButton", 1) == 1;

        SelectedLanguage = (Language)PlayerPrefs.GetInt("Language", (int)Language.Turkish);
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

    public static void SetFullscreen(bool enabled)
    {
        IsFullscreen = enabled;
        Screen.fullScreen = enabled;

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