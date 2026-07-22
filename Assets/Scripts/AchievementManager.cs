using UnityEngine;

public static class AchievementManager
{
    public const string FirstWin = "Achievement_FirstWin";
    public const string NoHintWin = "Achievement_NoHintWin";
    public const string PerfectMemory = "Achievement_PerfectMemory";
    public const string FastPlayer = "Achievement_FastPlayer";
    public const string HardModeMaster = "Achievement_HardModeMaster";
    public const string VeryHardModeConqueror = "Achievement_VeryHardModeConqueror";
    public const string BeatBot = "Achievement_BeatBot";

    public const string FlawlessMaster = "Achievement_FlawlessMaster";
    public const string PerfectGame = "Achievement_PerfectGame";
    public const string LastBreath = "Achievement_LastBreath";
    public const string MoveMaster = "Achievement_MoveMaster";
    public const string LastResort = "Achievement_LastResort";
    public const string AllDifficultiesMaster = "Achievement_AllDifficultiesMaster";
    public const string ThemeCollector = "Achievement_ThemeCollector";
    public const string ThemeMaster = "Achievement_ThemeMaster";
    public const string DarkMemory = "Achievement_DarkMemory";
    public const string NoPreviewWin = "Achievement_NoPreviewWin";
    public const string HardPath = "Achievement_HardPath";
    public const string FlawlessBotWin = "Achievement_FlawlessBotWin";
    public const string DuelWinner = "Achievement_DuelWinner";
    public const string FifthWin = "Achievement_FifthWin";

    private const string TotalWins = "Progress_TotalWins";

    private const string WonEasy = "Progress_WonEasy";
    private const string WonMedium = "Progress_WonMedium";
    private const string WonHard = "Progress_WonHard";
    private const string WonVeryHard = "Progress_WonVeryHard";

    private const string WonWithShapes = "Progress_WonWithShapes";
    private const string WonWithAnimals = "Progress_WonWithAnimals";
    private const string WonWithFruits = "Progress_WonWithFruits";
    private const string WonWithEmojis = "Progress_WonWithEmojis";

    private const string HardWinWithShapes = "Progress_HardWinWithShapes";
    private const string HardWinWithAnimals = "Progress_HardWinWithAnimals";
    private const string HardWinWithFruits = "Progress_HardWinWithFruits";
    private const string HardWinWithEmojis = "Progress_HardWinWithEmojis";

    public static readonly string[] AllAchievements =
    {
        FirstWin,
        NoHintWin,
        PerfectMemory,
        FastPlayer,
        HardModeMaster,
        VeryHardModeConqueror,
        BeatBot,
        FlawlessMaster,
        PerfectGame,
        LastBreath,
        MoveMaster,
        LastResort,
        AllDifficultiesMaster,
        ThemeCollector,
        ThemeMaster,
        DarkMemory,
        NoPreviewWin,
        HardPath,
        FlawlessBotWin,
        DuelWinner,
        FifthWin
    };

    public static bool HasAchievement(string key)
    {
        return PlayerPrefs.GetInt(key, 0) == 1;
    }

    public static bool UnlockAchievement(string key)
    {
        if (HasAchievement(key))
        {
            return false;
        }

        PlayerPrefs.SetInt(key, 1);
        PlayerPrefs.Save();

        Debug.Log("Baþarý açýldý: " + GetAchievementName(key));
        return true;
    }

    public static int RegisterWin()
    {
        int winCount = PlayerPrefs.GetInt(TotalWins, 0);
        winCount++;

        PlayerPrefs.SetInt(TotalWins, winCount);
        PlayerPrefs.Save();

        return winCount;
    }

    public static void MarkDifficultyWin(string difficultyName)
    {
        if (difficultyName.Contains("Kolay"))
        {
            PlayerPrefs.SetInt(WonEasy, 1);
        }
        else if (difficultyName.Contains("Orta"))
        {
            PlayerPrefs.SetInt(WonMedium, 1);
        }
        else if (difficultyName.Contains("Çok Zor"))
        {
            PlayerPrefs.SetInt(WonVeryHard, 1);
        }
        else if (difficultyName.Contains("Zor"))
        {
            PlayerPrefs.SetInt(WonHard, 1);
        }

        PlayerPrefs.Save();
    }

    public static bool HasWonAllDifficulties()
    {
        return PlayerPrefs.GetInt(WonEasy, 0) == 1 &&
               PlayerPrefs.GetInt(WonMedium, 0) == 1 &&
               PlayerPrefs.GetInt(WonHard, 0) == 1 &&
               PlayerPrefs.GetInt(WonVeryHard, 0) == 1;
    }

    public static void MarkThemeWin(CardTheme theme)
    {
        PlayerPrefs.SetInt(GetThemeProgressKey(theme), 1);
        PlayerPrefs.Save();
    }

