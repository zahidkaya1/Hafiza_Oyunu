# MemoryMZ — Proje Durumu

Son güncelleme: 11 Aralık 2026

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
| Son yayımlanan sürüm | v1.1.2 |
| Yayın durumu | Yayımlandı |
| Aktif geliştirme sürümü | v1.1.3 |
| Android Version Code | v1.1.2 hedefi: 3 |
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

- Windows\v1.1.2
- Android\v1.1.2
- Web\v1.1.2
- Önceki v1.1.1 ve UnityUpgradeTest klasörleri geçmiş testler için kullanılabilir.

### Dağıtım Dosyaları

| Paket (Builds altında) | Bayt | MiB |
| --- | ---: | ---: |
| Windows\MemoryMZ-v1.1.2-Windows-x64.zip | 42465255 | 40,50 |
| Android\v1.1.2\MemoryMZ-v1.1.2-Android.apk | 36520274 | 34,83 |
| Web\MemoryMZ-v1.1.2-Web.zip | 14812146 | 14,13 |

Build dosyaları Git deposuna eklenmez. Üç paket için git check-ignore doğrulandı.
Windows ve Web ZIP içerik yapısı kontrol edildi.
Dağıtım paketleri GitHub Releases ve itch.io üzerinden sunulmaktadır. Web sürümü şimdilik özel deneysel test yayınıdır.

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
- Windows: v1.1.2 ZIP.
- Android: v1.1.2 APK.
- Web: v1.1.2 deneysel build.
- v1.1.2 paketleri itch.io üzerinde güncellendi.
- Arkadaş erişimi ve indirme testleri başarılı.
- Banner, kapak, arka plan ve oyun ekran görüntüleri eklendi.
- Yapay zekâ kullanım bildirimi eklendi.

### Web Paketleme

Web ZIP paketleri tar.exe ile hazırlanmalıdır.
Compress-Archive ile oluşturulan ilk pakette 404 hataları
gözlenmiş, tar.exe ile yeniden paketleme sorunu çözmüştür.

```powershell
tar.exe -a -c -f ".\Builds\Web\MemoryMZ-v1.1.2-Web.zip" -C ".\Builds\Web\v1.1.2" .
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

## v1.1.3 — Aktif Geliştirme

Başlangıç: 11 Aralık 2026. Son yayımlanan sürüm v1.1.2 olarak korunur.
Başlangıç noktası: main / d83c96f; Unity 6000.3.30f1; çalışma dizini temiz.

| Aşama | Ana görev | Durum |
| --- | ---: | --- |
| B0 — Teknik hazırlık | — | Belgeler ve ilk kod analizi; yerel uygulama/commit bekleniyor |
| B1 — Oyun başlangıcı | 0/4 | Bekliyor |
| B2 — Kart animasyonları | 0/6 | Bekliyor |
| B3 — Oyun içi efektler | 0/5 | Bekliyor |
| B4 — Oyun sonu efektleri | 0/5 | Bekliyor |
| B5 — Arayüz animasyonları | 0/4 | Bekliyor |
| B6 — Ses ve titreşim | 0/4 | Bekliyor |
| B7 — Ayarlar ve erişilebilirlik | 0/4 | Bekliyor |
| B8 — Regresyon ve platform testleri | — | Bekliyor |
| B9 — Dokümantasyon ve yayın | — | Bekliyor |
| Toplam | 0/32 | %0 |

### İlk kaynak kod analizi

- 20 C# scripti incelenmek üzere dışa aktarıldı. Card.cs mevcut çevirme (iki aşama, varsayılan 0,12 sn/aşama) ve eşleşme büyüme efektlerini içeriyor; B2'de iyileştirilecek.
- GameManager.cs ilk eğitimden sonra kartları oluşturuyor; mevcut kart ön izlemesi yalnız tek kişilik modda ve ayar açıksa çalışıyor. B1'de dağıtım, geri sayım ve giriş kilidi birlikte ele alınacak.
- Mevcut oyun saati ilk kart seçildiğinde başlıyor. Başlangıç animasyonları puan veya hamle tüketmeyecek. Ön izleme süresi, giriş kilidi, duraklatma, odak kaybı ve yeniden başlatma birlikte test edilecek.
- Mevcut yanlış eşleşme titremesi mismatchDelay içine sığıyor; yeni efektler oyun beklemelerini gereksiz uzatmayacak.
- PixelGameUI ve PixelUiSkin mevcut arayüzün temelidir. Yeni sunum bileşenleri gelecekteki modern stil ve çocuk modu düşünülerek geliştirilecek.
- Animasyonlar için tek kontrol noktası ve yaşam döngüsü temizliği; B7 ayarlarına hazırlık. Görsel RNG oyun tahtası/bot RNG'sini etkilememeli.
- Son eşleşme ile sonuç ekranı arasındaki beklemede sürenin işlemeye devam etmesi ve rekabetçi sonuçların ayrı kazanma/kaybetme/beraberlik durumları B2–B4 regresyonunda incelenecek. Bu aşamada davranış değişikliği yapılmadı.

### Git çalışma biçimi

Her tamamlanıp test edilen aşamadan sonra Türkçe mesajla yerel commit yapılır. Push ve v1.1.3 etiketi yayın aşamasına bırakılır; v1.1.2 etiketi değiştirilmez. Başlangıç yerel tag listesinde v1.1.1 görünmedi; uzak tag durumu daha sonra kontrol edilecek.

### Uzun vadeli plan

v1.2.0 çoklu platform hedefi korunuyor. Çocuk modu ve modern görünüm önceliği artırıldı (v1.2.1 önerisi); v1.2.2 dil/ayar/erişilebilirlik; v1.3.0 kişiselleştirme ve fotoğraf temaları; v1.4.0 ilerleme/ödül; v1.5.0 rekabet; v1.6.0 yeni modlar; v1.7.0 RPG; v1.8.0 yaratıcı modlar; v2.0.0 çevrim içi oyun. Gelecek sürüm numaraları ve kapsamları taslaktır. Pixel art korunur; modern stil alternatif olur.

## Sonraki Adım

B0 plan değişikliklerini uygula, Git diff kontrolünü yap ve yerel commit oluştur. Ardından B1 oyun başlangıcı geliştirmesine geç. Ayrıntılı görevler ROADMAP.md ve BACKLOG.md belgelerindedir.

## İlgili Belgeler

- [README.md](README.md)
- [CHANGELOG.md](CHANGELOG.md)
- [ROADMAP.md](ROADMAP.md)
- [BACKLOG.md](BACKLOG.md)
