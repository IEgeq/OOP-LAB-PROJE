# Akıllı Ev Yönetim Sistemi (OOP Laboratuvar Projesi)

Bu depo, Nesneye Yönelik Programlama (OOP) dersi kapsamında 4 hafta boyunca aşamalı olarak geliştirilen C# konsol uygulamasını içermektedir. Proje; kapsülleme, soyutlama, kalıtım ve çok biçimlilik (polimorfizm) prensiplerinin gerçek bir senaryo üzerinde uygulanmasını amaçlar.

---

## Projenin Amacı
Bu projenin temel amacı; gerçek hayat problemlerini nesne yönelimli tasarım ilkeleriyle modellemek, sınıflar arası bağımlılıkları arayüzler (interface) aracılığıyla azaltmak, SOLID prensiplerine uygun genişletilebilir bir yazılım mimarisi kurmak ve dosya işlemleriyle kalıcı veri takibi sağlamaktır.

---

## Temel Özellikler
- **Cihaz Yönetimi:** Sisteme yeni cihaz (`Lamba`, `Klima`, `GuvenlikSistemi`) ekleme, kayıtlı cihazları listeleme, kimlik (ID) üzerinden cihaz açma ve kapatma.
- **Cihaza Özel Ayarlar ve Doğrulama:** Lambalar için parlaklık (%1–100), klimalar için hedef sıcaklık (16–30 °C) ayarlama. Kapalı cihazların ayarlanması engellenir; geçersiz aralık girildiğinde mevcut geçerli ayar korunur.
- **Bildirim Sistemi:** Cihaz ekleme, açma, kapatma, ayarlama ve senaryo çalıştırma işlemleri sonrasında `IBildirimServisi` üzerinden kullanıcıya otomatik bildirim gönderilmesi.
- **Otomasyon Senaryoları (`ISenaryo`):** Birden fazla cihazın durumunu tek komutla yöneten hazır senaryolar:
  - *Evden Çıkış Senaryosu:* Açık olan tüm lambaları ve klimaları kapatır, güvenlik sistemini aktif hale getirir.
  - *Gece Senaryosu:* Açık lambaları kapatır, klimayı açıp 22 °C'ye ayarlar ve güvenlik sistemini aktif eder.
- **Kalıcı İşlem Geçmişi (Loglama):** Yapılan tüm önemli işlemler tarih ve saat bilgisiyle `islem_gecmisi.txt` dosyasına kaydedilir ve menü üzerinden geçmiş kayıtlar görüntülenebilir.
- **Hata Yönetimi:** Olmayan cihaz kimliği, mükerrer kimlik ekleme, kapalı cihazı ayarlama, geçersiz aralık, boş sistemde senaryo çalıştırma ve hatalı giriş formatı gibi durumlarda program kapanmadan kullanıcıyı bilgilendirir.

---

## Haftalık Gelişim ve Yapılan Değişiklikler

### Hafta 1: Temel Sınıf Yapısı ve Menü Yönetimi
- **Tek Sınıf Mimarisi:** Lamba, klima ve güvenlik sistemi tek bir `Cihaz` sınıfı üzerinden modellendi ve tür ayrımı `CihazTuru` (`enum`) ile sağlandı.
- **Temel Davranışlar:** `IKomutlar` arayüzü üzerinden `Ac()` ve `Kapat()` metotları tanımlandı. Yeni oluşturulan tüm cihazların başlangıçta kapalı olması sağlandı.

### Hafta 2: Soyutlama (Abstraction), Kalıtım ve Yetenek Bazlı Arayüzler
- **Soyut Taban Sınıf (`abstract class Cihaz`):** Ortak özellikleri (`Kimlik`, `Ad`, `Tur`, `AcikMi`) ve açma/kapama davranışlarını tek merkezde toplamak için `Cihaz` sınıfı `abstract` yapıldı.
- **Alt Sınıflar ve Kalıtım:** `Lamba`, `Klima` ve `GuvenlikSistemi` sınıfları `Cihaz` sınıfından türetildi.
- **Özel Arayüz (`IAyarlanabilir`):** Cihazlara özel ayar yeteneği kazandırmak için `IAyarlanabilir` arayüzü oluşturuldu.
- **Durum Koruma ve Doğrulama:** Kapalı cihazların ayarlanması engellendi; geçersiz değer girildiğinde mevcut geçerli ayarın korunması ve cihaz kapatılıp açıldığında son ayarların sıfırlanmaması sağlandı.

