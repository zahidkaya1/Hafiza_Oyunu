# Değişiklik Günlüğü

Bu projedeki önemli değişiklikler bu dosyada belgelenir.

## [1.0.0] - 2026-07-25

### Eklendi

- Tek Oyunculu, İki Oyunculu ve Bota Karşı oyun modları.
- Kolay (3x4), Orta (4x4), Zor (4x6) ve Çok Zor (4x7) seviye ve kart düzeni seçenekleri.
- Dinamik bot hafıza sistemi.
- Eşleşen kart çiftini gösteren yardımcı ipucu sistemi.
- Oyun içi aksiyonlarla açılan 21 başarım sistemi.
- Seviye bazında rekor hamle ve süreleri kaydeden en iyi skor takibi.
- Anında değiştirilebilen Türkçe ve İngilizce dil sistemi.
- Aydınlık ve Karanlık görünüm modları.
- Şekiller, Hayvanlar, Meyveler ve Emojiler kart temaları.
- BGM ve SFX ses seviyesi ayarları.
- Doğal monitör çözünürlüğünde tam ekran (FullScreenWindow) ve 1280x720 pencere (Windowed) modları.
- PlayerPrefs ile otomatik ayar kalıcılığı.
- Windows x64 Standalone dağıtım build'i ve paketi.

### İyileştirildi

- Bot kart seçme, taklit etme ve hafızada tutma algoritmaları.
- Kart yerleşimi, piksel aralıkları ve Board merkezleme hizalaması.
- Kart sprite vektör çizim hatları ve görsel kalitesi.
- Kazanç ve kayıp durumlarındaki oyun sonu bildirim panelleri.
- Başarım adları, açıklamaları ve kilit durumlarının yerelleştirilmesi.
- 16:9 ekran oranında UI nesnelerinin duyarlı hizalanması.
- Doğal monitör çözünürlüğünde net ve keskin tam ekran render kalitesi.
- Ayar kontrollerinin gerçek durumlarla senkronize görsel durumları.

### Düzeltildi

- Skor ve başarım panellerindeki eksik İngilizce çeviri etiketleri.
- Tam ekran Toggle kontrolünün runtime event bağlantısı.
- Fullscreen modundaki 1280x720 frame buffer büyütme bulanıklığı.
- Üst çubuk (TopBarPanel) arka plan renk tonu ve kenar çizgisi uyumsuzluğu.
- İki oyunculu modda tur değişimindeki olası input kilitlenmeleri.
- Ayarlar panelinin başlangıçtaki kontrol konumları.
- UI metin taşmaları ve HUD elemanlarının çakışmaları.
- Çeşitli null referans ve sahne geçiş güvenliği sorunları.