    public static bool HasWonAllThemes()
    {
        return PlayerPrefs.GetInt(WonWithShapes, 0) == 1 &&
               PlayerPrefs.GetInt(WonWithAnimals, 0) == 1 &&
               PlayerPrefs.GetInt(WonWithFruits, 0) == 1 &&
               PlayerPrefs.GetInt(WonWithEmojis, 0) == 1;
    }

    public static void MarkHardThemeWin(CardTheme theme)
    {
        PlayerPrefs.SetInt(GetHardThemeProgressKey(theme), 1);
        PlayerPrefs.Save();
    }

    public static bool HasWonAllHardThemes()
    {
        return PlayerPrefs.GetInt(HardWinWithShapes, 0) == 1 &&
               PlayerPrefs.GetInt(HardWinWithAnimals, 0) == 1 &&
               PlayerPrefs.GetInt(HardWinWithFruits, 0) == 1 &&
               PlayerPrefs.GetInt(HardWinWithEmojis, 0) == 1;
    }

    private static string GetThemeProgressKey(CardTheme theme)
    {
        switch (theme)
        {
            case CardTheme.Animals:
                return WonWithAnimals;

            case CardTheme.Fruits:
                return WonWithFruits;

            case CardTheme.Emojis:
                return WonWithEmojis;

            case CardTheme.Shapes:
            default:
                return WonWithShapes;
        }
    }

    private static string GetHardThemeProgressKey(CardTheme theme)
    {
        switch (theme)
        {
            case CardTheme.Animals:
                return HardWinWithAnimals;

            case CardTheme.Fruits:
                return HardWinWithFruits;

            case CardTheme.Emojis:
                return HardWinWithEmojis;

            case CardTheme.Shapes:
            default:
                return HardWinWithShapes;
        }
    }

    public static void ResetAllAchievements()
    {
        foreach (string achievementKey in AllAchievements)
        {
            PlayerPrefs.DeleteKey(achievementKey);
        }

        PlayerPrefs.DeleteKey(TotalWins);

        PlayerPrefs.DeleteKey(WonEasy);
        PlayerPrefs.DeleteKey(WonMedium);
        PlayerPrefs.DeleteKey(WonHard);
        PlayerPrefs.DeleteKey(WonVeryHard);

        PlayerPrefs.DeleteKey(WonWithShapes);
        PlayerPrefs.DeleteKey(WonWithAnimals);
        PlayerPrefs.DeleteKey(WonWithFruits);
        PlayerPrefs.DeleteKey(WonWithEmojis);

        PlayerPrefs.DeleteKey(HardWinWithShapes);
        PlayerPrefs.DeleteKey(HardWinWithAnimals);
        PlayerPrefs.DeleteKey(HardWinWithFruits);
        PlayerPrefs.DeleteKey(HardWinWithEmojis);

        PlayerPrefs.Save();
    }

    public static string GetAchievementName(string key)
    {
        switch (key)
        {
            case FirstWin:
                return "Ýlk Zafer";

            case NoHintWin:
                return "Ýpucu Kullanmadan Kazan";

            case PerfectMemory:
                return "Mükemmel Hafýza";

            case FastPlayer:
                return "Hýzlý Oyuncu";

            case HardModeMaster:
                return "Zor Mod Ustasý";

            case VeryHardModeConqueror:
                return "Çok Zor Mod Fatihi";

            case BeatBot:
                return "Botu Yendin";

            case FlawlessMaster:
                return "Hatasýz Usta";

            case PerfectGame:
                return "Mükemmel Oyun";

            case LastBreath:
                return "Son Nefes";

            case MoveMaster:
                return "Hamle Ustasý";

            case LastResort:
                return "Son Çare";

            case AllDifficultiesMaster:
                return "Tüm Zorluklarýn Efendisi";

            case ThemeCollector:
                return "Tema Koleksiyoncusu";

            case ThemeMaster:
                return "Tema Ustasý";

            case DarkMemory:
                return "Karanlýkta Hafýza";

            case NoPreviewWin:
                return "Ön Ýzlemesiz Zafer";

            case HardPath:
                return "Zor Yolu Seçtin";

            case FlawlessBotWin:
                return "Botu Ezici Yendin";

            case DuelWinner:
                return "Düello Galibi";

            case FifthWin:
                return "Beþinci Zafer";

            default:
                return "Bilinmeyen Baþarý";
        }
    }