### Hafta 3: Bildirim Sistemi ve Cihaz Yönetimi
- **Bildirim Arayüzü (`IBildirimServisi`):** Bildirim gönderme işlemini temsil eden bir arayüz oluşturuldu.
- **Konsol Bildirim Servisi (`KonsolBildirimServisi`):** Bildirimlerin konsola yazdırılmasını sağlayan sınıf oluşturuldu.
- **Cihaz Yönetimi (`CihazYoneticisi`):** Cihaz ekleme, bulma, listeleme, açma, kapatma ve ayarlama işlemleri ayrı bir sınıfa taşındı.
- **Bağımlılık Enjeksiyonu (Dependency Injection):** Bildirim servisi `CihazYoneticisi` sınıfına constructor üzerinden dışarıdan verildi. Böylece yönetici sınıfının doğrudan belirli bir bildirim servisine bağlı olması engellendi.
- **Bildirim Gönderimi:** Başarılı cihaz ekleme, açma, kapatma ve ayarlama işlemlerinden sonra bildirim gönderilmesi sağlandı.
- **Sorumlulukların Ayrılması:** `Program` sınıfı yalnızca menü yönetiminden sorumlu hale getirildi. Cihaz sınıfları ise bildirim işlemlerinden bağımsız tutuldu.

### Hafta 4: Otomasyon Senaryoları ve Dosya Kayıt Sistemi
- **Senaryo Arayüzü (`ISenaryo`):** Farklı otomasyon senaryolarının polimorfik olarak çalıştırılabilmesi için `ISenaryo` arayüzü oluşturuldu.
- **Hazır Senaryolar:** `EvdenCikisSenaryosu` ve `GeceSenaryosu` sınıfları geliştirilerek çoklu cihaz kontrolü sağlandı.
- **Kalıcı Kayıt (`DosyaKayitServisi`):** Cihaz ekleme, açma, kapatma, ayarlama ve senaryo çalıştırma işlemlerini `islem_gecmisi.txt` dosyasına ekleyen ve geçmişi okuyan ayrı bir servis sınıfı oluşturuldu.

### Final Sürüm: Girdi Doğrulama ve Kararlılık İyileştirmeleri
- **Gelişmiş Doğrulamalar:** Pozitif ID zorunluluğu, boş cihaz adı kontrolü, boş cihaz listesinde senaryo çalıştırma engeli ve dosya okuma/yazma hatalarına karşı `IOException` koruması eklendi.

---

## Kullanılan OOP Kavramları
- **Kapsülleme (Encapsulation):** Cihazlara ait `Kimlik`, `Ad`, `Tur`, `AcikMi`, `Parlaklik` ve `HedefSicaklik` özellikleri `private set` ile korunmuş; durum değişiklikleri yalnızca doğrulama içeren metotlar (`Ac()`, `Kapat()`, `Ayarla()`) üzerinden gerçekleştirilmiştir.
- **Soyutlama (Abstraction):** `Cihaz` sınıfı `abstract` tanımlanarak temel şablon oluşturulmuş; `IKomutlar`, `IAyarlanabilir`, `IBildirimServisi` ve `ISenaryo` arayüzleri ile sistemin davranışları soyutlanmıştır.
- **Kalıtım (Inheritance):** `Lamba`, `Klima` ve `GuvenlikSistemi` sınıfları ortak özellik ve metotları `Cihaz` taban sınıfından miras almıştır.
- **Çok Biçimlilik (Polymorphism):** Tüm cihazlar tek bir `List<Cihaz>` koleksiyonunda tutulmuş, `BilgileriGoster()` metodu alt sınıflarda `override` edilerek her cihazın kendi bilgisini yazdırması sağlanmıştır. Benzer şekilde farklı senaryolar `ISenaryo` arayüzü üzerinden tek bir metotla çalıştırılmıştır.

