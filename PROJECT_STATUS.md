# MemoryMZ — Proje Durumu

Son güncelleme: 9 Aralık 2026

## Proje Kimliği

| Bilgi | Değer |
| --- | --- |
| Proje | MemoryMZ |
| Önceki adı | Hafıza Oyunu / Memory Game |
| Geliştirici | Mehmet Zahid Kaya |
| Geliştirme modeli | Bireysel |
| Unity | 6000.3.30f1 LTS |
| Programlama dili | C# |
| Oyun türü | 2D kart eşleştirme |
| Platformlar | Windows x64, Android ARM64, deneysel Web |
| Son yayımlanan sürüm | v1.1.1 |
| Sonraki planlanan sürüm | v1.1.2 |
| Android Version Code | 2 |
| Git dalı | main |
| Repo | https://github.com/zahidkaya1/Hafiza_Oyunu |
| itch.io | https://zahidkaya1.itch.io/memorymz |

## Geliştirme Ortamı

- Windows 11
- Unity Editor ve C# kod düzenleyicisi
- PowerShell
- Git ve GitHub
- Unity Profiler ve Profile Analyzer
- Yerel proje: E:\Projeler\Hafiza
- Unity Editor: E:\Unity\Editors\6000.3.30f1

Geliştirme Unity Editor ve C# üzerinden yürütülmektedir.
Toplu değişiklikler gerektiğinde PowerShell kullanılmaktadır.
Git commit mesajları Türkçe yazılmaktadır.

## Teknik Mimari

- Unity UI ve TextMeshPro
- Unity Input System
- PlayerPrefs ile yerel veri kalıcılığı
- Windows için Mono
- Android için IL2CPP
- Deneysel Web için WebAssembly ve WebGL 2

### Temel Scriptler

| Script | Sorumluluk |
| --- | --- |
| GameManager.cs | Oyun akışı ve kart mekanikleri |
| GameSettings.cs | Oyun ayarları ve kalıcılık |
| MenuManager.cs | Ana menü ve ayarlar |
| LanguageManager.cs | Türkçe ve İngilizce dil sistemi |
| AchievementManager.cs | Başarım sistemi |
| PixelGameUI.cs | Dinamik arayüz ve ekran yerleşimi |
| PixelUiSkin.cs | Pixel art arayüz görünümü |
| ThemeApplier.cs | Görünüm temaları |
| TooltipManager.cs | Tooltip etkileşimleri |
| MusicManager.cs | Arka plan müziği |
| FPSCounter.cs | FPS göstergesi |
| PerformanceManager.cs | Performans yönetimi |

## Mevcut Oyun Özellikleri

- Tek kişilik, iki kişilik ve bot modu.
- Dört zorluk seviyesi.
- Şekiller, hayvanlar, meyveler ve emojiler.
- 21 başarım.
- Skor kayıt sistemi.
- Türkçe ve İngilizce.
- Aydınlık ve karanlık görünüm.
- Müzik ve efekt ses kontrolleri.
- Başlangıç kart ön izlemesi.
- İpucu sistemi.
- FPS sınırı ve FPS göstergesi ayarları.
- Mobil dokunmatik kontroller ve Safe Area.
- Sağ üst köşede sabit ayarlar butonu.

## Güncel Zorluk Değerleri

| Zorluk | Düzen | Kart | Çift | Süre | Hamle | İpucu |
| --- | --- | ---: | ---: | ---: | ---: | ---: |
| Kolay | 3 × 4 | 12 | 6 | 45 sn | 18 | 3 |
| Orta | 4 × 5 | 20 | 10 | 70 sn | 30 | 2 |
| Zor | 4 × 6 | 24 | 12 | 85 sn | 36 | 1 |
| Çok Zor | 4 × 7 | 28 | 14 | 105 sn | 44 | 1 |

Süre, hamle ve ipucu sınırları tek kişilik mod içindir.

## Veri Uyumluluğu

- Uygulama kimliği mevcut Android sürümüyle aynı tutulmalıdır.
- Güncellemelerde önceki imzalama anahtarı korunmalıdır.
- Eski oyuncu kayıtları topluca silinmemelidir.
- Orta zorluk için yeni skor anahtarı kullanılmaktadır.
- Eski 4 × 4 skor anahtarı korunmaktadır.
- Başarım sistemi 21 başarım içermektedir.

## v1.1.1 Durumu

Geliştirme: 11/11 tamamlandı.

### Yayın Kontrolü

- [x] Geliştirme
- [x] Windows genel testleri
- [x] Android genel testleri
- [x] Sürüm numarasının güncellenmesi
- [x] Windows build
- [x] Windows ZIP paketi
- [x] Android APK
- [x] Türkçe README güncellemesi
- [x] CHANGELOG güncellemesi
- [x] ROADMAP oluşturulması
- [x] PROJECT_STATUS oluşturulması
- [x] BACKLOG oluşturulması
- [x] İngilizce README güncellemesi
- [x] Son Git değişikliklerinin incelenmesi
- [x] Git commit
- [x] Git push
- [x] GitHub Release

