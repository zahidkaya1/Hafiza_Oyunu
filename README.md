# Hafıza Oyunu

## Proje Hakkında

Hafıza Oyunu, Unity oyun motoru kullanılarak C# ile geliştirilmiş, hem Türkçe hem de İngilizce dil desteğine sahip modern bir hafıza ve kart eşleştirme oyunudur. Oyuncuların zihinsel odaklanma, görsel hafıza ve hızlı karar verme yeteneklerini eğlenceli ve dinamik bir yapıda test etmeyi amaçlar.

## Özellikler

- **Çoklu Oyun Modları**: Tek Oyunculu, İki Oyunculu ve Bota Karşı oyun modları.
- **Zorluk Seviyeleri ve Kart Düzenleri**: Kolay (3x4), Orta (4x4), Zor (4x6) ve Çok Zor (4x7) seviye seçenekleri.
- **Gelişmiş Bot Zekası**: Oyuncunun hamlelerini takip eden dinamik bot hafıza sistemi.
- **Yardımcı İpucu Sistemi**: Takıldığınız durumlarda eşleşen kart çiftini gösteren ipucu mekanizması.
- **Dinamik Oyun Limitleri**: Zorluk seviyesine göre ayarlanmış süre ve hamle sınırları.
- **21 Başarım**: Oyun içi aksiyonlarla kazandıkça açılan 21 farklı başarım sistemi.
- **En İyi Skorlar**: Seviye bazında rekor hamle ve süreleri kaydeden skor takip sistemi.
- **İki Dilli Yapı**: Anında Türkçe ve İngilizce dil değiştirme seçeneği.
- **Görsel Temalar**: Aydınlık ve Karanlık görünüm modları.
- **Çeşitli Kart Temaları**: Şekiller, Hayvanlar, Meyveler ve Emojiler kart temaları.
- **Ses Ayarları**: BGM (Arka Plan Müziği) ve SFX (Ses Efektleri) ses seviyesi kontrolleri.
- **Ekran Modları**: Doğal monitör çözünürlüğünde net tam ekran (FullScreenWindow) ve 1280x720 pencere modu (Windowed).
- **Kalıcı Ayarlar**: PlayerPrefs altyapısı ile tercihlerin otomatik kaydedilmesi.
- **16:9 Ekran Desteği**: Tüm masaüstü ekranlarında kusursuz UI hizalaması.

## Oyun Modları

- **Tek Oyunculu**: Zamana ve hamle sınırlarına karşı yarışarak kart çiftlerini en hızlı şekilde bulmaya çalıştığınız klasik oyun modu.
- **İki Oyunculu**: Aynı cihaz üzerinde iki oyuncunun sırayla kart açarak en çok çifti eşleştirmek için mücadele ettiği rekabetçi mod.
- **Bota Karşı**: Yapay zekaya karşı yarışılan mod. Bot, açılan kartları kendi hafıza seviyesine göre hatırlar ve hamle yapar.

## Zorluk Seviyeleri

| Seviye | Kart Düzeni | Süre | Hamle | İpucu |
| :--- | :--- | :--- | :--- | :--- |
| **Kolay** | 3x4 | 45 saniye | 15 | 3 |
| **Orta** | 4x4 | 60 saniye | 19 | 2 |
| **Zor** | 4x6 | 85 saniye | 27 | 1 |
| **Çok Zor** | 4x7 | 105 saniye | 31 | 1 |

## Kurulum

Windows kullanıcıları için hazır dağıtım paketinin çalıştırılması:

1. GitHub Releases sayfasından `HafizaOyunu-v1.0.0-Windows-x64.zip` dosyasını indirin.
2. ZIP dosyasının içeriğini bir klasöre çıkarın.
3. `HafizaOyunu.exe` dosyasını çalıştırın.
4. `HafizaOyunu.exe` dosyasını ZIP arşivinin içinden doğrudan çalıştırmayın.
5. `HafizaOyunu_Data`, `MonoBleedingEdge` ve `UnityPlayer.dll` dosyalarını EXE ile aynı klasörde tutun.

## Sistem Gereksinimleri

- **İşletim Sistemi**: Windows 10 veya Windows 11 (64-bit)
- **Ekran Kartı**: DirectX 11 destekli grafik kartı
- **Disk Alanı**: Yaklaşık 150 MB boş depolama alanı
- **Giriş Birimleri**: Fare ve klavye
- **Ekran Çözünürlüğü**: 1280x720 veya daha yüksek masaüstü çözünürlüğü

## Kontroller

- **Fare**: Kart seçimi, menü etkileşimleri ve buton kullanımları.
- **Ayarlar**: Ses, dil, tema ve ekran modu tercihleri duraklatma ve ayarlar menüsünden yönetilir.

## Dil ve Görünüm

Oyuncular istedikleri zaman Ayarlar menüsünden:
- **Dil**: Türkçe ve İngilizce dilleri arasında anında geçiş yapabilir.
- **Görünüm Teması**: Aydınlık ve Karanlık modları seçebilir.
- **Kart Teması**: Şekiller, Hayvanlar, Meyveler veya Emojiler arasından kart görsellerini değiştirebilir.

## Geliştirme Teknolojileri

- **Oyun Motoru**: Unity 6000.0.17f1
- **Programlama Dili**: C#
- **Kullanıcı Arayüzü**: TextMesh Pro (TMP) & Unity UI (UGUI)
- **Sürüm Kontrolü**: Git & GitHub

## Projeyi Kaynaktan Çalıştırma

Projeyi Unity Editor ile açıp geliştirmek veya kaynaktan çalıştırmak için:

```bash
git clone https://github.com/zahidkaya1/Hafiza_Oyunu.git
```

1. Unity Hub'ı açın.
2. Unity **6000.0.17f1** sürümü ile indirilen proje klasörünü ekleyin.
3. `Assets/Scenes/MainMenu.unity` sahnesini açarak Play modunda çalıştırın.

## Sürüm

- **Güncel Sürüm**: v1.0.0
- **Platform**: Windows x64

## Geliştirici

- **Mehmet Zahid Kaya**
- **GitHub**: [zahidkaya1](https://github.com/zahidkaya1)
