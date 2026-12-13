# MemoryMZ — Geliştirme Yol Haritası

Bu belge projenin gelecek sürümlerine yönelik geliştirme
taslağını içerir. Sürüm kapsamları değiştirilebilir.

## v1.0.0 — İlk Sürüm

Durum: Yayımlandı.

- [x] Temel kart eşleştirme sistemi
- [x] Üç oyun modu
- [x] Dört zorluk seviyesi
- [x] Dört kart teması
- [x] Skor ve başarım sistemi
- [x] Türkçe ve İngilizce
- [x] Windows desteği

## v1.1.0 — Görsel Yenileme

Durum: Yayımlandı.

- [x] Pixel art arayüz
- [x] Android desteği
- [x] Mobil kontroller
- [x] Yeni ikonlar ve açılış ekranı
- [x] Oynanış dengesi
- [x] Tooltip sistemi
- [x] Başarım ekranı iyileştirmeleri

## v1.1.1 — Performans ve Optimizasyon

Durum: 8 Aralık 2026 tarihinde yayımlandı.

- [x] Performans analizi
- [x] Performans odaklı optimizasyonlar
- [x] FPS sınırı
- [x] FPS göstergesi ve konum ayarları
- [x] Windows ve mobil arayüz iyileştirmeleri
- [x] Safe Area iyileştirmeleri
- [x] Orta zorluk seviyesinin 4 × 5 yapılması
- [x] Ayarlar sisteminin sadeleştirilmesi
- [x] Windows ve Android testleri
- [x] Dağıtım paketleri
- [x] GitHub Release

## v1.1.2 — Kullanıcı Deneyimi ve Markalaşma

Durum: 25/25 ana geliştirme ve testler tamamlandı; 9 Aralık 2026 tarihinde yayımlandı.

### A0 — Unity Editor Güncellemesi

- [x] Unity 6.3 LTS (6000.3.30f1) sürümüne geçiş.
- [x] Unity Editor uyumluluk testleri (14/14).
- [x] Windows build testleri (12/12).
- [x] Android build testleri (15/15).
- [x] Deneysel Web build ve itch.io erişim testi.
- [x] Git commit ve push (c1c185d).

### A1 — Ayarlar ve Arayüz

- [x] Ayarları varsayılana döndürme; skor ve başarımları koruma.
- [x] Ana ses seviyesi kontrolü.
- [x] Ses seviyelerini koruyan genel sessize alma seçeneği.
- [x] Tooltip açma ve kapatma seçeneği.
- [x] Sürüm bilgisinin Application.version üzerinden gösterilmesi.
- [x] Tüm ayarların tek panelde, düzenli ve erişilebilir gösterilmesi.
- [x] Varsayılan görünümün karanlık tema yapılması.

### A2 — Ana Menü

- [x] Nasıl oynanır ekranı.
- [x] Oyun modlarının açıklamaları.
- [x] Zorluk seviyelerinin açıklamaları.
- [x] Son başlatılan oyun modu ve zorluğun hatırlanması.
- [x] Hızlı oyun başlatma seçeneği.

### A3 — Oyun Akışı

- [x] Tekrar oynama sisteminin iyileştirilmesi.
- [x] Yeniden başlatma onayı.
- [x] Ana menüye dönüş onayı.
- [x] Oyun modu ve zorluğun oyun ekranında gösterilmesi.
- [x] Uygulama arka plana alındığında otomatik duraklatma.

### A4 — Eğitim ve Erişilebilirlik

- [x] İlk oyun için öğretici sistem.
- [x] Klavye kısayolları (ESC, H, R, F11, F3, M).
- [x] Renk dışında görsel ayırt etme ve erişilebilirlik iyileştirmeleri.

### A5 — Skor ve Rekor Sistemi

- [x] Yeni rekor bildirimi.
- [x] Önceki rekorla karşılaştırma.

### A6 — Başarım Sistemi

- [x] Kilitli başarım açıklamalarını gizleme seçeneği.
- [x] Başarım kazanma tarihlerinin kaydedilmesi.
- Eski başarımlara doğrulanamayan tarihler atanmayacaktır.

