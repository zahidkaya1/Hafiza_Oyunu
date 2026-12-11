# MemoryMZ — Geliştirme Backlog

Bu belge gelecekte değerlendirilecek geliştirme fikirlerini
ve teknik görevleri içerir. Tüm maddeler kesinleşmiş değildir.

## Yayın Öncesi Görevler

- [x] İngilizce README güncellemesi.
- [x] Git değişikliklerinin son kontrolü.
- [x] GitHub v1.1.1 Release oluşturulması.

## v1.1.2 — Tamamlanan Geliştirmeler ve Yayın Görevleri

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

## v1.1.3 — Aktif Geliştirme Görevleri

Durum: Kapsam onaylandı; geliştirme 11 Aralık 2026 tarihinde başlatıldı.

Ana geliştirme: 0/32. B0, B8 ve B9 destek aşamalarıdır; 32 ana göreve dahil değildir.

### B0 — Teknik hazırlık

- [x] Başlangıç Git durumu ve Unity sürümü kontrolü (d83c96f, temiz main, 6000.3.30f1).
- [x] Güncel proje belgeleri ve 20 C# scriptinin dışa aktarılması.
- [x] Mevcut kart animasyonları, başlangıç ön izlemesi ve oyun akışının ilk kaynak kod incelemesi.
- [ ] Plan belgelerinin yerelde uygulanması ve kontrolü.
- [ ] B0 yerel commit.

### B1 — Oyun başlangıcı (4 görev)

- [ ] Kartların sırayla dağıtılma animasyonu.
- [ ] 3, 2, 1, Başla geri sayımı.
- [ ] Geri sayım sırasında oyuncu girişlerinin engellenmesi.
- [ ] Kart ön izlemesinden oyuna akıcı geçiş.

### B2 — Kart animasyonları (6 görev)

- [ ] Kart açılma animasyonu.
- [ ] Kart kapanma animasyonu.
- [ ] Başarılı eşleşmede büyüme ve küçülme animasyonu.
- [ ] Yanlış eşleşme titremesinin iyileştirilmesi.
- [ ] Fareyle üzerine gelme efekti.
- [ ] Kart basma ve dokunma efekti.

### B3 — Oyun içi görsel efektler (5 görev)

- [ ] Başarılı eşleşmede parçacık efekti.
- [ ] Başarılı eşleşmede parıltı efekti.
- [ ] Yanlış eşleşmede görsel geri bildirim.
- [ ] İpucu gösterim efektinin iyileştirilmesi.
- [ ] Süre azalırken uyarı animasyonu.

### B4 — Oyun sonu efektleri (5 görev)

- [ ] Kazanma animasyonu.
- [ ] Konfeti efekti.
- [ ] Kaybetme animasyonu.
- [ ] Yeni rekor için özel görsel efekt.
- [ ] Başarım kazanma bildirimi animasyonu.

### B5 — Arayüz animasyonları (4 görev)

- [ ] Buton üzerine gelme animasyonu.
- [ ] Buton tıklama animasyonu.
- [ ] Panel açılma ve kapanma animasyonu.
- [ ] Menü ve sahne geçişlerinin yumuşatılması.

### B6 — Ses ve dokunsal geri bildirim (4 görev)

- [ ] Mevcut oyun seslerinin değerlendirilmesi.
- [ ] Eksik oyun efekt seslerinin eklenmesi.
- [ ] Android titreşim desteği.
- [ ] Oyun aksiyonlarına göre farklı titreşim geri bildirimleri.

### B7 — Ayarlar ve erişilebilirlik (4 görev)

- [ ] Animasyonları açma ve kapatma.
- [ ] Görsel efektleri açma ve kapatma.
- [ ] Titreşimi açma ve kapatma.
- [ ] Hareket azaltma seçeneği.

### B8 — Performans ve regresyon

- [ ] Üç mod, dört zorluk, dört kart teması, iki dil ve iki görünüm regresyonu.
- [ ] Eğitim, ön izleme, ipucu, bot, duraklatma, odak kaybı, yeniden başlatma ve sahne geçişi testleri.
- [ ] Animasyon açık/kapalı ve hareket azaltma seçenekleriyle skor, süre ve hamle kurallarının korunması.
- [ ] Windows, Android ve deneysel Web build/testleri; kayıt uyumluluğu.
- [ ] FPS ve efekt maliyetinin ölçülmesi; gereksiz tahsis ve nesne birikiminin kontrolü.

