# Değişiklik Günlüğü

Bu projedeki önemli değişiklikler bu dosyada belgelenir.

## [1.1.3] - 2026-12-13

Oyun hissiyatı, animasyonlar, görsel efektler, ses ve erişilebilirlik güncellemesi. Geliştirme, testler ve yayın tamamlandı.

### Eklendi ve iyileştirildi

- Sıralı kart dağıtımı, isteğe bağlı tek kişilik geri sayım ve akıcı ön izleme geçişi; rekabet modlarında geri sayım yok.
- İyileştirilmiş kart açma/kapatma, üzerine gelme, basma, eşleşme ve titreme animasyonları; parçacık, parıltı, ipucu vurgusu ve kritik süre uyarısı.
- Kazanma, kaybetme ve beraberlik geri bildirimleri; zafer konfetisi, yeni rekor ve başarım animasyonları.
- Buton, panel ve sahne geçiş animasyonları.
- Çalışma zamanında üretilen retro ses efektleri, Android aksiyona özel titreşimleri ve doğru bot sonuç sesleri.
- Kalıcı animasyon, görsel efekt, hareket azaltma ve geri sayım tercihleri; Android'e özel titreşim kontrolü. Temel eşleşme işaretleri korunur.
- Tooltip metin taşması ve boş kutu düzeltmeleri; Editor ve Windows üzerinde doğrulandı.

### Düzeltildi

- B7.1: Tooltip satır kaydırma ve dinamik metin yüksekliği düzeltildi.
- B8.1: Windows build'inde boş tooltip paneli oluşması giderildi (Editor 8/8, Windows 8/8).
- Android ve Web profillerinde 1.1.3 sürümü ayarlandı ve build'ler yeniden alındı; Android Version Code 4 olarak ayarlandı. Web HTML sürümü ve APK manifestindeki 1.1.3 sürümü doğrulandı.

### Test ve dağıtım

- 32/32 ana geliştirme tamamlandı; geri sayım tercihi ve tooltip düzeltmeleri ek iyileştirmelerdir.
- Genel regresyon 39/39, Windows 36/36, Android 53/53, WebGL 43/43; son sürüm doğrulaması 8/8; toplam 358/358 sayısal manuel test onayı (geliştirici bildirimi). B7 ana testlerinin ayrı adedi bildirilmediğinden toplama dahil edilmedi.
- Android titreşimleri gerçek cihazda doğrulandı. Önceki oyuncu kayıtları korundu.
- Son sürüm numarası düzeltmesinden sonra Android/Web kısa doğrulaması 8/8 başarılı. APK manifesti: paket kimliği `com.zahidkaya.hafizaoyunu`, versionName 1.1.3, versionCode 4, min SDK 26, target/compile SDK 36, ARM64 ve VIBRATE izni doğrulandı.
- Profiler ön ölçümünde normal kare PlayerLoop 0,80 ms ve GC Alloc 0 B; bir menü yükleme karesinde Preload Single Step 231,13 ms. Ek optimizasyon ertelendi; GPU ve karşılaştırmalı ölçümler tamamlanmadı.
- GitHub Release 13 Aralık 2026 tarihinde yayımlandı; `v1.1.3` etiketi `72c92ad` yayın commit'ine bağlıdır. Üç dağıtım paketinin sunucudaki boyutları ve SHA-256 değerleri yerel paketlerle eşleşti.
- Restricted itch.io güncellemesi ve erişim/indirme kontrolleri geliştirici tarafından 10/10 onaylandı. Bu kontroller 358 manuel oyun testi toplamına eklenmedi.

| Platform | Dosya | Boyut |
| --- | --- | ---: |
| Windows x64 | MemoryMZ-v1.1.3-Windows-x64.zip | 40,51 MiB |
| Android ARM64 | MemoryMZ-v1.1.3-Android.apk | 34,87 MiB |
| WebGL (deneysel) | MemoryMZ-v1.1.3-Web.zip | 14,13 MiB |

### Bilinen sınırlamalar ve sonraki sürüm