### A7 — MemoryMZ Markalaşması

- [x] MemoryMZ marka kimliğinin oyun içine uygulanması.
- [x] Oyun adının belirlenmesi.
- [x] itch.io için görsel marka tasarımı.
- [x] Oyun içi başlık ve açılış ekranlarının güncellenmesi.
- [x] Uygulama ikonlarının değerlendirilmesi.
- [x] Product Name ve veri kalıcılığı uyumluluğunun kontrolü.
- [x] Türkçe README ve dağıtım dosyalarının MemoryMZ adına uyarlanması.
- [x] İngilizce README güncellemesi.
- [ ] GitHub depo adının değiştirilmesinin değerlendirilmesi (mevcut adres korunuyor).
- [ ] Resmî marka tescili ve isim uygunluğu araştırması.
- [x] Mevcut Android paket kimliği ve imzalama anahtarının korunması.
- [x] Windows (26/26) ve Android (26/26) son sürüm testleri, deneysel Web build ve testleri.
- [x] Windows ZIP, Android APK ve Web ZIP paketleri.
- [x] Git güvenlik kontrolü, commit/push, GitHub v1.1.2 Release ve itch.io güncellemesi.

## v1.1.3 — Oyun Hissiyatı (Game Feel & Polish)

Durum: Geliştirme 11 Aralık 2026 tarihinde başlatıldı; 13 Aralık 2026 tarihinde GitHub ve Restricted itch.io üzerinde yayımlandı.

Ana geliştirme: 32/32. B0, B8 ve B9 destek aşamalarıdır; 32 ana göreve dahil değildir.

### B0 — Teknik hazırlık

- [x] Başlangıç Git durumu ve Unity sürümü kontrolü (d83c96f, temiz main, 6000.3.30f1).
- [x] Güncel proje belgeleri ve 20 C# scriptinin dışa aktarılması.
- [x] Mevcut kart animasyonları, başlangıç ön izlemesi ve oyun akışının ilk kaynak kod incelemesi.
- [x] Plan belgelerinin yerelde uygulanması ve kontrolü.
- [x] B0 yerel commit.

### B1 — Oyun başlangıcı (4 görev)

- [x] Kartların sırayla dağıtılma animasyonu.
- [x] 3, 2, 1, Başla geri sayımı.
- [x] Geri sayım sırasında oyuncu girişlerinin engellenmesi.
- [x] Kart ön izlemesinden oyuna akıcı geçiş.

### B2 — Kart animasyonları (6 görev)

- [x] Kart açılma animasyonu.
- [x] Kart kapanma animasyonu.
- [x] Başarılı eşleşmede büyüme ve küçülme animasyonu.
- [x] Yanlış eşleşme titremesinin iyileştirilmesi.
- [x] Fareyle üzerine gelme efekti.
- [x] Kart basma ve dokunma efekti.

### B3 — Oyun içi görsel efektler (5 görev)

- [x] Başarılı eşleşmede parçacık efekti.
- [x] Başarılı eşleşmede parıltı efekti.
- [x] Yanlış eşleşmede görsel geri bildirim.
- [x] İpucu gösterim efektinin iyileştirilmesi.
- [x] Süre azalırken uyarı animasyonu.

### B4 — Oyun sonu efektleri (5 görev)

- [x] Kazanma animasyonu.
- [x] Konfeti efekti.
- [x] Kaybetme animasyonu.
- [x] Yeni rekor için özel görsel efekt.
- [x] Başarım kazanma bildirimi animasyonu.

### B5 — Arayüz animasyonları (4 görev)

- [x] Buton üzerine gelme animasyonu.
- [x] Buton tıklama animasyonu.
- [x] Panel açılma ve kapanma animasyonu.
- [x] Menü ve sahne geçişlerinin yumuşatılması.

### B6 — Ses ve dokunsal geri bildirim (4 görev)

- [x] Mevcut oyun seslerinin değerlendirilmesi.
- [x] Eksik oyun efekt seslerinin eklenmesi.
- [x] Android titreşim desteği.
- [x] Oyun aksiyonlarına göre farklı titreşim geri bildirimleri.