### B9 — Dokümantasyon ve yayın

- [ ] Sürüm bilgileri ve dağıtım paketleri.
- [ ] README (TR/EN), CHANGELOG, ROADMAP, BACKLOG ve PROJECT_STATUS güncellemeleri.
- [ ] Git güvenlik ve boşluk kontrolleri; yerel commit'lerin main dalına push edilmesi.
- [ ] v1.1.3 etiketi, GitHub Release ve Restricted itch.io güncellemesi.

### Teknik ilkeler

- Oyun mantığı, skor formülü, zorluk değerleri, kayıt anahtarları ve mevcut başarımlar korunur.
- Görsel efektler oyun durumundan ayrılır; bekleme süreleri ve giriş kilitleri bilinçli yönetilir.
- Animasyonlar duraklatma/odak kaybı, tekrar oynama ve sahne kapanışında güvenli temizlenir.
- Animasyon, efekt ve titreşim tercihleri geliştirme boyunca test edilebilir tasarlanır; B7'de kullanıcı ayarlarına bağlanır.
- Harici bağımlılık eklemeden önce mevcut Unity imkânları değerlendirilir; gelecekteki modern stil ve çocuk modu gözetilir.
- Test edilen her aşama Türkçe mesajla yerel commit edilir; push ve sürüm etiketi yayın aşamasında yapılır. Gerçek commit tarihleri korunur.

## Gelecek fikirler: v1.2.1 — Çocuk Modu ve Modern Görünüm

Durum: Önceliği öne alınan gelecek sürüm önerisi; ayrıntılı kapsam daha sonra kesinleştirilecek.

- [ ] Çocuk modu: büyük kartlar, ikon ağırlıklı kontroller, 4–12 kartlık düzenler, süre/hamle baskısı olmadan oyun.
- [ ] Hayvan, şekil, renk, sayı ve harf temaları; seslendirme ve ilişkisel eşleştirme (ör. sayı–nesne miktarı).
- [ ] 3–6 yaşa uygun tasarım; daha küçük çocuklarda bağımsız ekran kullanımını teşvik etmeyen ebeveyn rehberliği. Reklam, satın alma baskısı ve kişisel veri toplama olmaması hedefi.
- [ ] Klasik moddan bağımsız rahatlama modu, olumlu geri bildirim ve ebeveyn tercihleri.
- [ ] Pixel art görünümü koruyarak Modern / Standart stil seçeneği: net çizimler, okunaklı fontlar, daha sade kontroller.
- [ ] Ortak stil altyapısı: arayüz stili, açık/koyu görünüm ve kart teması bağımsız tutulur.

## Gelecek fikirler: v1.2.2 — Dil, Ayarlar ve Erişilebilirlik

Durum: Taslak.

- [ ] Ölçeklenebilir çeviri altyapısı; yeni dil adayları (Almanca, Fransızca, İspanyolca, Portekizce, Rusça, Arapça, Japonca, Çince, İtalyanca, Korece).
- [ ] Font kapsamı, uzun metin yerleşimi ve sağdan sola yazım desteğinin değerlendirilmesi.
- [ ] Kategorilere ayrılabilen genel, ses, görüntü, oynanış, özelleştirme, erişilebilirlik, veri ve ebeveyn ayarları.
- [ ] Yazı boyutu, yüksek kontrast, renk dışında işaretler ve sesli geri bildirim; hareket azaltma tercihleriyle uyumluluk.

## Özelleştirme

- [ ] Yeni kart temaları.
- [ ] Kart arkası tasarımları.
- [ ] Oyun arka planları.
- [ ] Yeni renk paletleri.
- [ ] Açılabilir kozmetik içerikler.
- [ ] Bağımsız arayüz stili, açık/koyu görünüm, kart görsel stili ve yazı boyutu.
- [ ] Kişisel fotoğraflarla kart teması oluşturma (14 görsel hedefi); kırpma, yerel saklama, düzenleme, içe/dışa aktarma, paylaşım ve gizlilik.
- [ ] Standart illüstrasyonlar, gerçek fotoğraflar, mevsimsel temalar ve müzik seçimi.

## Başarımlar ve İstatistikler