Test durumu geliştiricinin manuel test onayına dayanmaktadır.
Karşılaştırmalı performans ölçüm sonuçları bu belgede yer almamaktadır.

## Build Klasörleri

Yerel ana klasör: E:\Projeler\Hafiza\Builds

- Windows\v1.1.1
- Android\v1.1.1
- Windows\UnityUpgradeTest
- Android\UnityUpgradeTest
- Web\UnityUpgradeTest

### Dağıtım Dosyaları

- Windows\HafizaOyunu-v1.1.1-Windows-x64.zip
- Android\v1.1.1
- Windows\UnityUpgradeTest
- Android\UnityUpgradeTest
- Web\UnityUpgradeTest\HafizaOyunu-v1.1.1-Android.apk

Build dosyaları Git deposuna eklenmez.
Dağıtım paketleri GitHub Releases ve itch.io üzerinden sunulur. Web sürümü şimdilik özel deneysel test yayınıdır.

## Unity 6.3 LTS Geçişi

9 Aralık 2026 tarihinde Unity 6000.0.17f1 sürümünden
6000.3.30f1 LTS sürümüne geçildi.

- Yükseltme commit'i: c1c185d
- Geri dönüş noktası: 1cca0a9
- Yedek dal: backup/v1.1.1-before-unity-upgrade
- Unity Editor testleri: 14/14 başarılı.
- Windows testleri: 12/12 başarılı.
- Android testleri: 15/15 başarılı.
- Mevcut Android uygulamasının üzerine kurulum doğrulandı.
- Skor, ayar ve başarım kalıcılığı korundu.
- Global Scene List: MainMenu (0), Main (1).
- Windows, Android ve Web Release profilleri mevcut.

## MemoryMZ Marka Kimliği

- Marka adı: MemoryMZ
- İsim kökeni: Memory + Mehmet Zahid
- Slogan: Flip. Match. Remember.
- Ana renkler: koyu mor ve altın.
- Oyun içi eski Hafıza Oyunu adı henüz değiştirilmedi.
- Marka tescili kesin olarak doğrulanmadı.

## itch.io Dağıtımı

- Geliştirici: https://zahidkaya1.itch.io
- Oyun: https://zahidkaya1.itch.io/memorymz
- Yayın erişimi: Restricted.
- Windows: v1.1.1 ZIP.
- Android: v1.1.1 APK.
- Web: deneysel test build.
- Arkadaş erişimi ve indirme testleri başarılı.
- Banner, kapak, arka plan ve oyun ekran görüntüleri eklendi.
- Yapay zekâ kullanım bildirimi eklendi.

### Web Paketleme

Web ZIP paketleri tar.exe ile hazırlanmalıdır.
Compress-Archive ile oluşturulan ilk pakette 404 hataları
gözlenmiş, tar.exe ile yeniden paketleme sorunu çözmüştür.

```powershell
tar.exe -a -c -f ".\Builds\Web\MemoryMZ-Web-Test.zip" -C ".\Builds\Web\UnityUpgradeTest" .
```

### Bilinen Web Sorunları

- Oyundan Çık butonu oyun alanının boş kalmasına neden oluyor.
- Standart Unity Web yükleme şablonu özelleştirilecek.
- Tarayıcı WebGL uyarıları incelenecek.
- Mobil tarayıcı uyumluluğu henüz doğrulanmadı.
- Resmî Web desteği v1.2.0 için planlanmaktadır.

## v1.1.2 — A1 Ayarlar ve Arayüz

Durum: Geliştirme ve manuel testler tamamlandı.

### Tamamlanan Özellikler

- Ana ses seviyesi (Master Volume).
- Ses seviyelerini koruyan genel sessize alma.
- Tooltip açma ve kapatma seçeneği.
- Skor ve başarımları koruyan ayar sıfırlama.
- Application.version üzerinden otomatik sürüm bilgisi.
- Dört kategorili, tek panelli ayarlar arayüzü.
- Arayüz hizalama ve taşma düzeltmeleri.
- Varsayılan görünüm karanlık tema olarak güncellendi.
- Varsayılan kart teması Şekiller olarak korundu.
- Mevcut oyuncuların kayıtlı tema tercihleri korundu.

### Test Sonuçları

| Test Grubu | Sonuç |
| --- | --- |
| Ses sistemi | 5/5 |
| Tooltip sistemi | 2/2 |
| Ayar sıfırlama ve veri koruması | 5/5 |
| Arayüz ve uyumluluk | 10/10 |
| Varsayılan karanlık tema | 4/4 |
| Toplam | 26/26 |

Test sonuçları geliştiricinin manuel test onayına dayanmaktadır.

## Sonraki Adım

A0 Unity Editor geçişi ve deneysel Web dağıtımı tamamlandı.

Sıradaki aşama: v1.1.2 A2 — Ana menü geliştirmeleri.

Ayrıntılı görevler ROADMAP.md ve BACKLOG.md belgelerindedir.

## İlgili Belgeler

- [README.md](README.md)
- [CHANGELOG.md](CHANGELOG.md)
- [ROADMAP.md](ROADMAP.md)
- [BACKLOG.md](BACKLOG.md)