### B7 — Ayarlar ve erişilebilirlik (4 görev)

- [x] Animasyonları açma ve kapatma.
- [x] Görsel efektleri açma ve kapatma.
- [x] Titreşimi açma ve kapatma.
- [x] Hareket azaltma seçeneği.
- [x] Ek: Tek kişilik başlangıç geri sayımını açma/kapatma.
- [x] B7.1 tooltip taşma düzeltmesi.

### B8 — Performans ve regresyon

- [x] Üç mod, dört zorluk, dört kart teması, iki dil ve iki görünüm regresyonu.
- [x] Eğitim, ön izleme, ipucu, bot, duraklatma, odak kaybı, yeniden başlatma ve sahne geçişi testleri.
- [x] Animasyon açık/kapalı ve hareket azaltma seçenekleriyle skor, süre ve hamle kurallarının korunması.
- [x] Windows, Android ve deneysel Web build/testleri; kayıt uyumluluğu.
- [x] Profiler ön ölçümü ve statik kaynak incelemesi; ek optimizasyon ertelendi.
- [ ] Ayrıntılı karşılaştırmalı CPU/GPU ve bellek ölçümleri (gelecekte).
- [x] B8.1 Windows boş tooltip düzeltmesi (Editor 8/8, Windows 8/8).
- [x] 350/350 sayısal manuel test onayı; Windows 36/36, Android 53/53, WebGL 43/43.

### B9 — Dokümantasyon ve yayın

- [x] Üç platform için 1.1.3 build ve paketleri, Android profil Version Code 4; Web HTML sürümü doğrulandı.
- [x] Son 8 kısa sürüm doğrulama testi (8/8); toplam 358/358 manuel test.
- [x] Üç build profili ve APK manifesti doğrulandı (1.1.3, Version Code 4, ARM64, VIBRATE).
- [x] Nihai ZIP dosya listeleri, hash ve boyut kontrolü; GitHub paketleri ile eşleşme.
- [x] README (TR/EN), CHANGELOG, ROADMAP, BACKLOG ve PROJECT_STATUS ilk güncellemeleri uygulandı.
- [x] Son doğrulama kayıtları ve yayın commit'i (`72c92ad`).
- [x] Git boşluk, profil diff ve ignore kontrolleri; 10 commit main dalına push edildi.
- [x] v1.1.3 etiketi, GitHub Release (3/3 paket) ve Restricted itch.io güncellemesi (10/10).

### Teknik ilkeler

- Oyun mantığı, skor formülü, zorluk değerleri, kayıt anahtarları ve mevcut başarımlar korunur.
- Görsel efektler oyun durumundan ayrılır; bekleme süreleri ve giriş kilitleri bilinçli yönetilir.
- Animasyonlar duraklatma/odak kaybı, tekrar oynama ve sahne kapanışında güvenli temizlenir.
- Animasyon, efekt ve titreşim tercihleri geliştirme boyunca test edilebilir tasarlanır; B7'de kullanıcı ayarlarına bağlanır.
- Harici bağımlılık eklemeden önce mevcut Unity imkânları değerlendirilir; gelecekteki modern stil ve çocuk modu gözetilir.
- Test edilen her aşama Türkçe mesajla yerel commit edilir; push ve sürüm etiketi yayın aşamasında yapılır. Gerçek commit tarihleri korunur.

## v1.2.0 — Çoklu Platform Desteği

Durum: Planlandı.

### Web

- [x] Unity Web Build Support kurulumu.
- [x] Web Release profilinin oluşturulması.
- [x] İlk deneysel Web build.
- [x] itch.io özel test yayını.
- [x] v1.1.2 deneysel Web build ve genel testleri.
- [ ] Web için Oyundan Çık butonunun gizlenmesi.
- [ ] Özel MemoryMZ HTML şablonu.
- [ ] Özel yükleme ekranı ve favicon.
- [ ] Standart Unity Web logosunun kaldırılması.
- [ ] Dinamik ekran boyutlandırma.
- [ ] Mobil tarayıcı desteği.
- [ ] Tarayıcı uyarılarının incelenmesi.
- [ ] Web performans ve dosya boyutu optimizasyonu.
- [ ] Kişisel portföy sitesine entegrasyon.
- [ ] Herkese açık itch.io yayını.