- Web deneysel kalıyor; çıkış davranışı, özel şablon, mobil tarayıcı uyumluluğu ve Web optimizasyonu v1.2.0 kapsamında ele alınacak.
- Güncel ekran görüntüleri ve marka tescili ayrı işler olarak kalıyor.

## [1.1.2] - 2026-12-09

Kullanıcı deneyimi, veri uyumluluğu ve MemoryMZ markalaşması güncellemesi.

### Eklendi

- Ana ses seviyesi, genel sessize alma ve tooltip açma/kapama seçenekleri.
- Skor ve başarımları koruyan ayar sıfırlama, otomatik sürüm bilgisi ve dört kategorili tek ayarlar paneli.
- Nasıl oynanır ekranı, oyun modu ve zorluk açıklamaları, son başlatılan oyun tercihlerinin saklanması ve hızlı oyun.
- Tekrar oynama, yeniden başlatma ve ana menüye dönüş onayları; oyun modu ve zorluk göstergesi.
- Arka plana geçildiğinde otomatik duraklatma ve manuel devam.
- İlk oyun eğitimi ve masaüstü kısayolları (ESC, H, R, F11, F3, M).
- Renge ek olarak eşleşme işaretleri, kritik süre ve aktif oyuncu göstergeleri.
- Yeni rekor bildirimi ve önceki rekorla karşılaştırma.
- Kilitli başarım açıklamalarını gizleme seçeneği ve kazanılma tarihi bilgisi.
- MemoryMZ marka logosu, açılış ekranı, uygulama ve Android adaptif ikonları.
- Windows için tek seferlik otomatik PlayerPrefs kayıt aktarımı.

### Değiştirildi ve İyileştirildi

- Unity 6000.0.17f1 sürümünden Unity 6.3 LTS (6000.3.30f1) sürümüne geçildi.
- Yeni oyuncular için varsayılan görünüm karanlık tema oldu; mevcut tercihler korundu.
- Başarımlarda tarih bilgisi yoksa "Tarih bilinmiyor" gösterilir; sıfırlama başarımları, tarihleri ve ilerlemeyi temizler.
- Eski 7 × 4 çok zor skor anahtarı da okunur; 4 × 4 orta skor kaydı 4 × 5 skoruna karıştırılmaz.
- Windows kayıt aktarımı eski Registry alanını silmez, yeni değerlerin üzerine yazmaz; 4 ve 8 baytlık ses verileri desteklenir.
- Android paket kimliği ve imzalama anahtarı korundu; Version Code 3 olarak hedeflendi ve güncelleme testi başarılı oldu.
- Windows, Android ve deneysel Web profilleri MemoryMZ v1.1.2 için güncellendi.

### Test ve Dağıtım

- 25/25 ana geliştirme tamamlandı (A0–A7; varsayılan karanlık tema ek iyileştirmedir).
- A1–A7 ve Windows/Android sürüm testleri: 226/226 başarılı; geliştiricinin manuel onayına dayanır.
- A0 Unity geçişi: Editor 14/14, Windows 12/12, Android 15/15; yukarıdaki toplama dahil değildir.
- Editor aktarımı 23, Windows aktarımı 19 kayıtla doğrulandı; Android mevcut APK üzerine güncellendi.
- Deneysel Web build ve genel testler tamamlandı; sayısal test adedi raporlanmadı.
- Windows ve Web ZIP yapısı kontrol edildi; üç dağıtım paketi hazır.
- GitHub Release ve itch.io v1.1.2 yüklemeleri tamamlandı.

| Platform | Dosya | Boyut |
| --- | --- | ---: |
| Windows x64 | MemoryMZ-v1.1.2-Windows-x64.zip | 40,50 MiB |
| Android ARM64 | MemoryMZ-v1.1.2-Android.apk | 34,83 MiB |
| WebGL (deneysel) | MemoryMZ-v1.1.2-Web.zip | 14,13 MiB |

### Bilinen Sınırlamalar ve Sonraki Sürüm

