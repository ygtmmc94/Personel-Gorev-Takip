# Personel Görev Takip Ekip 2.0

Bu sürüm eski Windows projesindeki görev, atama, geri bildirim ve yönetici onayını Mac masaüstünde ve aynı ağdaki tarayıcılarda çalıştırır. Sunucu bu Mac'tir. Uygulama kapanırsa veya Mac uyursa bağlantı kesilir.

## İlk kurulum

1. Personel Görev Takip Ekip.app uygulamasını aç. İlk yönetici hesabı için 3–40 karakterli bir kullanıcı adı ve en az 12 karakterli bir parola belirle. Kullanıcı adında İngilizce harf, rakam, nokta, tire ve alt çizgi kullanılabilir. Ana yönetici için otomatik parola kurtarma yok. Parolanı parola yöneticinde sakla.
2. Kurulum sırasında aynı Mac'teki eski pano.json bir kez kopyalanır. Eski uygulamaya sonradan girdiğin veriler eşitlenmez. Örnekleri temizle düğmesi değiştirilmemiş örnek görevleri ve kullanılmayan örnek profilleri kaldırır.
3. Personel sekmesinde kişi ekle. Davet et ile kullanıcı adını belirle. Tek kullanımlık kodu ilgili kişiye özel olarak ilet. Kod 24 saat geçerlidir. Yeni kod oluşturursan önceki parola ve açık oturumlar iptal olur.
4. Masaüstünde ana yöneticiyle Ekip bağlantısı → Paylaşımı aç seçeneğini kullan. macOS sorarsa yerel ağ erişimine izin ver. Görünen HTTPS adresini yalnızca güvenilir yerel ağdaki ekibinle paylaş. Adresin erişilebilir olması için Mac açık ve uyanık olmalı. Uygulamayı her açtığında paylaşımı yeniden açman gerekir.
5. Tarayıcı yerel sertifikayı otomatik tanımayabilir. Kullanıcılar sertifika ayrıntılarında SHA-256 parmak izini Mac'te gösterilen değerle ayrı bir kanaldan karşılaştırsın. Eşleşmiyorsa veya doğrulanamıyorsa giriş yapmayın. Ağ adresi değişirse paylaşımı yeniden aç ve yeni adresi doğrula. Modemde port yönlendirme yapma.
6. Üye kullanıcı adı ve koduyla giriş yapar, ardından kendi parolasını seçer. Oturumlar 12 saat sürer. Çıkış yap ile sonlandırılabilir.

## Ekip çalışması

Tüm üyeler ortak panoyu, görev açıklamalarını, geri bildirimleri, sprintleri ve raporları görebilir. Personel kendisine atanmış açık işlerin durumunu değiştirir ve yorum ekler. Yönetici görev oluşturur, dağıtır, arşivler ve tamamlanmasını onaylar. Yönetici rolü ekip ve pano yönetimi için geniş yetki verir.

Sprintler ekranında ad, hedef, tarih aralığı ve durum belirle. Tek bir sprint aktif olabilir. Kartı açıp Sprint alanından planla. Sprinti kapatmak işleri otomatik taşımaz. İş listesi sprinti olmayan görevleri gösterir.

Bildirimler uygulama içindedir. Atama, görev değişikliği, sprint ve teslim hatırlatmaları için son 150 kayıt görünür. Pano yaklaşık beş saniyede bir güncellenir. İki kişi eşzamanlı düzenlerse eski sürümün kaydı reddedilir. Son değişikliği kontrol edip yeniden gir.

Raporlar sprint filtresine göre güncel dağılımı gösterir. Arşiv ve değişmemiş örnekler hariçtir. Tamamlanma yüzdesi biten işlerin toplam görevlere oranıdır. Zamanında teslim sütununda son tarihte veya öncesinde onaylanan işlerin sayısı, tamamlanma tarihi bilinen işlerin sayısına bölünür. Görevler mevcut sorumlusuna göre sayılır.

## Veri ve yedek

Finder'da ⌘⇧G ile ~/Library/Application Support/PersonelGorevTakip/ klasörüne git. Ekip veritabanı ekip.sqlite dosyasıdır. Tam yedek için uygulamayı kapatıp klasörü güvenli bir konuma kopyala. Geri yüklemeden önce mevcut klasörün de kopyasını al. Dosyalarda görev metinleri, parola özetleri ve yerel sertifikanın özel anahtarı bulunur. Klasörü başkalarına gönderme. Pano yedeği yalnızca görev, profil ve sprint verilerini JSON olarak dışa aktarır.

Eski SQL Server verileri için EskiGorevler.sql sorgusunu eski veritabanında çalıştırıp JSON sonucunu Eski görevleri aktar penceresine yapıştır. Eski parolalar aktarılmaz.

## Teknik bilgiler

Swift, AppKit, WebKit ve Mac'teki /usr/bin/python3 ile SQLite kullanılır. Yerel paylaşım /usr/bin/openssl ve uygun özel IPv4 adresi gerektirir. HTTPS bağlantı noktası 8743. Veritabanı uygulama düzeyinde şifrelenmez. Kimlik doğrulama PBKDF2-HMAC-SHA256 ve hesap başına rastgele tuz kullanır. Ekip dışı internet yayını için tasarlanmamıştır.

Xcode bulunan Mac'te bu klasörde ./build.sh ile derle. python3 integration.py geçici veritabanıyla iki istemciyi ve yerel HTTPS bağlantısını test eder. Arayüz testi için tests.js dosyasını boş bir geçici dizine kopyala ve o dizinden uygulamanın Contents/MacOS/Gorev dosyasını --test ile çalıştır. Test dizininde geçici hesaplar ve ekran görüntüsü oluşturulur.