### Linux

- [ ] Linux x64 Build Support kurulumu.
- [ ] Linux build ve uyumluluk testleri.
- [ ] Linux dağıtım paketi.

### Apple Platformları

- [ ] macOS build desteği.
- [ ] macOS uyumluluk ve dağıtım testleri.
- [ ] iOS build desteği.
- [ ] Xcode ve Mac erişimi.
- [ ] iPhone ve iPad uyumluluk testleri.
- [ ] Apple imzalama ve dağıtım gereksinimleri.

Apple platformları için sürüm hedefi,
gerekli donanım ve dağıtım koşullarına göre ertelenebilir.

## v1.2.1 — Çocuk Modu ve Modern Görünüm

Durum: Önceliği öne alınan gelecek sürüm önerisi; ayrıntılı kapsam daha sonra kesinleştirilecek.

- [ ] Çocuk modu: büyük kartlar, ikon ağırlıklı kontroller, 4–12 kartlık düzenler, süre/hamle baskısı olmadan oyun.
- [ ] Hayvan, şekil, renk, sayı ve harf temaları; seslendirme ve ilişkisel eşleştirme (ör. sayı–nesne miktarı).
- [ ] 3–6 yaşa uygun tasarım; daha küçük çocuklarda bağımsız ekran kullanımını teşvik etmeyen ebeveyn rehberliği. Reklam, satın alma baskısı ve kişisel veri toplama olmaması hedefi.
- [ ] Klasik moddan bağımsız rahatlama modu, olumlu geri bildirim ve ebeveyn tercihleri.
- [ ] Pixel art görünümü koruyarak Modern / Standart stil seçeneği: net çizimler, okunaklı fontlar, daha sade kontroller.
- [ ] Ortak stil altyapısı: arayüz stili, açık/koyu görünüm ve kart teması bağımsız tutulur.

## v1.2.2 — Dil, Ayarlar ve Erişilebilirlik

Durum: Taslak.

- [ ] Ölçeklenebilir çeviri altyapısı; yeni dil adayları (Almanca, Fransızca, İspanyolca, Portekizce, Rusça, Arapça, Japonca, Çince, İtalyanca, Korece).
- [ ] Font kapsamı, uzun metin yerleşimi ve sağdan sola yazım desteğinin değerlendirilmesi.
- [ ] Kategorilere ayrılabilen genel, ses, görüntü, oynanış, özelleştirme, erişilebilirlik, veri ve ebeveyn ayarları.
- [ ] Yazı boyutu, yüksek kontrast, renk dışında işaretler ve sesli geri bildirim; hareket azaltma tercihleriyle uyumluluk.

## v1.3.0 — Özelleştirme

Durum: Taslak.

- [ ] Yeni kart temaları
- [ ] Kart arkası seçenekleri
- [ ] Arka plan seçenekleri
- [ ] Ek renk paletleri
- [ ] Genişletilmiş görsel özelleştirme
- [ ] Pixel art, standart illüstrasyon ve gerçek fotoğraf kart görsel seçenekleri; arayüz stili ve renk görünümünden bağımsız seçim.
- [ ] Çocuk ve yüksek kontrast stillerinin değerlendirilmesi; yazı boyutu ve canlı ön izleme.
- [ ] Kişisel fotoğraflarla özel tema oluşturma: seçme, kırpma, ön izleme, isimlendirme, düzenleme, silme ve yerel saklama.
- [ ] 14 farklı görselle mevcut tüm zorlukları destekleme; daha az görselle uygun düzenleri sınırlama.
- [ ] Tema içe/dışa aktarma, paylaşım, platform izinleri ve fotoğraf gizliliğinin değerlendirilmesi.
- [ ] Mevsimsel temalar ve müzik seçimi.

## v1.4.0 — İstatistik ve Ödüller

