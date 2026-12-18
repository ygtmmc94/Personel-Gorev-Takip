# Personel Görev Takip · Ekip 2.0

**macOS • Swift • WebKit • Python • SQLite**

Görevi oluştur, sorumlusunu seç ve sprint boyunca ilerlemesini izle. Personel işi incelemeye gönderir, yönetici teslimi onaylar. Ekip üyeleri aynı yerel ağda tarayıcı üzerinden çalışabilir.

![Örnek sprintin teslim ve tamamlanma raporu](docs/rapor.png)

## Hızlı başlangıç

Xcode ve sistem Python 3 kurulumu bulunan bir Mac üzerinde depo kökünde çalıştır.

```sh
bash MacOS/build.sh
open "Personel Görev Takip Ekip.app"
```

İlk açılışta yönetici hesabını oluştur. **Personel → Davet et** ile 24 saatlik kod üret. **Ekip bağlantısı** menüsünden yerel ağ erişimini aç. Bağlantı için Mac açık ve uyanık kalmalı.

| Özellik | Kullanım |
| --- | --- |
| Görev panosu | Kartları sürükle, sorumluya ve önceliğe göre filtrele. |
| Sprintler | Hedef ve tarih belirle, aktif sprintin işlerini takip et. |
| Bildirimler | Atamaları, geri bildirimleri ve yaklaşan teslimleri gör. |
| Raporlar | Kişi ve sprint bazında tamamlanma ve teslim sayılarını incele. |

[Kurulum, yedekleme ve test kılavuzu](MacOS/README.md) · [Sunucu testi](MacOS/integration.py) · [Eski görevleri aktarma](MacOS/EskiGorevler.sql)

## Proje geçmişi

[Windows](Windows/) klasöründe ilk C# ve Windows Forms sürümünün bağlantı bilgileri temizlenmiş bir kopyası bulunur. SQL Server için yerel veritabanı adını ve sunucu adresini App.config içinde düzenle. Güncel macOS istemcisi ve yerel sunucu [MacOS](MacOS/) klasöründe. Kullanıcı hesapları ve gerçek görev verileri uygulamanın yerel veri klasöründe tutulur.