- Web desteği deneysel; çıkış butonu davranışı, özel HTML şablonu, mobil tarayıcı desteği ve tarayıcı uyarıları v1.2.0 kapsamında değerlendirilecek.
- Marka tescili henüz doğrulanmadı. İngilizce README ve itch.io ekran görüntüleri güncellendi.
- v1.1.3: başlangıç geri sayımı, kart animasyonları, eşleşme ve sonuç efektleri, mobil titreşim, efekt ayarları. Kapsam taslaktır.

## [1.1.1] - 2026-12-08

Bu sürüm performans, optimizasyon, platform uyumluluğu ve
oynanış deneyimi iyileştirmelerine odaklanmaktadır.

### Eklendi

- FPS sınırı ayarlama sistemi.
- İsteğe bağlı FPS göstergesi.
- FPS göstergesinin ekran konumunu değiştirme desteği.
- FPSCounter ve PerformanceManager bileşenleri.

### Değiştirildi ve İyileştirildi

- Açılış, sahne geçişleri ve oyun içi performans analizleri gerçekleştirildi.
- Performans odaklı oyun ve arayüz kodu düzenlemeleri yapıldı.
- Şekil teması sprite import ayarları güncellendi.
- Windows ve Android ekran yerleşimleri iyileştirildi.
- Mobil arayüz ve Safe Area uyumluluğu geliştirildi.
- Ayarlar butonu ana menünün sağ üst köşesine sabitlendi.
- Ayarlar butonunun konumunu değiştirme seçeneği kaldırıldı.
- Ayarlar penceresinin yerleşimi sadeleştirildi.
- Eski ayarlar konumu kodları ve ilgili dil kayıtları kaldırıldı.
- Orta zorluk seviyesi yeniden dengelendi.

  | Özellik | Önceki değer | Yeni değer |
  | --- | --- | --- |
  | Kart düzeni | 4 × 4 | 4 × 5 |
  | Kart sayısı | 16 | 20 |
  | Kart çifti | 8 | 10 |
  | Süre | 60 saniye | 70 saniye |
  | Hamle | 24 | 30 |
  | İpucu | 2 | 2 |

- Diğer zorluk seviyelerinin mevcut dengesi korundu.
- Orta zorluk için yeni skor anahtarı kullanıldı.
- Önceki 4 × 4 skor kaydı yeni 4 × 5 skoruyla birleştirilmedi.

### Test ve Dağıtım

- Planlanan 11 geliştirme maddesi tamamlandı.
- Üç oyun modu ve dört zorluk seviyesi kontrol edildi.
- Windows ve Android genel testleri gerçekleştirildi.
- Masaüstü ve mobil ayarlar ekranları kontrol edildi.
- FPS ayarları, skorlar, başarımlar ve dil sistemi test edildi.
- Windows x64 ZIP ve Android APK paketleri oluşturuldu.
- Uygulama sürümü 1.1.1 olarak güncellendi.
- Android Bundle Version Code değeri 2 olarak güncellendi.

### Dağıtım Paketleri

| Platform | Dosya | Boyut |
| --- | --- | ---: |
| Windows x64 | HafizaOyunu-v1.1.1-Windows-x64.zip | 37,32 MB |
| Android ARM64 | HafizaOyunu-v1.1.1-Android.apk | 33,2 MB |

### Sonraki Sürüm

- Kullanıcı deneyimi iyileştirmeleri.
- Oyun içi yönlendirme ve açıklamalar.
- Birikimli ve çok koşullu başarımların geliştirilmesi.
- Ayrıntılı plan için ROADMAP.md ve BACKLOG.md dosyalarına bakınız.

## [1.1.0]

Bu sürüm, oyunun görsel tasarımını yeniler, Android desteğini ekler ve oyun deneyimini iyileştirir.

### Eklendi

