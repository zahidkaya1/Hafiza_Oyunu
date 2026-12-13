# MemoryMZ — Proje Durumu

Son güncelleme: 13 Aralık 2026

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
| Son yayımlanan sürüm | v1.1.3 |
| Yayın durumu | 13 Aralık 2026 — GitHub ve Restricted itch.io üzerinde yayımlandı |
| Sonraki planlanan sürüm | v1.2.0 (kapsam belirleme; geliştirme henüz başlatılmadı) |
| Android Version Code | v1.1.3: 4 (APK manifestinde doğrulandı) |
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
| PixelMenuHeader.cs | MemoryMZ ana menü başlığı ve dekoratif kartlar |
| PlayerPrefsMigration.cs | Windows Editor ve oyuncu kayıtlarının tek seferlik aktarımı |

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
- Ana ses, sessize alma, tooltip ve ayar sıfırlama; varsayılan karanlık tema.
- Nasıl oynanır, mod/zorluk açıklamaları ve hızlı oyun.
- Oyun akışı onayları, tekrar oynama ve otomatik duraklatma.
- İlk oyun eğitimi, masaüstü kısayolları ve erişilebilirlik işaretleri.
- Önceki rekor karşılaştırması ve yeni rekor bildirimi.
- Başarım kazanılma tarihleri ve kilitli açıklamaları gizleme.
- MemoryMZ logo, ikon ve açılış ekranı.
- v1.1.3: kart ve arayüz animasyonları, oyun içi ve sonuç efektleri, retro sesler, Android titreşimleri ve beş yeni erişilebilirlik/efekt tercihi.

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
- Tarihi bulunmayan eski başarımlar "Tarih bilinmiyor" olarak gösterilir.
- Windows: eski Hafıza Oyunu Registry kayıtları salt okunur biçimde okunur, eksik veriler MemoryMZ PlayerPrefs alanına yazılır. İşlem tamamlandığında işaretlenir, yeni kayıtların üzerine yazılmaz.
- Windows aktarımında ses verilerinin 4/8 bayt biçimleri desteklenir; Editor ve Windows build kayıtları ayrı tutulur.
- Android: paket kimliği `com.zahidkaya.hafizaoyunu` ve önceki imzalama anahtarı korunur.
- Web: tarayıcı depolaması yayın adresi ve çalışma ortamına bağlıdır; eski Web verileri için ayrı yükseltme testi sayısı raporlanmadı.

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

- Windows\v1.1.3
- Android\v1.1.3
- Web\v1.1.3
- v1.1.2 klasörleri önceki yayın için korunur.
- Önceki v1.1.1 ve UnityUpgradeTest klasörleri geçmiş testler için kullanılabilir.

### Dağıtım Dosyaları (v1.1.3)

| Paket (Builds altında) | Bayt | MiB |
| --- | ---: | ---: |
| Windows\MemoryMZ-v1.1.3-Windows-x64.zip | 42477459 | 40,51 |
| Android\v1.1.3\MemoryMZ-v1.1.3-Android.apk | 36562430 | 34,87 |
| Web\MemoryMZ-v1.1.3-Web.zip | 14812957 | 14,13 |
| Toplam | 93852846 | 89,51 |

### Önceki v1.1.2 dağıtım dosyaları

| Paket (Builds altında) | Bayt | MiB |
| --- | ---: | ---: |
| Windows\MemoryMZ-v1.1.2-Windows-x64.zip | 42465255 | 40,50 |
| Android\v1.1.2\MemoryMZ-v1.1.2-Android.apk | 36520274 | 34,83 |
| Web\MemoryMZ-v1.1.2-Web.zip | 14812146 | 14,13 |

Build dosyaları Git deposuna eklenmez. Üç paket için git check-ignore doğrulandı.
Windows ve Web ZIP içerik yapısı kontrol edildi.
Dağıtım paketleri GitHub Releases ve itch.io üzerinden sunulmaktadır. Web sürümü şimdilik özel deneysel test yayınıdır.