---

## Kullanılan SOLID Prensipleri
- **Single Responsibility Principle (SRP - Tek Sorumluluk Prensibi):** Her sınıfın yalnızca tek bir sorumluluğu vardır. `Program` menüyü, `CihazYoneticisi` cihaz işlemlerini, `KonsolBildirimServisi` bildirimleri, `DosyaKayitServisi` dosya kayıt/okuma işlemlerini, cihaz sınıfları ise yalnızca kendi durumlarını yönetir.
- **Open/Closed Principle (OCP - Açık/Kapalı Prensibi):** Sisteme yeni bir cihaz türü, yeni bir bildirim servisi (örneğin SMS) veya yeni bir senaryo eklendiğinde mevcut `CihazYoneticisi` kodunu değiştirmeye gerek kalmadan sistem genişletilebilir.
- **Liskov Substitution Principle (LSP - Liskov Yerine Geçme Prensibi):** `Cihaz` sınıfından türeyen `Lamba`, `Klima` ve `GuvenlikSistemi` nesneleri, taban sınıfın kullanıldığı her yerde herhangi bir davranış bozulması olmadan birbirinin yerine kullanılabilmektedir.
- **Interface Segregation Principle (ISP - Arayüz Ayrımı Prensibi):** Tüm cihazlara gereksiz yetenekler yüklemek yerine arayüzler ayrıştırılmıştır. Ayarlama yeteneği yalnızca ilgili cihazların uyguladığı `IAyarlanabilir` arayüzünde, bildirim ve senaryo davranışları ise kendi özel arayüzlerinde (`IBildirimServisi`, `ISenaryo`) tanımlanmıştır.
- **Dependency Inversion Principle (DIP - Bağımlılıkların Tersine Çevrilmesi Prensibi):** Üst seviye `CihazYoneticisi` sınıfı somut `KonsolBildirimServisi` sınıfına değil, soyut `IBildirimServisi` arayüzüne bağımlıdır ve bağımlılık constructor üzerinden dışarıdan enjekte edilir.

---

## Mimari Tasarım Kararları

### Neden `abstract class` Kullanıldı?
1. **Anlamsız Nesne Üretimini Engellemek:** Sistemde türü belirsiz genel bir `Cihaz` nesnesi oluşturulmasının önüne geçmek için taban sınıf soyut tanımlandı.
2. **Kod Tekrarını Önlemek:** Tüm cihazlarda ortak olan `Kimlik`, `Ad`, `Tur`, `AcikMi` özellikleri ile `Ac()` ve `Kapat()` metotları tek merkezde toplandı.

### Neden `IAyarlanabilir` Arayüzü Ayrıldı?
- **Arayüz Ayrımı Prensibi (Interface Segregation):** `GuvenlikSistemi` gibi sayısal ayar gerektirmeyen cihazların boş veya anlamsız `Ayarla()` metotları implemente etmek zorunda kalmaması için bu yetenek ayrı bir arayüze taşındı.

### Hafta 3 Mimari Tasarım Kararları

#### 1. CihazYoneticisi neden oluşturuldu?
Hafta 2'de cihaz ekleme, bulma, listeleme, açma, kapatma ve ayarlama işlemleri `Program` sınıfı içerisinde yapılıyordu. Kodun daha düzenli olması ve sorumlulukların ayrılması için bu işlemler `CihazYoneticisi` sınıfına taşındı. Böylece `Program` sınıfı yalnızca menü yönetiminden sorumlu hale geldi.