- Windows x64 desteğine ek olarak Android ARM64 desteği ve imzalı APK dağıtım paketi.
- Mor ve altın renk paletine sahip yeni pixel art arayüz ve Pixelify Sans yazı tipi.
- Yeni uygulama ikonu, Android adaptive ikonları ve özel açılış ekranı.
- Mobil ekranlara uyarlanan arayüz, güvenli ekran alanı (Safe Area) desteği ve yatay ekran yönleri.
- Yanlış eşleşen kartlar için titreme animasyonu.
- İpucu gösterimi sona erdikten sonra başlayan 3 saniyelik bekleme süresi ve buton üzerinde geri sayım.
- Başarım ekranında ilerleme çubuğu ile tüm, açılan ve kilitli başarımları görüntüleme filtreleri.
- Yeni tasarıma uygun, Türkçe ve İngilizce açıklamalar içeren tooltip sistemi; masaüstünde fareyle bekleme, mobilde uzun basma desteği.

### Değiştirildi ve İyileştirildi

- Ana menü, ayarlar, zorluk seçimi, oyun içi HUD, skorlar, başarımlar, duraklatma ve oyun sonu ekranları yeniden tasarlandı.
- Aydınlık ve karanlık görünüm modları yeni arayüzle uyumlu hale getirildi.
- Zorluk seçim ekranına renk kodlu kart düzeni, süre ve hamle bilgileri eklendi.
- Tek kişilik moddaki hamle sınırları oyun dengesi için artırıldı:

  | Zorluk | Önceki sınır | Yeni sınır |
  | --- | ---: | ---: |
  | Kolay | 15 | 18 |
  | Orta | 19 | 24 |
  | Zor | 27 | 36 |
  | Çok Zor | 31 | 44 |

- Süre çubuğunun yeşil, sarı ve kırmızı arasındaki renk geçişleri yumuşatıldı.
- Oyun sonu ekranlarında sonuç ve yeni kazanılan başarım bildirimleri yeniden düzenlendi.
- Skor ve başarım sıfırlama işlemlerinde onay pencereleri kullanıldı.
- Mobil cihazlarda dokunmatik kontroller büyütüldü ve masaüstüne özgü tam ekran seçeneği gizlendi.
- Tooltip gösterimleri gerekli kontrollerle sınırlandırıldı; gösterim gecikmesi 0,8 saniye olarak düzenlendi.
- Türkçe ve İngilizce arayüz metinleri yeni tasarıma uyarlandı.
- TooltipManager eski giriş sistemi bağımlılığından yeni Unity Input System API'sine geçirildi.

### Düzeltildi

- Farklı ekran boyutlarında arayüz hizalama ve yerleşim sorunları.
- Tema ve dil değişikliklerinde bazı arayüz öğelerinin görsel tutarsızlıkları.
- Aydınlık görünümde altın renkli ikonların kontrast sorunları.
- Mobil cihazlarda uzun basma sırasında yanlışlıkla ipucu kullanılması.
- İpucu butonunun art arda kullanılmasıyla bekleme süresinin aşılması.

### Test ve Dağıtım

- Üç oyun modu, dört zorluk seviyesi, dört kart teması, iki dil ve iki görünüm test edildi.
- Genel kararlılık, ayar kalıcılığı, skor, başarım, ses, süre ve hamle sistemleri kontrol edildi.
- Yeni Input System uyumluluk testleri: 12/12 başarılı.
- Windows son regresyon testleri: 12/12 başarılı.
- Gerçek Android cihaz testleri: 31/31 başarılı.
- Windows ZIP paket testleri: 5/5 başarılı.
- Dağıtım dosyaları: Windows x64 ZIP ve Android ARM64 APK (Android 8.0 ve üzeri).

### Bilinen Sorunlar ve Sonraki Sürüm

- Bazı durumlarda görülen yüklenme gecikmeleri ve kısa takılmalar için v1.1.1 sürümünde performans analizi ve optimizasyon planlanmaktadır.
- Birikimli ve birden fazla koşula bağlı başarımların geliştirilmesi sonraki güncellemelere bırakılmıştır.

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
- Kart sprite vektör çizim hataları ve görsel kalitesi.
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