    public static string GetAchievementDescription(string key)
    {
        switch (key)
        {
            case FirstWin:
                return "Ýlk kez bir oyunu kazandýn.";

            case NoHintWin:
                return "Hiç ipucu kullanmadan kazandýn.";

            case PerfectMemory:
                return "Hiç yanlýþ eþleþme yapmadan kazandýn.";

            case FastPlayer:
                return "Oyunu 30 saniyenin altýnda kazandýn.";

            case HardModeMaster:
                return "Zor modda oyunu kazandýn.";

            case VeryHardModeConqueror:
                return "Çok Zor modda oyunu kazandýn.";

            case BeatBot:
                return "Botu yenerek oyunu kazandýn.";

            case FlawlessMaster:
                return "En fazla 2 yanlýþ eþleþme yaparak kazandýn.";

            case PerfectGame:
                return "Hiç yanlýþ yapmadan ve hiç ipucu kullanmadan kazandýn.";

            case LastBreath:
                return "Oyunu son 5 saniye içinde kazandýn.";

            case MoveMaster:
                return "Oyunu çok az hamleyle kazandýn.";

            case LastResort:
                return "Son çiftte ipucu kullanarak kazandýn.";

            case AllDifficultiesMaster:
                return "Kolay, Orta, Zor ve Çok Zor modlarýn hepsini kazandýn.";

            case ThemeCollector:
                return "Tüm kart temalarýyla en az bir oyun kazandýn.";

            case ThemeMaster:
                return "Tüm temalarla Zor veya Çok Zor modda kazandýn.";

            case DarkMemory:
                return "Karanlýk tema açýkken oyun kazandýn.";

            case NoPreviewWin:
                return "Baþlangýçta kart gösterme kapalýyken kazandýn.";

            case HardPath:
                return "Ön izleme kapalýyken Zor veya Çok Zor modda kazandýn.";

            case FlawlessBotWin:
                return "Botu hiç puan alamadan yendin.";

            case DuelWinner:
                return "Ýki kiþilik modda bir maç kazandýn.";

            case FifthWin:
                return "Toplam 5 oyun kazandýn.";

            default:
                return "";
        }


    }

    public static string GetAchievementNameKey(string key)
    {
        switch (key)
        {
            case FirstWin:
                return "achievements.first_win.name";

            case NoHintWin:
                return "achievements.no_hint.name";

            case PerfectMemory:
                return "achievements.perfect_memory.name";

            case FastPlayer:
                return "achievements.fast_player.name";

            case HardModeMaster:
                return "achievements.hard_master.name";

            case VeryHardModeConqueror:
                return "achievements.very_hard.name";

            case BeatBot:
                return "achievements.beat_bot.name";

            case FlawlessMaster:
                return "achievements.flawless_master.name";

            case PerfectGame:
                return "achievements.perfect_game.name";

            case LastBreath:
                return "achievements.last_breath.name";

            case MoveMaster:
                return "achievements.move_master.name";

            case LastResort:
                return "achievements.last_resort.name";

            case AllDifficultiesMaster:
                return "achievements.all_difficulties.name";

            case ThemeCollector:
                return "achievements.theme_collector.name";

            case ThemeMaster:
                return "achievements.theme_master.name";

            case DarkMemory:
                return "achievements.dark_memory.name";

            case NoPreviewWin:
                return "achievements.no_preview.name";

            case HardPath:
                return "achievements.hard_path.name";

            case FlawlessBotWin:
                return "achievements.flawless_bot.name";

            case DuelWinner:
                return "achievements.duel_winner.name";

            case FifthWin:
                return "achievements.fifth_win.name";

            default:
                return "";
        }
    }

    public static string GetAchievementDescriptionKey(string key)
    {
        switch (key)
        {
            case FirstWin:
                return "achievements.first_win.desc";

            case NoHintWin:
                return "achievements.no_hint.desc";

            case PerfectMemory:
                return "achievements.perfect_memory.desc";

            case FastPlayer:
                return "achievements.fast_player.desc";

            case HardModeMaster:
                return "achievements.hard_master.desc";

            case VeryHardModeConqueror:
                return "achievements.very_hard.desc";

            case BeatBot:
                return "achievements.beat_bot.desc";

            case FlawlessMaster:
                return "achievements.flawless_master.desc";

            case PerfectGame:
                return "achievements.perfect_game.desc";

            case LastBreath:
                return "achievements.last_breath.desc";

            case MoveMaster:
                return "achievements.move_master.desc";

            case LastResort:
                return "achievements.last_resort.desc";

            case AllDifficultiesMaster:
                return "achievements.all_difficulties.desc";

            case ThemeCollector:
                return "achievements.theme_collector.desc";

            case ThemeMaster:
                return "achievements.theme_master.desc";

            case DarkMemory:
                return "achievements.dark_memory.desc";

            case NoPreviewWin:
                return "achievements.no_preview.desc";

            case HardPath:
                return "achievements.hard_path.desc";

            case FlawlessBotWin:
                return "achievements.flawless_bot.desc";

            case DuelWinner:
                return "achievements.duel_winner.desc";

            case FifthWin:
                return "achievements.fifth_win.desc";

            default:
                return "";
        }
    }
}