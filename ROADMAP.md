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

Durum: Geliştiriliyor.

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

- [ ] Nasıl oynanır ekranı.
- [ ] Oyun modlarının açıklamaları.
- [ ] Zorluk seviyelerinin açıklamaları.
- [ ] Son seçilen oyun modu ve zorluğun hatırlanması.
- [ ] Hızlı oyun başlatma seçeneği.

### A3 — Oyun Akışı

- [ ] Tekrar oynama sisteminin iyileştirilmesi.
- [ ] Yeniden başlatma onayı.
- [ ] Ana menüye dönüş onayı.
- [ ] Oyun modu ve zorluğun oyun ekranında gösterilmesi.
- [ ] Uygulama arka plana alındığında otomatik duraklatma.

### A4 — Eğitim ve Erişilebilirlik

- [ ] İlk oyun için öğretici sistem.
- [ ] Klavye kısayolları (ESC, H, R, F11, F3, M).
- [ ] Renk dışında görsel ayırt etme ve erişilebilirlik iyileştirmeleri.

### A5 — Skor ve Rekor Sistemi

- [ ] Yeni rekor bildirimi.
- [ ] Önceki rekorla karşılaştırma.

### A6 — Başarım Sistemi

- [ ] Kilitli başarım açıklamalarını gizleme seçeneği.
- [ ] Başarım kazanma tarihlerinin kaydedilmesi.
- Eski başarımlara doğrulanamayan tarihler atanmayacaktır.

### A7 — MemoryMZ Markalaşması

- [ ] MemoryMZ marka kimliğinin oyun içine uygulanması.
- [x] Oyun adının belirlenmesi.
- [x] itch.io için görsel marka tasarımı.
- [ ] Oyun içi başlık ve açılış ekranlarının güncellenmesi.
- [ ] Uygulama ikonlarının değerlendirilmesi.
- [ ] Product Name ve veri kalıcılığı uyumluluğunun kontrolü.
- [ ] README, dağıtım dosyaları ve depo adının değerlendirilmesi.
- [ ] Resmî marka tescili ve isim uygunluğu araştırması.
- [ ] Mevcut Android paket kimliği ve imzalama anahtarının korunması.

## v1.1.3 — Oyun Hissiyatı

Durum: Taslak.

- [ ] Başlangıç geri sayımı
- [ ] Kart animasyonları
- [ ] Eşleşme efektleri
- [ ] Kazanma ve kaybetme efektleri
- [ ] Mobil titreşim desteği
- [ ] Animasyon ve efekt ayarları

## v1.2.0 — Çoklu Platform Desteği

Durum: Planlandı.

### Web

- [x] Unity Web Build Support kurulumu.
- [x] Web Release profilinin oluşturulması.
- [x] İlk deneysel Web build.
- [x] itch.io özel test yayını.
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

## v1.3.0 — Özelleştirme

Durum: Taslak.

- [ ] Yeni kart temaları
- [ ] Kart arkası seçenekleri
- [ ] Arka plan seçenekleri
- [ ] Ek renk paletleri
- [ ] Genişletilmiş görsel özelleştirme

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

## v1.5.0 — Rekabet

Durum: Taslak.

- [ ] Bağımsız bot zorluk ayarı
- [ ] Oyuncu isimleri
- [ ] Rövanş sistemi
- [ ] Birden fazla turdan oluşan maçlar
- [ ] Yerel oyuncu profilleri
- [ ] Rekabet istatistikleri

## v1.6.0 — Yeni Oyun Modları

Durum: Taslak.

- [ ] Sonsuz oyun modu
- [ ] Zamana karşı oyun modu
- [ ] Bölüm tabanlı oyun modu
- [ ] Günlük görevler
- [ ] Özel oyun ayarları

## v2.0.0 — Çevrim İçi Oyun

Durum: Uzun vadeli hedef.

- [ ] Hesap sistemi
- [ ] Çevrim içi oyun odaları
- [ ] Arkadaşlarla çevrim içi oyun
- [ ] Liderlik tabloları
- [ ] Bulut kayıt sistemi
- [ ] Platformlar arası oyun desteği

## Sürüm Politikası

- Patch sürümleri: Küçük iyileştirmeler ve hata düzeltmeleri.
- Minor sürümler: Yeni özellikler ve oyun mekanikleri.
- Major sürümler: Büyük mimari veya kapsam değişiklikleri.

Her sürümün kapsamı geliştirme başlamadan önce belirlenir.
