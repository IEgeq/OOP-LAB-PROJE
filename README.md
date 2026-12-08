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

### Hafta 3: Bildirim Sistemi ve Cihaz Yönetimi
* **Bildirim Arayüzü (`IBildirimServisi`):** Bildirim gönderme işlemini temsil eden bir arayüz oluşturuldu.
* **Konsol Bildirim Servisi (`KonsolBildirimServisi`):** Bildirimlerin konsola yazdırılmasını sağlayan sınıf oluşturuldu.
* **Cihaz Yönetimi (`CihazYoneticisi`):** Cihaz ekleme, bulma, listeleme, açma, kapatma ve ayarlama işlemleri ayrı bir sınıfa taşındı.
* **Bağımlılık Enjeksiyonu (Dependency Injection):** Bildirim servisi `CihazYoneticisi` sınıfına constructor üzerinden dışarıdan verildi. Böylece yönetici sınıfının doğrudan belirli bir bildirim servisine bağlı olması engellendi.
* **Bildirim Gönderimi:** Başarılı cihaz ekleme, açma, kapatma ve ayarlama işlemlerinden sonra bildirim gönderilmesi sağlandı.
* **Sorumlulukların Ayrılması:** `Program` sınıfı yalnızca menü yönetiminden sorumlu hale getirildi. Cihaz sınıfları ise bildirim işlemlerinden bağımsız tutuldu.

---

## Mimari Tasarım Kararları

### Neden `abstract class` Kullanıldı?
1. **Anlamsız Nesne Üretimini Engellemek:**
2. **Kod Tekrarını Önlemek:**

### Neden `IAyarlanabilir` Arayüzü Ayrıldı?
* **Arayüz Ayrımı Prensibi (Interface Segregation):**

### Hafta 3 Mimari Tasarım Kararları

#### 1. CihazYoneticisi neden oluşturuldu?
Hafta 2'de cihaz ekleme, bulma, listeleme, açma, kapatma ve ayarlama işlemleri Program sınıfı içerisinde yapılıyordu. Kodun daha düzenli olması ve sorumlulukların ayrılması için bu işlemler CihazYoneticisi sınıfına taşındı. Böylece Program sınıfı yalnızca menü yönetiminden sorumlu hale geldi.

#### 2. CihazYoneticisi neden doğrudan KonsolBildirimServisine bağlı değildir?
Çünkü ileride bildirim yöntemi değişebilir. Örneğin konsol yerine SMS bildirimi kullanılabilir. CihazYoneticisi doğrudan KonsolBildirimServisine bağlı olsaydı bu değişiklik için yönetici sınıfının da değiştirilmesi gerekirdi. Bunun yerine IBildirimServisi arayüzü kullanılarak bağımlılık azaltıldı.

#### 3. Bildirim servisi neden constructor üzerinden verilmektedir?
Bildirim servisini CihazYoneticisi içerisinde oluşturmak yerine dışarıdan vermek, hangi bildirim servisinin kullanılacağını seçmemizi sağlar. Böylece farklı bildirim servisleri kullanılabilir ve sınıflar arasındaki bağımlılık azaltılır.

#### 4. Kullanılan SOLID prensipleri nelerdir?
* **Single Responsibility Principle (SRP):** Her sınıfın belirli bir sorumluluğu vardır. Program menüyü, CihazYoneticisi cihaz işlemlerini, KonsolBildirimServisi ise bildirimleri yönetir.
* **Open/Closed Principle (OCP):** Yeni bir bildirim servisi eklendiğinde CihazYoneticisi sınıfını değiştirmeye gerek kalmaz.
* **Interface Segregation Principle (ISP):** Bildirim işlemleri için yalnızca gerekli metodu içeren ayrı bir IBildirimServisi arayüzü oluşturulmuştur.
* **Dependency Inversion Principle (DIP):** CihazYoneticisi doğrudan KonsolBildirimServisine değil, IBildirimServisi arayüzüne bağlıdır. Bildirim servisi constructor üzerinden dışarıdan verilir.

---

## Proje Klasör Yapısı

```text
OOP-LAB-PROJE/
├── Hafta-1/
│   └── Program.cs    # Temel Cihaz sınıfı, enum, IKomutlar ve konsol menüsü
├── Hafta-2/
│   └── Program.cs    # Abstract Cihaz, kalıtım, polimorfizm ve IAyarlanabilir
├── Hafta-3/
│   └── Program.cs    # Bildirim sistemi, CihazYoneticisi ve bağımlılık enjeksiyonu
└── README.md
```