Durum: Taslak.

- [ ] Birikimli başarımlar
- [ ] Çok koşullu başarımlar
- [ ] Başarım ilerleme göstergeleri
- [ ] Oyun geçmişi
- [ ] Ayrıntılı oyuncu istatistikleri
- [ ] Kombo sistemi
- [ ] Yıldız ve ödül sistemi
- [ ] Açılabilir kozmetik içerikler
- [ ] XP, seviye, oyuncu unvanları ve koleksiyon ekranı.
- [ ] Başarımlara doğrudan ödül bağlama; kart arkası, tema, ikon, arka plan, müzik ve animasyon açma.
- [ ] Temel oyun modları ve erişilebilirlik seçenekleri ödülle kilitlenmez.
- [ ] Önceden kazanılmış başarımların yeni ilerleme sistemine güvenli uyarlanması; sıfırlama kurallarının belirlenmesi.
- [ ] Kişisel gelişim takibi, haftalık görevler ve ödüller.

## v1.5.0 — Rekabet

Durum: Taslak.

- [ ] Bağımsız bot zorluk ayarı
- [ ] Oyuncu isimleri
- [ ] Rövanş sistemi
- [ ] Birden fazla turdan oluşan maçlar
- [ ] Yerel oyuncu profilleri
- [ ] Rekabet istatistikleri
- [ ] Turnuva modu, çok turlu karşılaşmalar ve aynı tahta paylaşım kodu.

## v1.6.0 — Yeni Oyun Modları

Durum: Taslak.

- [ ] Sonsuz oyun modu
- [ ] Zamana karşı oyun modu
- [ ] Bölüm tabanlı oyun modu
- [ ] Günlük görevler
- [ ] Özel oyun ayarları
- [ ] Özel oyun oluşturucu; kart düzeni, süre, hamle, ipucu ve ön izleme tercihleri.
- [ ] Üçlü, sıralı ve ilişkisel eşleştirme; iş birliği modu.
- [ ] Hazine avı ve isteğe bağlı dinamik zorluk; standart rekorlardan ayrı skorlar.
- [ ] Yarım kalan oyunu kaydetme ve devam etme; günlük bulmaca.

## v1.7.0 — Macera ve RPG

Durum: Taslak.

- [ ] Memory Battle: saldırı, kalkan, iyileşme ve özel güç kartlarıyla canavar savaşları.
- [ ] Bölümler, boss savaşları, karakter gelişimi, ekipman ve yetenekler.
- [ ] Ortak eşleştirme altyapısı ve ayrı oyun kuralları/ilerleme kayıtları.

## v1.8.0 — Yaratıcı Oyun Modları

Durum: Taslak; prototiplerle değerlendirilecek.

- [ ] Memory Farm — çiftlik, tohum, su ve hasat.
- [ ] Memory Treasure — harita parçaları, anahtar ve hazine.
- [ ] Memory Space — yakıt, gezegen ve uzay keşfi.
- [ ] Memory Builder — kaynak eşleştirme ve inşa etme.
- [ ] Memory Detective — ipuçları ve gizem çözme.
- [ ] Oyun içi ansiklopedi ve keşif içerikleri.

## v2.0.0 — Çevrim İçi Oyun

Durum: Uzun vadeli hedef.

- [ ] Hesap sistemi
- [ ] Çevrim içi oyun odaları
- [ ] Arkadaşlarla çevrim içi oyun
- [ ] Liderlik tabloları
- [ ] Bulut kayıt sistemi
- [ ] Platformlar arası oyun desteği

## Sürüm Politikası

- Patch sürümleri: Küçük iyileştirmeler ve hata düzeltmeleri; v1.1.3 ve v1.2.x hedefleri mevcut proje planlamasına göre korunur. Gelecekte yeni özellik sürümlerinin numaralandırması yeniden değerlendirilebilir.
- Minor sürümler: Yeni özellikler ve oyun mekanikleri.
- Major sürümler: Büyük mimari veya kapsam değişiklikleri.

Her sürümün kapsamı geliştirme başlamadan önce belirlenir.
