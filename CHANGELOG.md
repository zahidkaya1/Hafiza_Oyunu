# Değişiklik Günlüğü

Bu projedeki önemli değişiklikler bu dosyada belgelenir.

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
