# Hafıza Oyunu — Proje Durumu

Son güncelleme: 8 Aralık 2026

## Proje Kimliği

| Bilgi | Değer |
| --- | --- |
| Proje | Hafıza Oyunu |
| İngilizce adı | Memory Game |
| Geliştirici | Mehmet Zahid Kaya |
| Geliştirme modeli | Bireysel |
| Unity | 6000.0.17f1 |
| Programlama dili | C# |
| Oyun türü | 2D kart eşleştirme |
| Platformlar | Windows x64, Android ARM64 |
| Son yayımlanan sürüm | v1.1.1 |
| Sonraki planlanan sürüm | v1.1.2 |
| Android Version Code | 2 |
| Git dalı | main |
| Repo | https://github.com/zahidkaya1/Hafiza_Oyunu |

## Geliştirme Ortamı

- Windows 11
- Unity Editor ve C# kod düzenleyicisi
- PowerShell
- Git ve GitHub
- Unity Profiler ve Profile Analyzer
- Yerel proje: E:\Projeler\Hafiza

Geliştirme Unity Editor ve C# üzerinden yürütülmektedir.
Toplu değişiklikler gerektiğinde PowerShell kullanılmaktadır.
Git commit mesajları Türkçe yazılmaktadır.

## Teknik Mimari

- Unity UI ve TextMeshPro
- Unity Input System
- PlayerPrefs ile yerel veri kalıcılığı
- Windows için Mono
- Android için IL2CPP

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

### Dağıtım Dosyaları

- Windows\HafizaOyunu-v1.1.1-Windows-x64.zip
- Android\v1.1.1\HafizaOyunu-v1.1.1-Android.apk

Build dosyaları Git deposuna eklenmez.
Dağıtım paketleri GitHub Releases üzerinden yayımlanır.

## Sonraki Adım

v1.1.1 yayın işlemleri tamamlandı.

Sonraki aşama: v1.1.2 kapsamının belirlenmesi ve geliştirme planının hazırlanması.

## İlgili Belgeler

- [README.md](README.md)
- [CHANGELOG.md](CHANGELOG.md)
- [ROADMAP.md](ROADMAP.md)
- [BACKLOG.md](BACKLOG.md)
