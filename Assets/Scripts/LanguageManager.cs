using System;
using System.Collections.Generic;
using UnityEngine;

public class LanguageManager : MonoBehaviour
{
    private static LanguageManager instance;
    public static LanguageManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindFirstObjectByType<LanguageManager>(FindObjectsInactive.Include);
            }
            if (instance != null)
            {
                instance.EnsureLoaded();
            }
            return instance;
        }
        private set => instance = value;
    }

    private Language currentLanguage = Language.Turkish;
    private Dictionary<string, string> tr = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    private Dictionary<string, string> en = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

    public event Action OnLanguageChanged;

    private void Awake()
    {
        if (instance == null || instance == this)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            LoadTexts();
            LoadLanguagePreference();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        RefreshAllTexts();
    }

    private void LoadLanguagePreference()
    {
        int savedLanguage = PlayerPrefs.GetInt("Language", (int)Language.Turkish);
        currentLanguage = (Language)savedLanguage;
        GameSettings.SelectedLanguage = currentLanguage;
    }

    private void EnsureLoaded()
    {
        if (tr == null || tr.Count == 0)
        {
            LoadTexts();
        }
    }

    public void SetLanguage(Language newLanguage)
    {
        EnsureLoaded();
        currentLanguage = newLanguage;
        GameSettings.SetLanguage(newLanguage);

        RefreshAllTexts();
        OnLanguageChanged?.Invoke();
    }

    public Language GetCurrentLanguage()
    {
        return currentLanguage;
    }

    public string GetText(string key)
    {
        if (string.IsNullOrEmpty(key))
        {
            return "";
        }

        EnsureLoaded();

        Dictionary<string, string> targetDict = (currentLanguage == Language.Turkish) ? tr : en;

        if (targetDict.TryGetValue(key, out string translated))
        {
            return translated;
        }

        if (tr.TryGetValue(key, out string fallbackTr))
        {
            return fallbackTr;
        }

        return key;
    }

    public void RefreshAllTexts()
    {
        LocalizedText[] localizedTexts = FindObjectsByType<LocalizedText>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (LocalizedText localizedText in localizedTexts)
        {
            if (localizedText != null)
            {
                localizedText.RefreshText();
            }
        }
    }

    private void LoadTexts()
    {
        tr.Clear();
        en.Clear();

        // Main Menu
        Add("title.game", "MemoryMZ", "MemoryMZ");
        Add("main.single_player", "Tek Kişilik", "Single Player");
        Add("main.two_player", "İki Kişilik", "Two Player");
        Add("main.bot", "Botla Oyna", "Play With Bot");
        Add("main.scores", "Skorlar", "Scores");
        Add("main.achievements", "Başarımlar", "Achievements");
        Add("main.settings", "Ayarlar", "Settings");
        Add("main.exit", "Oyundan Çık", "Exit Game");

        Add("main.quick_play", "Hızlı Oyun", "Quick Play");
        Add("main.how_to_play", "Nasıl Oynanır?", "How to Play?");
        Add("main.last_game", "Son oyun", "Last game");
        Add("main.default_game", "Varsayılan", "Default");
        Add("main.mode_solo_desc", "Süre ve hamleye karşı", "Beat time and move limits");
        Add("main.mode_two_desc", "Aynı cihazda iki oyuncu", "Two players on one device");
        Add("main.mode_bot_desc", "Bota karşı yarış", "Compete against the bot");
        Add("difficulty.selected_mode", "Oyun modu", "Game mode");
        Add("difficulty.last_played", "Son", "Last");
        Add("difficulty.hints", "İpucu", "Hints");
        Add("help.basic_title", "Kartları Eşleştir", "Match the Cards");
        Add("help.basic_body", "İki kart aç ve aynı simgeyi bul.\nDoğru çiftler açık kalır.\nFarklı kartlar yeniden kapanır.\nTüm çiftleri eşleştir.", "Flip two cards and find a match.\nMatching cards stay revealed.\nDifferent cards flip back.\nFind every pair.");
        Add("help.solo_body", "Süre ve hamle hakkın bitmeden\nbütün kart çiftlerini bul.\nGerekirse ipucu hakkını kullan.", "Find all matching pairs before\ntime or moves run out.\nUse hints when needed.");
        Add("help.two_body", "Aynı cihazda sırayla oyna.\nDoğru çift: 1 puan, sıra sende.\nYanlış eşleşmede sıra değişir.", "Take turns on one device.\nMatch: 1 point, keep your turn.\nMismatch: pass your turn.");
        Add("help.bot_body", "Botla aynı kurallarla yarış.\nEn fazla çifti bulan kazanır.\nEşit puan beraberliktir.", "Play against the bot.\nFind more pairs to win.\nEqual scores mean a draw.");
        Add("help.levels", "Zorluk arttıkça kart sayısı artar.\nSüre, hamle ve ipucu limitleri tek kişilik mod içindir.", "Higher difficulties have more cards.\nTime, move and hint limits apply to single-player only.");
        Add("tooltip.quick_play", "Son başlattığın mod ve zorlukla yeni oyun açar.", "Starts a new game using your last launched mode and difficulty.");
        Add("tooltip.how_to_play", "Oyun kurallarını ve modları gösterir.", "Shows the rules and game modes.");

        Add("help.shortcuts", "PC kısayolları: ESC Duraklat/İptal · H İpucu · R Yeniden Başlat\nF11 Tam Ekran · F3 FPS · M Sessize Al", "PC shortcuts: ESC Pause/Cancel · H Hint · R Restart\nF11 Fullscreen · F3 FPS · M Mute");
        Add("tutorial.title", "İLK OYUNUNA HOŞ GELDİN!", "WELCOME TO YOUR FIRST GAME!");
        Add("tutorial.match", "Kartları eşleştir", "Match the cards");
        Add("tutorial.demo", "İki örnek karta dokun veya tıkla.\nAynı simgeleri bulmaya çalış.", "Tap or click both sample cards.\nLook for matching symbols.");
        Add("tutorial.demo_match", "Doğru eşleşme! Gerçek oyunda çift açık kalır.\nFarklı kartlar yeniden kapanır.", "A match! In a real game the pair stays revealed.\nDifferent cards flip back.");
        Add("tutorial.rules", "Oyun modunun kuralları", "Your game mode rules");
        Add("tutorial.controls", "Oyun içi kontroller", "Game controls");
        Add("tutorial.touch_controls", "Duraklat, devam et veya yeniden başlat.\nTek kişilik modda İpucu butonunu kullan.\nYeniden başlatma ve ana menü onay ister.", "Pause, resume or restart using the buttons.\nUse the Hint button in single player.\nRestart and main menu require confirmation.");
        Add("tutorial.desktop_controls", "ESC: duraklat / devam et · H: ipucu\nR: yeniden başlat · F11: tam ekran\nF3: FPS · M: sesi aç/kapat", "ESC: pause / resume · H: hint\nR: restart · F11: fullscreen\nF3: FPS · M: toggle sound");
        Add("tutorial.ready", "Hazır mısın?", "Ready to play?");
        Add("tutorial.ready_preview", "Kartlar kısa süreliğine açık gösterilecek.\nİlk hamlenle oyun süresi başlayacak.\nBol şans!", "Cards will briefly be revealed.\nThe timer starts with your first move.\nGood luck!");
        Add("tutorial.ready_body", "Gerçek oyun birazdan başlayacak.\nİlk kartı açmak için karta tıkla veya dokun.\nBol şans!", "The real game is about to begin.\nTap or click a card to flip it.\nGood luck!");
        Add("tutorial.skip", "Atla", "Skip");
        Add("tutorial.next", "İleri", "Next");
        Add("tutorial.start", "Oyuna Başla", "Start Game");

        // Difficulty
        Add("difficulty.title", "Zorluk Seç", "Select Difficulty");
        Add("difficulty.easy", "Kolay", "Easy");
        Add("difficulty.medium", "Orta", "Medium");
        Add("difficulty.hard", "Zor", "Hard");
        Add("difficulty.very_hard", "Çok Zor", "Very Hard");
        Add("difficulty.back", "Geri Dön", "Back");

        // Settings
        Add("settings.title", "Ayarlar", "Settings");
        Add("settings.group_appearance", "GÖRÜNÜM VE DİL", "APPEARANCE & LANGUAGE");
        Add("settings.group_audio", "SES AYARLARI", "AUDIO");
        Add("settings.group_performance", "PERFORMANS", "PERFORMANCE");
        Add("settings.group_game", "OYUN VE ARAYÜZ", "GAME & INTERFACE");
        Add("settings.group_effects", "EFEKTLER VE ERİŞİLEBİLİRLİK", "EFFECTS & ACCESSIBILITY");
        Add("settings.animations", "Animasyonlar", "Animations");
        Add("settings.visual_effects", "Görsel Efektler", "Visual Effects");
        Add("settings.vibration", "Titreşim", "Vibration");
        Add("settings.reduced_motion", "Hareketi Azalt", "Reduce Motion");
        Add("settings.start_countdown", "Başlangıç Geri Sayımı", "Start Countdown");
        Add("tooltip.animations", "Kart, buton, panel ve sahne animasyonlarını yönetir.", "Controls card, button, panel and scene animations.");
        Add("tooltip.visual_effects", "Parçacık, parıltı ve süre uyarısı efektlerini yönetir.", "Controls particles, glow and time warning effects.");
        Add("tooltip.vibration", "Desteklenen Android cihazlarda dokunsal geri bildirim.", "Haptic feedback on supported Android devices.");
        Add("tooltip.reduced_motion", "Hareketli efektleri kaldırır, yumuşak saydamlık geçişlerini korur.", "Removes moving effects while retaining gentle fades.");
        Add("tooltip.start_countdown", "Tek kişilik modda başlangıç geri sayımını gösterir.", "Shows the start countdown in single-player mode.");
        Add("settings.master_volume", "Ana Ses", "Master Volume");
        Add("settings.mute", "Tüm Sesleri Kapat", "Mute All Sounds");
        Add("settings.tooltips", "Yardım Baloncukları", "Tooltips");
        Add("settings.reset_defaults", "Varsayılana Döndür", "Restore Defaults");
        Add("settings.reset_confirm", "Onayla: Ayarları Sıfırla", "Confirm: Reset Settings");
        Add("settings.reset_note", "Skorlar ve başarımlar korunur.", "Scores and achievements are kept.");
        Add("tooltip.master_volume", "Müzik ve efektlerin genel ses seviyesini ayarlar.", "Adjusts the overall music and effects volume.");
        Add("tooltip.mute", "Ses seviyelerini değiştirmeden tüm sesleri kapatır.", "Mutes all audio without changing saved volume levels.");
        Add("tooltip.tooltips", "Yardım baloncuklarını açar veya kapatır.", "Enables or disables help tooltips.");
        Add("tooltip.reset_defaults", "Yalnızca ayarları sıfırlar. Skorlar ve başarımlar silinmez.", "Resets settings only. Scores and achievements are not deleted.");
        Add("settings.language", "Dil", "Language");
        Add("settings.turkish", "Türkçe", "Turkish");
        Add("settings.english", "İngilizce", "English");
        Add("settings.card_theme", "Kart Teması", "Card Theme");
        Add("settings.shapes", "Şekiller", "Shapes");
        Add("settings.animals", "Hayvanlar", "Animals");
        Add("settings.fruits", "Meyveler", "Fruits");
        Add("settings.emojis", "Emojiler", "Emojis");
        Add("settings.visual_theme", "Görünüm", "Appearance");
        Add("settings.light", "Aydınlık", "Light");
        Add("settings.dark", "Karanlık", "Dark");
        Add("settings.bgm_volume", "Müzik Sesi", "Music Volume");
        Add("settings.sfx_volume", "Efekt Sesi", "SFX Volume");
        Add("settings.fullscreen", "Tam Ekran", "Fullscreen");
        Add("settings.show_cards", "Başta Göster", "Show At Start");
        Add("settings.close", "Kapat", "Close");
        Add("settings.fps_limit", "FPS Sınırı", "FPS Limit");
        Add("settings.fps_unlimited", "Sınırsız", "Unlimited");
        Add("settings.show_fps", "FPS Göster", "Show FPS");
        Add("settings.fps_corner", "FPS Konumu", "FPS Position");
        Add("settings.fps_top_left", "Sol Üst", "Top Left");
        Add("settings.fps_top_right", "Sağ Üst", "Top Right");
        Add("settings.fps_bottom_left", "Sol Alt", "Bottom Left");
        Add("settings.fps_bottom_right", "Sağ Alt", "Bottom Right");
        Add("tooltip.show_fps", "Gerçek kare hızını menüde ve oyun sırasında gösterir.", "Displays the measured frame rate in menus and during gameplay.");
        Add("tooltip.fps_corner", "FPS göstergesinin ekran köşesini seçer.", "Selects the screen corner for the FPS counter.");
        Add("tooltip.fps_limit", "Kare hızı hedefini belirler. Düşük değerler güç tüketimini azaltabilir.", "Sets the frame rate target. Lower values may reduce power consumption.");

        // Scores
        Add("scores.title", "En İyi Skorlar", "Best Scores");
        Add("scores.reset", "Skorları Sıfırla", "Reset Scores");
        Add("scores.easy", "Kolay", "Easy");
        Add("scores.medium", "Orta", "Medium");
        Add("scores.hard", "Zor", "Hard");
        Add("scores.very_hard", "Çok Zor", "Very Hard");

        // Achievements
        Add("achievements.title", "Başarımlar", "Achievements");
        Add("achievements.reset", "Başarımları Sıfırla", "Reset Achievements");
        Add("achievements.progress", "Tamamlanan başarımlar", "Achievements unlocked");
        Add("achievements.filter_all", "Tümü", "All");
        Add("achievements.filter_unlocked", "Açılanlar", "Unlocked");
        Add("achievements.filter_locked", "Kilitliler", "Locked");
        Add("achievements.details_visible", "Kilitli açıklamalar: Görünür", "Locked details: Visible");
        Add("achievements.details_hidden", "Kilitli açıklamalar: Gizli", "Locked details: Hidden");
        Add("achievements.hidden_description", "Gizli başarım açıklaması", "Hidden achievement description");
        Add("achievements.date_unknown", "Tarih bilinmiyor", "Date unknown");
        Add("achievements.date_unlocked", "Kazanıldı", "Unlocked");
        Add("achievements.empty", "Bu filtrede başarım bulunmuyor.", "No achievements in this filter.");
        Add("achievements.reset_title", "Başarımlar sıfırlansın mı?", "Reset achievements?");
        Add("achievements.reset_message", "Tüm başarımlar, kazanılma tarihleri ve başarım ilerlemesi silinecek. Bu işlem geri alınamaz.", "All achievements, unlock dates and achievement progress will be deleted. This cannot be undone.");
        Add("achievements.cancel", "İptal", "Cancel");
        Add("achievements.confirm", "Sıfırla", "Reset");
        Add("common.opened", "AÇILDI", "UNLOCKED");
        Add("common.locked", "KİLİTLİ", "LOCKED");

        Add("achievements.first_win.name", "İlk Zafer", "First Victory");
        Add("achievements.first_win.desc", "İlk kez bir oyunu kazandın.", "Win your first game.");

        Add("achievements.no_hint.name", "İpucu Kullanmadan Kazan", "No-Hint Victory");
        Add("achievements.no_hint.desc", "Hiç ipucu kullanmadan kazandın.", "Win without using any hints.");

        Add("achievements.perfect_memory.name", "Mükemmel Hafıza", "Perfect Memory");
        Add("achievements.perfect_memory.desc", "Hiç yanlış eşleşme yapmadan kazandın.", "Win without making a wrong match.");

        Add("achievements.fast_player.name", "Hızlı Oyuncu", "Fast Player");
        Add("achievements.fast_player.desc", "Oyunu 30 saniyenin altında kazandın.", "Win the game in under 30 seconds.");

        Add("achievements.hard_master.name", "Zor Mod Ustası", "Hard Mode Master");
        Add("achievements.hard_master.desc", "Zor modda oyunu kazandın.", "Win in Hard mode.");

        Add("achievements.very_hard.name", "Çok Zor Mod Fatihi", "Very Hard Conqueror");
        Add("achievements.very_hard.desc", "Çok Zor modda oyunu kazandın.", "Win in Very Hard mode.");

        Add("achievements.beat_bot.name", "Botu Yendin", "You Beat the Bot");
        Add("achievements.beat_bot.desc", "Botu yenerek oyunu kazandın.", "Beat the bot.");

        Add("achievements.flawless_master.name", "Hatasız Usta", "Flawless Master");
        Add("achievements.flawless_master.desc", "En fazla 2 yanlış eşleşme yaparak kazandın.", "Win with at most 2 wrong matches.");

        Add("achievements.perfect_game.name", "Mükemmel Oyun", "Perfect Game");
        Add("achievements.perfect_game.desc", "Hiç yanlış yapmadan ve hiç ipucu kullanmadan kazandın.", "Win without mistakes and without using hints.");

        Add("achievements.last_breath.name", "Son Nefes", "Last Breath");
        Add("achievements.last_breath.desc", "Oyunu son 5 saniye içinde kazandın.", "Win in the last 5 seconds.");

        Add("achievements.move_master.name", "Hamle Ustası", "Move Master");
        Add("achievements.move_master.desc", "Oyunu çok az hamleyle kazandın.", "Win with very few moves.");

        Add("achievements.last_resort.name", "Son Çare", "Last Resort");
        Add("achievements.last_resort.desc", "Son çiftte ipucu kullanarak kazandın.", "Use a hint on the final pair and win.");

        Add("achievements.all_difficulties.name", "Tüm Zorlukların Efendisi", "Master of All Difficulties");
        Add("achievements.all_difficulties.desc", "Kolay, Orta, Zor ve Çok Zor modların hepsini kazandın.", "Win on Easy, Medium, Hard and Very Hard.");

        Add("achievements.theme_collector.name", "Tema Koleksiyoncusu", "Theme Collector");
        Add("achievements.theme_collector.desc", "Tüm kart temalarıyla en az bir oyun kazandın.", "Win at least once with every card theme.");

        Add("achievements.theme_master.name", "Tema Ustası", "Theme Master");
        Add("achievements.theme_master.desc", "Tüm temalarla Zor veya Çok Zor modda kazandın.", "Win with every theme on Hard or Very Hard.");

        Add("achievements.dark_memory.name", "Karanlıkta Hafıza", "Memory in the Dark");
        Add("achievements.dark_memory.desc", "Karanlık tema açıkken oyun kazandın.", "Win while dark theme is active.");

        Add("achievements.no_preview.name", "Ön İzlemesiz Zafer", "No-Preview Victory");
        Add("achievements.no_preview.desc", "Başlangıçta kart gösterme kapalıyken kazandın.", "Win with start preview disabled.");

        Add("achievements.hard_path.name", "Zor Yolu Seçtin", "The Hard Way");
        Add("achievements.hard_path.desc", "Ön izleme kapalıyken Zor veya Çok Zor modda kazandın.", "Win on Hard or Very Hard with preview disabled.");

        Add("achievements.flawless_bot.name", "Botu Ezici Yendin", "Crushed the Bot");
        Add("achievements.flawless_bot.desc", "Botu hiç puan alamadan yendin.", "Beat the bot without letting it score.");

        Add("achievements.duel_winner.name", "Düello Galibi", "Duel Winner");
        Add("achievements.duel_winner.desc", "İki kişilik modda bir maç kazandın.", "Win a two-player match.");

        Add("achievements.fifth_win.name", "Beşinci Zafer", "Fifth Victory");
        Add("achievements.fifth_win.desc", "Toplam 5 oyun kazandın.", "Win 5 games in total.");

        // In-Game UI & Game Over
        Add("game.countdown_go", "BAŞLA!", "GO!");
        Add("game.time", "Süre", "Time");
        Add("game.moves", "Hamle", "Moves");
        Add("game.move", "Hamle", "Moves");
        Add("game.score", "Skor", "Score");
        Add("game.hint", "İpucu", "Hint");
        Add("game.pause", "Duraklat", "Pause");
        Add("game.resume", "Devam Et", "Resume");
        Add("game.restart", "Yeniden Başlat", "Restart");
        Add("game.confirm_restart_title", "Yeniden başlatılsın mı?", "Restart this game?");
        Add("game.confirm_menu_title", "Ana menüye dönülsün mü?", "Return to main menu?");
        Add("game.confirm_restart_message", "Mevcut oyun ilerlemesi kaybolacak.\\nAynı mod ve zorlukla yeni oyun başlar.", "Current progress will be lost.\\nA new game starts with the same mode and difficulty.");
        Add("game.confirm_menu_message", "Mevcut oyun ilerlemesi kaybolacak.\\nKayıtlı skorlar ve başarımlar korunur.", "Current progress will be lost.\\nSaved scores and achievements are kept.");
        Add("game.confirm_cancel", "İptal", "Cancel");
        Add("game.auto_pause_message", "Oyun otomatik duraklatıldı.\\nHazır olduğunda devam et.", "Game paused automatically.\\nResume when ready.");
        Add("game.main_menu", "Ana Menü", "Main Menu");
        Add("game.you", "Sen", "You");
        Add("game.bot", "Bot", "Bot");
        Add("game.player1", "Oyuncu 1", "Player 1");
        Add("game.player2", "Oyuncu 2", "Player 2");
        Add("game.turn", "Sıra", "Turn");
        Add("game.won", "Kazandın!", "You Won!");
        Add("game.win", "Kazandın!", "You Won!");
        Add("game.lost", "Kaybettin!", "You Lost!");
        Add("game.lose", "Kaybettin!", "You Lost!");
        Add("game.match_result", "Maç Sonucu", "Match Result");
        Add("game.winner", "Kazanan", "Winner");
        Add("game.draw", "Sonuç: Berabere", "Result: Draw");
        Add("game.reason", "Sebep", "Reason");
        Add("game.difficulty", "Zorluk", "Difficulty");
        Add("game.used_hint", "Kullanılan İpucu", "Used Hints");
        Add("game.new_record", "Yeni Rekor!", "New Record!");
        Add("game.best_score", "En İyi Skor", "Best Score");
        Add("game.new_achievement", "Yeni Başarım Kazanıldı!", "New Achievement Unlocked!");
        Add("game.more_achievements", "başarım daha", "more achievements");
        Add("game.reason_time_over", "Süre doldu!", "Time is up!");
        Add("game.reason_move_over", "Hamle hakkın bitti!", "No moves left!");
        Add("game.second_short", "sn", "sec");

        Add("result.play_again", "Yeniden Oyna", "Play Again");
        Add("result.total_score", "TOPLAM SKOR", "TOTAL SCORE");
        Add("result.first_record", "İlk Rekorun!", "Your First Record!");
        Add("result.record_equal", "Rekorunu Eşitledin!", "Record Matched!");
        Add("result.record_below", "Rekoruna Ulaşamadın", "Below Your Record");
        Add("result.no_record", "Henüz Rekor Yok", "No Record Yet");
        Add("result.previous_record", "Önceki Rekor", "Previous Record");
        Add("result.current_score", "Mevcut Skor", "Current Score");
        Add("result.score_difference", "Puan Farkı", "Score Difference");
        Add("result.pause_message", "Hazır olduğunda oyuna devam edebilirsin.", "Continue whenever you are ready.");

        // Pause
        Add("pause.title", "Oyun Duraklatıldı", "Game Paused");
        Add("pause.restart", "Yeniden Başlat", "Restart");
        Add("pause.main_menu", "Ana Menü", "Main Menu");
        Add("pause.info", "Devam etmek için\nDevam Et butonuna bas.", "Press the Resume button\nto continue.");

        // Tooltips - Settings
        Add("tooltip.language_turkish", "Oyunun dilini Türkçe yapar.", "Changes the game language to Turkish.");
        Add("tooltip.language_english", "Oyunun dilini İngilizce yapar.", "Changes the game language to English.");
        Add("tooltip.theme_shapes", "Kartlarda şekil simgelerini kullanır.", "Uses shape icons on the cards.");
        Add("tooltip.theme_animals", "Kartlarda hayvan simgelerini kullanır.", "Uses animal icons on the cards.");
        Add("tooltip.theme_fruits", "Kartlarda meyve simgelerini kullanır.", "Uses fruit icons on the cards.");
        Add("tooltip.theme_emojis", "Kartlarda emoji simgelerini kullanır.", "Uses emoji icons on the cards.");
        Add("tooltip.visual_light", "Oyunun görünümünü aydınlık temaya geçirir.", "Switches the game to light theme.");
        Add("tooltip.visual_dark", "Oyunun görünümünü karanlık temaya geçirir.", "Switches the game to dark theme.");
        Add("tooltip.fullscreen", "Oyunu tam ekran modunda açar veya kapatır.", "Turns fullscreen mode on or off.");
        Add("tooltip.show_cards_start", "Oyun başında kartları kısa süreliğine açık gösterir.", "Briefly shows the cards at the start of the game.");
        Add("tooltip.bgm_volume", "Arka plan müziğinin ses seviyesini ayarlar.", "Adjusts the background music volume.");
        Add("tooltip.sfx_volume", "Buton ve oyun efektlerinin ses seviyesini ayarlar.", "Adjusts button and game effect volume.");

        // Stage 9 - additional runtime tooltips
        Add("tooltip.single_player", "Süre ve hamle sınırı içinde kart çiftlerini bul.", "Find matching pairs within the time and move limits.");
        Add("tooltip.two_player", "Aynı cihazda sırayla kart çiftlerini bulmaya çalış.", "Take turns finding matching pairs on the same device.");
        Add("tooltip.bot", "Kart çiftlerini bulmak için bota karşı oyna.", "Play against the bot to find matching pairs.");
        Add("tooltip.scores", "Her zorluk seviyesindeki en iyi skorlarını görüntüle.", "View your best scores for each difficulty.");
        Add("tooltip.achievements", "Açılan ve kilitli başarımları görüntüle.", "View unlocked and locked achievements.");
        Add("tooltip.exit", "Oyunu kapatır.", "Closes the game.");
        Add("tooltip.settings", "Dil, tema, ses ve diğer oyun ayarlarını değiştir.", "Change language, theme, sound and other game settings.");
        Add("tooltip.back", "Ana menüye dön.", "Return to the main menu.");
        Add("tooltip.close_settings", "Ayarlar penceresini kapatır.", "Closes the settings window.");
        Add("tooltip.reset_scores", "Onay verdiğinde dört zorluk seviyesindeki rekorlar silinir.", "Deletes all four difficulty records after confirmation.");
        Add("tooltip.best_score", "Bu zorlukta kaydedilen en yüksek tek kişilik skor.", "Highest saved single-player score on this difficulty.");
        Add("tooltip.reset_achievements", "Onay verdiğinde başarımlar ve başarım ilerlemesi silinir.", "Deletes achievements and achievement progress after confirmation.");
        Add("tooltip.achievement_progress", "Açılan başarımların toplam başarımlara oranı.", "Proportion of achievements unlocked.");
        Add("tooltip.filter_all", "Bütün başarımları gösterir.", "Shows all achievements.");
        Add("tooltip.filter_unlocked", "Yalnızca açılmış başarımları gösterir.", "Shows only unlocked achievements.");
        Add("tooltip.filter_locked", "Yalnızca kilitli başarımları gösterir.", "Shows only locked achievements.");
        Add("tooltip.hint", "Bir kart çiftini bulmana yardımcı olur.", "Helps you find a matching pair.");
        Add("tooltip.restart", "Mevcut zorluk ve oyun moduyla yeni bir oyun başlatır.", "Starts a new game with the current difficulty and mode.");
        Add("tooltip.pause", "Oyunu duraklatır.", "Pauses the game.");
        Add("tooltip.resume", "Oyuna kaldığın yerden devam et.", "Continue the current game.");
        Add("tooltip.main_menu", "Mevcut oyundan çıkar ve ana menüye döner.", "Leaves the current game and returns to the main menu.");
        Add("tooltip.time", "Oyun bitmeden önce kalan süre.", "Time remaining before the game ends.");
        Add("tooltip.moves", "Kullanılan hamleler ve toplam hamle hakkı.", "Moves used and total move allowance.");
        Add("tooltip.score", "Tek kişilik skor oyun sonucuna göre hesaplanır.", "Single-player score is calculated from the game result.");
        Add("tooltip.turn", "Şu anda hangi oyuncunun sırası olduğunu gösterir.", "Shows whose turn it is.");
        Add("tooltip.pairs", "Bu oyuncunun bulduğu kart çifti sayısı.", "Number of matching pairs found by this player.");
    }

    private void Add(string key, string turkishText, string englishText)
    {
        if (string.IsNullOrEmpty(key))
        {
            return;
        }

        tr[key] = turkishText;
        en[key] = englishText;
    }
}