### v1.1.3 paketleri — SHA-256

| Platform | Dosya | SHA-256 |
| --- | --- | --- |
| Windows x64 | `MemoryMZ-v1.1.3-Windows-x64.zip` | `06E65AF14FA3EDE575BBAB7B54C7BE5885D0627D43F514CBCDB584AE32A47821` |
| Android ARM64 | `MemoryMZ-v1.1.3-Android.apk` | `FEC34BAB15FE7C50AB47499AF3E940CBE0D65C04C2336CF3A158127DF88E224C` |
| WebGL (deneysel) | `MemoryMZ-v1.1.3-Web.zip` | `D00DB5263A702D10BE8BAD3FB1C638DE23E042EA25D938EAF011102672ACEAEB` |

Windows ve son Web ZIP dosya listeleri, APK manifesti, nihai yerel paket boyutları ve SHA-256 değerleri kontrol edildi. GitHub Release üzerindeki üç paketin boyutları ve sunucu SHA-256 değerleri yerel kayıtlarla birebir eşleşti. Tam arşiv açma/CRC testi ayrıca raporlanmadı. [GitHub Release v1.1.3](https://github.com/zahidkaya1/Hafiza_Oyunu/releases/tag/v1.1.3).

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
- Oyun içi başlık, Product Name, ikonlar ve açılış ekranı MemoryMZ olarak güncellendi.
- GitHub depo adresi ve Android paket kimliği korunuyor.
- Marka tescili kesin olarak doğrulanmadı.

## itch.io Dağıtımı

- Geliştirici: https://zahidkaya1.itch.io
- Oyun: https://zahidkaya1.itch.io/memorymz
- Yayın erişimi: Restricted.
- Windows: v1.1.3 ZIP.
- Android: v1.1.3 APK.
- Web: v1.1.3 deneysel build; tarayıcıda oynatma seçeneği açık.
- v1.1.3 paketleri yüklendi, önceki v1.1.2 paketleri kaldırıldı; Türkçe/İngilizce açıklamalar güncellendi.
- Tarayıcıda açılış ve sürüm bilgisi ile Windows/Android indirme bağlantıları geliştirici tarafından doğrulandı. B9.8: 10/10 onay.
- Banner, kapak, arka plan ve oyun ekran görüntüleri eklendi.
- Yapay zekâ kullanım bildirimi eklendi.

### Web Paketleme

Web ZIP paketleri tar.exe ile hazırlanmalıdır.
Compress-Archive ile oluşturulan ilk pakette 404 hataları
gözlenmiş, tar.exe ile yeniden paketleme sorunu çözmüştür.

```powershell
tar.exe -a -c -f ".\Builds\Web\MemoryMZ-v1.1.3-Web.zip" -C ".\Builds\Web\v1.1.3" .
```

### Bilinen Web Sorunları

- v1.1.2 sürümünde Oyundan Çık butonu oyun alanını boş bırakabiliyordu; v1.1.3 testinde donma gözlenmedi. Web çıkış davranışının platforma özel düzenlenmesi v1.2.0 kapsamındadır.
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

## v1.1.2 — Genel Geliştirme ve Test Durumu

25/25 ana geliştirme tamamlandı; 9 Aralık 2026 tarihinde yayımlandı.

| Aşama | Ana görev | Manuel test |
| --- | ---: | ---: |
| A0 — Unity Editor | 1/1 | 41/41 (ayrı) |
| A1 — Ayarlar | 6/6 | 26/26 |
| A2 — Ana menü | 5/5 | 25/25 |
| A3 — Oyun akışı | 5/5 | 29/29 |
| A4 — Eğitim ve erişilebilirlik | 3/3 | 30/30 |
| A5 — Skor | 2/2 | 23/23 |
| A6 — Başarımlar | 2/2 | 24/24 |
| A7 — Marka ve Editor aktarımı | 1/1 | 17/17 |
| Windows Release | — | 26/26 |
| Android Release | — | 26/26 |
| Web Release (deneysel) | — | Tamamlandı; adet belirtilmedi |
| Toplam | 25/25 | 226/226 (A0 ve Web hariç) |

Test sonuçları geliştiricinin manuel onayına dayanmaktadır. A0 testleri 14 Editor + 12 Windows + 15 Android olarak ayrı raporlanmıştır. Kayıt aktarımı Editor'de 23, Windows build'inde 19 kayıtla başarılı oldu. Android eski uygulama üzerine kurulum ve veri uyumluluğu doğrulandı.

### Yayın Kontrolü

- [x] A0–A7 geliştirme ve manuel testleri
- [x] Windows ve Android yükseltme testleri
- [x] Deneysel Web build ve testleri
- [x] Üç platformun dağıtım paketleri
- [x] Windows ve Web ZIP yapısı kontrolü
- [x] Build paketlerinin Git tarafından yok sayılması
- [x] Türkçe README, CHANGELOG, ROADMAP, BACKLOG, PROJECT_STATUS güncelleme paketi hazır
- [x] İngilizce README güncellemesi
- [x] Build Profile ve proje ayarlarında gizli bilgi ön kontrolü
- [x] Git commit ve push
- [x] GitHub v1.1.2 Release ve üç paket yüklemesi
- [x] itch.io v1.1.2 yüklemeleri ve erişim testi
- [ ] Markalaşma sonrası ekran görüntülerinin yenilenmesi

## v1.1.3 — Tamamlanan Geliştirme ve Yayın

Başlangıç: 11 Aralık 2026. Yayın: 13 Aralık 2026. Başlangıç noktası main / d83c96f; Unity 6000.3.30f1.

| Aşama | Ana görev | Durum |
| --- | ---: | --- |
| B0 — Teknik hazırlık | — | Tamamlandı |
| B1 — Oyun başlangıcı | 4/4 | Tamamlandı |
| B2 — Kart animasyonları | 6/6 | Tamamlandı |
| B3 — Oyun içi efektler | 5/5 | Tamamlandı |
| B4 — Oyun sonu efektleri | 5/5 | Tamamlandı |
| B5 — Arayüz animasyonları | 4/4 | Tamamlandı |
| B6 — Ses ve titreşim | 4/4 | Android cihaz testi dahil tamamlandı |
| B7 — Ayarlar ve erişilebilirlik | 4/4 | Geliştirme tamamlandı |
| B8 — Regresyon ve platform testleri | — | Genel testler tamamlandı; ek optimizasyon ertelendi |
| B9 — Dokümantasyon ve yayın | — | Yayın tamamlandı; kapanış belgeleri |
| Toplam | 32/32 | %100 özellik geliştirme |

### Sayısal manuel testler

| Test grubu | Sonuç |
| --- | ---: |
| B1 — Başlangıç düzeltmesi | 10/10 |
| B2 — Kart animasyonları | 26/26 |
| B3 — Oyun içi efektler | 28/28 |
| B4 — Oyun sonu efektleri | 29/29 |
| B5 — Arayüz animasyonları | 30/30 |
| B6 — Editor ses testleri | 30/30 |
| B7.1 — Tooltip | 10/10 |
| B8 — Genel regresyon | 39/39 |
| B8.1 — Editor | 8/8 |
| B8.1 — Windows doğrulaması | 8/8 |
| Windows | 36/36 |
| Android (titreşim dahil) | 53/53 |
| WebGL | 43/43 |
| B9 — Son Android/Web sürüm doğrulaması | 8/8 |
| Toplam | 358/358 |

Testler geliştiricinin manuel bildirimine dayanır. B1 ilk testlerinin ve B7 ana testlerinin ayrı sayısal onayı yoktur; toplamda yalnız açıkça bildirilen adetler kullanıldı. Son Android/Web yeniden build doğrulaması 8/8 başarılı; önceki 350 test ile birlikte toplam 358 manuel test. APK manifesti ve profil kontrolleri bu toplama dahil değildir.

### Performans ve açık işler

- Statik ön inceleme ve Editor Profiler ön ölçümü yapıldı. Normal kare 16234: PlayerLoop 0,80 ms, GC Alloc 0 B. Kare 16842: toplam CPU 281,94 ms, Preload Single Step 231,13 ms, MenuManager.Start 16,88 ms. Bu tekil örnekler genel performans garantisi değildir.
- Ek optimizasyon, GPU ölçümü ve karşılaştırmalı ölçümler ertelendi; platformlarda belirgin takılma olmadığı bildirildi.
- B7.1 metin taşması ve B8.1 Windows boş tooltip düzeltmeleri doğrulandı.
- Windows, Android ve Web sürümleri profil düzeyinde 1.1.3 olarak ayarlandı; Android Version Code 4. Üç profil diff kontrolü ve Git boşluk kontrolü başarılı. APK manifesti doğrulandı: `com.zahidkaya.hafizaoyunu`, versionName 1.1.3, versionCode 4, min SDK 26, target/compile SDK 36, arm64-v8a, VIBRATE izni. Son Android/Web çalışma kontrolleri 8/8 başarılı.
- Web çıkış davranışı ve mobil tarayıcı desteği v1.2.0 kapsamındadır; eski ekran görüntülerinin yenilenmesi ve marka tescili bekliyor.

### Git çalışma biçimi

- 568ec6f (B0), df545bf (B1), 6990ee9 (B2), 7c071cf (B3), b884121 (B4), 91dff92 (B5), c09876d (B6), 50a1735 (B7/B7.1), bdfc777 (B8.1).
- Yayın commit'i: `72c92ad7e9d13013bf445b09d7b0fed847ebc14c` (13 Aralık 2026). 10 geliştirme/yayın commit'i main dalına push edildi; `v1.1.3` açıklamalı etiketi bu commit'e bağlıdır. Yayın sonrası belge commit'i etiketi değiştirmez.
- Türkçe commit mesajları ve gerçek commit tarihleri korunur. v1.1.2 etiketi değiştirilmez. Uzak v1.1.1 tag durumu ayrıca değerlendirilecek.

### Yayın kontrolü

- [x] 32 ana özellik, genel regresyon ve ilk üç platform testi.
- [x] Üç platform build'i ve yayın paketleri; Android/Web sürüm düzeltmesi ve yeniden build.
- [x] Son Android/Web kısa doğrulama (8/8), APK manifesti ve üç build profili kontrolü.
- [x] Nihai ZIP dosya listeleri, hash ve boyut kontrolü; GitHub paketleri ile eşleşme.
- [x] Altı belge güncellemesinin yerelde uygulanması.
- [x] Son doğrulama kayıtları ve yayın commit'i (`72c92ad`).
- [x] Build Profile diff ve Git boşluk kontrolü.
- [x] Build Profile diff, Git ignore ve yayın commit'i kontrolü.
- [x] GitHub push, v1.1.3 tag ve Release (üç paket).
- [x] Restricted itch.io güncellemesi ve yayın sonrası kontroller (10/10 geliştirici onayı).

### Uzun vadeli plan

v1.2.0 çoklu platform; v1.2.1 çocuk modu ve modern görünüm; v1.2.2 dil/ayar/erişilebilirlik; v1.3.0 kişiselleştirme; v1.4.0 ilerleme/ödül; v1.5.0 rekabet; v1.6.0 yeni modlar; v1.7.0 RPG; v1.8.0 yaratıcı modlar; v2.0.0 çevrim içi oyun. Gelecek kapsamları taslaktır. Pixel art korunur; modern stil alternatif olur.

## Sonraki Adım

Yayın sonrası belge güncellemesini commit/push ile kapat. Ardından v1.2.0 kapsamı kesinleştirilecek; Web desteği ve çoklu platform hedefleri önceliklidir.

## İlgili Belgeler

- [README.md](README.md)
- [CHANGELOG.md](CHANGELOG.md)
- [ROADMAP.md](ROADMAP.md)
- [BACKLOG.md](BACKLOG.md)