#### 2. CihazYoneticisi neden doğrudan KonsolBildirimServisine bağlı değildir?
Çünkü ileride bildirim yöntemi değişebilir. Örneğin konsol yerine SMS bildirimi kullanılabilir. `CihazYoneticisi` doğrudan `KonsolBildirimServisi`'ne bağlı olsaydı bu değişiklik için yönetici sınıfının da değiştirilmesi gerekirdi. Bunun yerine `IBildirimServisi` arayüzü kullanılarak bağımlılık azaltıldı.

#### 3. Bildirim servisi neden constructor üzerinden verilmektedir?
Bildirim servisini `CihazYoneticisi` içerisinde oluşturmak yerine dışarıdan vermek, hangi bildirim servisinin kullanılacağını seçmemizi sağlar. Böylece farklı bildirim servisleri kullanılabilir ve sınıflar arasındaki bağımlılık azaltılır.

---

## Proje Klasör Yapısı

```text
OOP-LAB-PROJE/
├── Hafta-1/
│   └── Program.cs          # Temel Cihaz sınıfı, enum, IKomutlar ve konsol menüsü
├── Hafta-2/
│   └── Program.cs          # Abstract Cihaz, kalıtım, polimorfizm ve IAyarlanabilir
├── Hafta-3/
│   └── Program.cs          # Bildirim sistemi, CihazYoneticisi ve bağımlılık enjeksiyonu
├── Hafta-4/
│   ├── Program.cs          # Otomasyon senaryoları (ISenaryo) ve dosya kayıt sistemi
│   └── islem_gecmisi.txt   # Yapılan işlemlerin kalıcı kayıt dosyası
├── Final/
│   ├── Program.cs          # Girdi doğrulamaları ve hata korumaları eklenmiş final sürüm
│   └── islem_gecmisi.txt   # Final sürüm işlem geçmişi kayıt dosyası
├── screenshots/            # Uygulamaya ait konsol ekran görüntüleri
└── README.md
```

---

## Programın Nasıl Çalıştırılacağı

### Gereksinimler
- .NET SDK (6.0 veya üzeri)
- Visual Studio, Visual Studio Code veya terminal

### Çalıştırma Adımları
1. Depoyu bilgisayarınıza klonlayın:
   ```bash
   git clone https://github.com/IEgeq/OOP-LAB-PROJE.git
   cd OOP-LAB-PROJE
   ```
2. Çalıştırmak istediğiniz klasöre geçin (örneğin `Final` veya `Hafta-4`):
   ```bash
   cd Final
   ```
3. Uygulamayı derleyip çalıştırın:
   ```bash
   dotnet run
   ```
4. Açılan konsol menüsünden `1-7` arası seçenekleri kullanarak cihaz ekleyebilir, listeleyebilir, açıp kapatabilir, ayarlayabilir, senaryo çalıştırabilir ve `islem_gecmisi.txt` dosyasına kaydedilen işlem geçmişini görüntüleyebilirsiniz.

---

## Ekran Görüntüleri

### Lamba Açma ve Parlaklık Ayarı (%70)
![Lambayı Aç](screenshots/lambayi_ac.png)

### Klima Açma ve Sıcaklık Ayarı (22 °C)
![Klimayı Aç](screenshots/klimayi_ac.png)

### Geçersiz Sıcaklık Girişi (35 °C) ve Mevcut Değerin Korunması
![Klimayı Ayarla](screenshots/klima_35_derece.png)

### Cihaz Kapatıp Açma Sonrası Ayarların Korunması
![Lambayı Kapat Aç](screenshots/lamba_kapat_ac.png)

### Evden Çıkış Senaryosunun Çalıştırılması
![Senaryo](screenshots/evden_cikis_senaryosu.png)

### Evden Çıkış Senaryosu Sonrası Cihaz Durumları
![Senaryo Sonucu](screenshots/evden_cikis_senaryosu_sonuc.png)

### İşlem Geçmişinin Görüntülenmesi
![İşlem Geçmişi](screenshots/islem_gecmisi.png)

### Uygulamanın Yeniden Başlatılması ve Kalıcı Kayıt Kontrolü
![Programı Kapat Aç](screenshots/program_kapat_ac.png)
