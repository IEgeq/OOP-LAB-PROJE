# Akıllı Ev Yönetim Sistemi (OOP Laboratuvar Projesi)

Bu depo, Nesneye Yönelik Programlama (OOP) dersi kapsamında 4 hafta boyunca aşamalı olarak geliştirilen C# konsol uygulamasını içermektedir. Proje; kapsülleme, soyutlama, kalıtım ve çok biçimlilik (polimorfizm) prensiplerinin gerçek bir senaryo üzerinde uygulanmasını amaçlar.

---

## Haftalık Gelişim ve Yapılan Değişiklikler

### Hafta 1: Temel Sınıf Yapısı ve Menü Yönetimi
* **Tek Sınıf Mimarisi:** Lamba, klima ve güvenlik sistemi tek bir `Cihaz` sınıfı üzerinden modellendi ve tür ayrımı `CihazTuru` (`enum`) ile sağlandı.
* **Temel Davranışlar:** `IKomutlar` arayüzü üzerinden `Ac()` ve `Kapat()` metotları tanımlandı. Yeni oluşturulan tüm cihazların başlangıçta kapalı olması sağlandı.

### Hafta 2: Soyutlama (Abstraction), Kalıtım ve Yetenek Bazlı Arayüzler
* **Soyut Taban Sınıf (`abstract class Cihaz`):** Ortak özellikleri (`Kimlik`, `Ad`, `Tur`, `AcikMi`) ve açma/kapama davranışlarını tek merkezde toplamak için `Cihaz` sınıfı `abstract` yapıldı.
* **Alt Sınıflar ve Kalıtım:** `Lamba`, `Klima` ve `GuvenlikSistemi` sınıfları `Cihaz` sınıfından türetildi.
* **Özel Arayüz (`IAyarlanabilir`):** Cihazlara özel ayar yeteneği kazandırmak için `IAyarlanabilir` arayüzü oluşturuldu.
* **Durum Koruma ve Doğrulama:** Kapalı cihazların ayarlanması engellendi; geçersiz değer girildiğinde mevcut geçerli ayarın korunması ve cihaz kapatılıp açıldığında son ayarların sıfırlanmaması sağlandı.

---

## Mimari Tasarım Kararları

### Neden `abstract class` Kullanıldı?
1. **Anlamsız Nesne Üretimini Engellemek:** 
2. **Kod Tekrarını Önlemek:**

### Neden `IAyarlanabilir` Arayüzü Ayrıldı?
* **Arayüz Ayrımı Prensibi (Interface Segregation):**

---

## Proje Klasör Yapısı

```
OOP-LAB-PROJE/
├── Hafta-1/
│   └── Program.cs    # Temel Cihaz sınıfı, enum, IKomutlar ve konsol menüsü
├── Hafta-2/
│   └── Program.cs    # Abstract Cihaz, kalıtım, polimorfizm ve IAyarlanabilir
└── README.md