- [ ] Dört farklı kart temasıyla kazanma başarımı.
- [ ] Bütün zorluk seviyelerinde kazanma başarımı.
- [ ] Birikimli başarım koşulları.
- [ ] Birden fazla koşula bağlı başarımlar.
- [ ] Başarım ilerleme yüzdeleri.
- [ ] Toplam oynanan oyun sayısı.
- [ ] Kazanma ve kaybetme istatistikleri.
- [ ] Toplam eşleştirilen kart çifti.
- [ ] Oyun geçmişi.
- [ ] Kombo ve yıldız sistemleri.
- [ ] XP ve seviye sistemi; başarım ödülleri, unvanlar ve koleksiyon ekranı.
- [ ] Eski başarımları yeni ödüllere uyarlama ve sıfırlama kuralları.
- [ ] Kişisel gelişim takibi ve haftalık görevler; temel oyun ve erişilebilirlik seçenekleri kilitlenmez.

## Rekabet

- [ ] Bağımsız bot zorluk seviyesi.
- [ ] Yerel oyuncu isimleri ve profilleri.
- [ ] Rövanş sistemi.
- [ ] Tur bazlı maç sistemi.
- [ ] Oyuncular arası istatistikler.
- [ ] Turnuva modu ve tahta paylaşım kodu.

## Yeni Oyun Modları

- [ ] Sonsuz mod.
- [ ] Zamana karşı mod.
- [ ] Bölüm tabanlı mod.
- [ ] Günlük görevler.
- [ ] Özel kart düzeni ve oyun kuralları.
- [ ] Özel oyun oluşturucu, dinamik zorluk ve rahatlama modu; ayrı skor kuralları.
- [ ] Üçlü, sıralı, ilişkisel eşleştirme ve iş birliği modu.
- [ ] Günlük bulmaca; oyunu kaydetme ve devam etme.
- [ ] Memory Battle / RPG: canavar savaşları, bölüm, boss, ekipman ve yetenekler.
- [ ] Memory Farm, Treasure, Space, Builder ve Detective prototipleri.
- [ ] Oyun içi ansiklopedi.

## Çevrim İçi Özellikler

- [ ] Hesap sistemi.
- [ ] Çevrim içi oyun odaları.
- [ ] Arkadaş sistemi.
- [ ] Küresel liderlik tablosu.
- [ ] Bulut kayıtları.
- [ ] Platformlar arası oyun.

## Çoklu Platform ve Dağıtım

- [x] Deneysel WebGL build.
- [x] itch.io geliştirici hesabı ve oyun sayfası.
- [x] Web ZIP paketleme sorununun giderilmesi.
- [x] itch.io oynanabilirlik ve erişim testleri.
- [ ] Web çıkış butonunun gizlenmesi.
- [ ] Özel Web şablonu ve yükleme ekranı.
- [ ] Web arayüzünün dinamik ölçeklendirilmesi.
- [ ] Mobil tarayıcı testleri.
- [ ] WebGL uyarılarının incelenmesi.
- [ ] Web performans optimizasyonu.
- [ ] Kişisel web sitesine oyun entegrasyonu.
- [ ] Linux x64 desteği.
- [ ] macOS desteği.
- [ ] iOS desteği.
- [ ] itch.io herkese açık yayın hazırlıkları.
- [ ] Markalaşma sonrası ekran görüntülerinin yenilenmesi.

## Teknik İyileştirmeler

- [ ] Tekrarlanabilir performans ölçümleri.
- [ ] Açılış ve sahne geçiş sürelerinin ölçülmesi.
- [ ] Bellek kullanımının karşılaştırılması.
- [ ] Otomatik test altyapısının değerlendirilmesi.
- [x] v1.1.2 Windows ve Android eski oyuncu verileri için regresyon testleri.
- [ ] Sonraki sürümlerde kayıt uyumluluğu regresyon testlerinin tekrarlanması.
- [ ] Kod mimarisinin aşamalı iyileştirilmesi.
- [ ] Oyun mantığı, sunum, tema/stil ve oyun modu kurallarının ayrıştırılması.
- [ ] Fotoğraf içe aktarma ve yerel saklama için platform uyumluluğu ve gizlilik.
- [ ] Yerel kayıt yedekleme ve dışa aktarma.
- [ ] Güncel ekran görüntülerinin hazırlanması.
- [ ] Build ve paketleme işlemlerinin otomatikleştirilmesi.

## Görev Politikası

Yeni fikirler önce bu dosyaya eklenir.
Bir sürüme dahil edilecek görevler ROADMAP.md üzerinde belirlenir.
Tamamlanan değişiklikler CHANGELOG.md dosyasında belgelenir.
