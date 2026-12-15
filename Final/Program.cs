using System;
using System.Collections.Generic;
using System.IO;

namespace AkilliEvSistemi
{
    interface IKomutlar
    {
        void Ac();
        void Kapat();
    }

    interface IAyarlanabilir
    {
        void Ayarla(int deger);
    }

    interface IBildirimServisi
    {
        void BildirimGonder(string mesaj);
    }

    interface ISenaryo
    {
        string Ad { get; }
        void Uygula(List<Cihaz> cihazlar);
    }

    class KonsolBildirimServisi : IBildirimServisi
    {
        public void BildirimGonder(string mesaj)
        {
            Console.WriteLine($"[Bildirim] {mesaj}");
        }
    }

    class DosyaKayitServisi
    {
        private readonly string dosyaYolu;

        public DosyaKayitServisi(string dosyaYolu = "islem_gecmisi.txt")
        {
            this.dosyaYolu = dosyaYolu;
        }

        public void Kaydet(string mesaj)
        {
            try
            {
                string kayit = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {mesaj}";
                File.AppendAllText(dosyaYolu, kayit + Environment.NewLine);
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Dosya yazma hatasi: {ex.Message}");
            }
        }

        public void GecmisiGoster()
        {
            try
            {
                if (!File.Exists(dosyaYolu))
                {
                    Console.WriteLine("Henuz kayit bulunmamaktadir.");
                    return;
                }

                string[] satirlar = File.ReadAllLines(dosyaYolu);
                if (satirlar.Length == 0)
                {
                    Console.WriteLine("Henuz kayit bulunmamaktadir.");
                    return;
                }

                Console.WriteLine("--- ISLEM GECMISI ---");
                foreach (string satir in satirlar)
                {
                    Console.WriteLine(satir);
                }
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Dosya okuma hatasi: {ex.Message}");
            }
        }
    }

    enum CihazTuru
    {
        Lamba = 1,
        Klima = 2,
        GuvenlikSistemi = 3
    }

    abstract class Cihaz : IKomutlar
    {
        public int Kimlik { get; private set; }
        public string Ad { get; private set; }
        public CihazTuru Tur { get; private set; }
        public bool AcikMi { get; private set; }

        protected Cihaz(int kimlik, string ad, CihazTuru tur)
        {
            Kimlik = kimlik;
            Ad = ad;
            Tur = tur;
            AcikMi = false;
        }

        public void Ac()
        {
            if (AcikMi)
            {
                throw new InvalidOperationException($"{Ad} zaten acik!");
            }
            AcikMi = true;
        }

        public void Kapat()
        {
            if (!AcikMi)
            {
                throw new InvalidOperationException($"{Ad} zaten kapali!");
            }
            AcikMi = false;
        }

        public virtual void BilgileriGoster()
        {
            string durum = AcikMi ? "Acik" : "Kapali";
            Console.Write($"ID: {Kimlik} | Ad: {Ad} | Tur: {Tur} | Durum: {durum}");
        }
    }

    class Lamba : Cihaz, IAyarlanabilir
    {
        public int Parlaklik { get; private set; }

        public Lamba(int kimlik, string ad) : base(kimlik, ad, CihazTuru.Lamba)
        {
            Parlaklik = 50;
        }

        public void Ayarla(int deger)
        {
            if (!AcikMi)
            {
                throw new InvalidOperationException("Kapali lamba ayarlanamaz!");
            }

            if (deger < 1 || deger > 100)
            {
                throw new ArgumentException("Parlaklik 1-100 arasinda olmalidir! Mevcut deger korundu.");
            }

            Parlaklik = deger;
        }

        public override void BilgileriGoster()
        {
            base.BilgileriGoster();
            Console.Write($" | Parlaklik: %{Parlaklik}");
        }
    }

    class Klima : Cihaz, IAyarlanabilir
    {
        public int HedefSicaklik { get; private set; }

        public Klima(int kimlik, string ad) : base(kimlik, ad, CihazTuru.Klima)
        {
            HedefSicaklik = 24;
        }

        public void Ayarla(int deger)
        {
            if (!AcikMi)
            {
                throw new InvalidOperationException("Kapali klima ayarlanamaz!");
            }

            if (deger < 16 || deger > 30)
            {
                throw new ArgumentException("Sicaklik 16-30 derece arasinda olmalidir! Mevcut deger korundu.");
            }

            HedefSicaklik = deger;
        }

        public override void BilgileriGoster()
        {
            base.BilgileriGoster();
            Console.Write($" | Hedef Sicaklik: {HedefSicaklik} C");
        }
    }

    class GuvenlikSistemi : Cihaz
    {
        public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad, CihazTuru.GuvenlikSistemi)
        {
        }
    }

    class EvdenCikisSenaryosu : ISenaryo
    {
        public string Ad => "Evden Cikis Senaryosu";

        public void Uygula(List<Cihaz> cihazlar)
        {
            foreach (Cihaz c in cihazlar)
            {
                if (c is Lamba && c.AcikMi)
                {
                    c.Kapat();
                }
                else if (c is Klima && c.AcikMi)
                {
                    c.Kapat();
                }
                else if (c is GuvenlikSistemi && !c.AcikMi)
                {
                    c.Ac();
                }
            }
        }
    }

    class GeceSenaryosu : ISenaryo
    {
        public string Ad => "Gece Senaryosu";

        public void Uygula(List<Cihaz> cihazlar)
        {
            foreach (Cihaz c in cihazlar)
            {
                if (c is Lamba && c.AcikMi)
                {
                    c.Kapat();
                }
                else if (c is Klima klima)
                {
                    if (!klima.AcikMi)
                    {
                        klima.Ac();
                    }
                    klima.Ayarla(22);
                }
                else if (c is GuvenlikSistemi && !c.AcikMi)
                {
                    c.Ac();
                }
            }
        }
    }

    class CihazYoneticisi
    {
        private readonly List<Cihaz> cihazlar;
        private readonly IBildirimServisi bildirimServisi;
        private readonly DosyaKayitServisi dosyaKayitServisi;

        public CihazYoneticisi(IBildirimServisi bildirimServisi, DosyaKayitServisi dosyaKayitServisi)
        {
            this.bildirimServisi = bildirimServisi;
            this.dosyaKayitServisi = dosyaKayitServisi;
            cihazlar = new List<Cihaz>();
        }

        public Cihaz CihazBul(int kimlik)
        {
            foreach (Cihaz c in cihazlar)
            {
                if (c.Kimlik == kimlik)
                    return c;
            }
            return null;
        }

        public void CihazEkle(Cihaz cihaz)
        {
            if (CihazBul(cihaz.Kimlik) != null)
            {
                Console.WriteLine("Hata: Bu kimlikte bir cihaz zaten var!");
                return;
            }

            cihazlar.Add(cihaz);
            string mesaj = $"{cihaz.Ad} sisteme eklendi.";
            bildirimServisi.BildirimGonder(mesaj);
            dosyaKayitServisi.Kaydet($"Cihaz Ekleme: {mesaj}");
        }

        public void CihazlariListele()
        {
            if (cihazlar.Count == 0)
            {
                Console.WriteLine("Kayitli cihaz yok.");
                return;
            }

            foreach (Cihaz c in cihazlar)
            {
                c.BilgileriGoster();
                Console.WriteLine();
            }
        }

        public void CihazAc(int kimlik)
        {
            Cihaz c = CihazBul(kimlik);
            if (c == null)
            {
                Console.WriteLine("Hata: Cihaz bulunamadi!");
                return;
            }

            try
            {
                c.Ac();
                string mesaj = $"{c.Ad} acildi.";
                bildirimServisi.BildirimGonder(mesaj);
                dosyaKayitServisi.Kaydet($"Cihaz Acma: {mesaj}");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Uyari: {ex.Message}");
            }
        }

        public void CihazKapat(int kimlik)
        {
            Cihaz c = CihazBul(kimlik);
            if (c == null)
            {
                Console.WriteLine("Hata: Cihaz bulunamadi!");
                return;
            }

            try
            {
                c.Kapat();
                string mesaj = $"{c.Ad} kapatildi.";
                bildirimServisi.BildirimGonder(mesaj);
                dosyaKayitServisi.Kaydet($"Cihaz Kapatma: {mesaj}");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Uyari: {ex.Message}");
            }
        }

        public void CihazAyarla(int kimlik, int deger)
        {
            Cihaz c = CihazBul(kimlik);
            if (c == null)
            {
                Console.WriteLine("Hata: Cihaz bulunamadi!");
                return;
            }

            if (c is IAyarlanabilir ayarlanabilirCihaz)
            {
                try
                {
                    ayarlanabilirCihaz.Ayarla(deger);

                    string mesaj;
                    if (c is Lamba)
                        mesaj = $"{c.Ad} parlakligi %{deger} olarak ayarlandi.";
                    else if (c is Klima)
                        mesaj = $"{c.Ad} {deger} dereceye ayarlandi.";
                    else
                        mesaj = $"{c.Ad} {deger} olarak ayarlandi.";

                    bildirimServisi.BildirimGonder(mesaj);
                    dosyaKayitServisi.Kaydet($"Cihaz Ayarlama: {mesaj}");
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine($"Hata: {ex.Message}");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Hata: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("Bu cihaz ayarlanabilir degildir!");
            }
        }

        public void SenaryoCalistir(ISenaryo senaryo)
        {
            if (cihazlar.Count == 0)
            {
                Console.WriteLine("Hata: Sistemde kayitli cihaz bulunmadigi icin senaryo calistirilamadi!");
                return;
            }

            senaryo.Uygula(cihazlar);
            string mesaj = $"{senaryo.Ad} calistirildi.";
            bildirimServisi.BildirimGonder(mesaj);
            dosyaKayitServisi.Kaydet($"Senaryo Calistirma: {mesaj}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
            DosyaKayitServisi dosyaKayitServisi = new DosyaKayitServisi("islem_gecmisi.txt");
            CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi, dosyaKayitServisi);

            List<ISenaryo> senaryolar = new List<ISenaryo>
            {
                new EvdenCikisSenaryosu(),
                new GeceSenaryosu()
            };

            while (true)
            {
                Console.WriteLine("\n--- AKILLI EV YONETIM MENUSU ---");
                Console.WriteLine("1 - Cihazlari Listele");
                Console.WriteLine("2 - Cihaz Ekle");
                Console.WriteLine("3 - Cihaz Ac");
                Console.WriteLine("4 - Cihaz Kapat");
                Console.WriteLine("5 - Cihaz Ayarla");
                Console.WriteLine("6 - Senaryo Calistir");
                Console.WriteLine("7 - Islem Gecmisini Goster");
                Console.WriteLine("0 - Cikis");
                Console.Write("Seciminiz: ");

                string secim = Console.ReadLine()?.Trim();
                Console.WriteLine();

                if (secim == "1")
                {
                    yonetici.CihazlariListele();
                }
                else if (secim == "2")
                {
                    YeniCihazEkle(yonetici);
                }
                else if (secim == "3")
                {
                    CihazAcKapat(yonetici, true);
                }
                else if (secim == "4")
                {
                    CihazAcKapat(yonetici, false);
                }
                else if (secim == "5")
                {
                    CihazAyarla(yonetici);
                }
                else if (secim == "6")
                {
                    SenaryoCalistir(yonetici, senaryolar);
                }
                else if (secim == "7")
                {
                    dosyaKayitServisi.GecmisiGoster();
                }
                else if (secim == "0")
                {
                    Console.WriteLine("Programdan cikiliyor...");
                    break;
                }
                else
                {
                    Console.WriteLine("Gecersiz secim!");
                }
            }
        }

        static void YeniCihazEkle(CihazYoneticisi yonetici)
        {
            Console.Write("Kimlik: ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Kimlik sayisal bir deger olmalidir!");
                return;
            }

            if (kimlik <= 0)
            {
                Console.WriteLine("Hata: Kimlik pozitif bir sayi olmalidir!");
                return;
            }

            if (yonetici.CihazBul(kimlik) != null)
            {
                Console.WriteLine("Hata: Bu kimlikte bir cihaz zaten var!");
                return;
            }

            Console.Write("Cihaz Adi: ");
            string ad = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(ad))
            {
                Console.WriteLine("Hata: Cihaz adi bos birakilamaz!");
                return;
            }
            ad = ad.Trim();

            Console.Write("Tur (1: Lamba, 2: Klima, 3: Guvenlik Sistemi): ");
            if (!int.TryParse(Console.ReadLine(), out int tur))
            {
                Console.WriteLine("Hata: Gecersiz tur secimi!");
                return;
            }

            if (tur == 1)
                yonetici.CihazEkle(new Lamba(kimlik, ad));
            else if (tur == 2)
                yonetici.CihazEkle(new Klima(kimlik, ad));
            else if (tur == 3)
                yonetici.CihazEkle(new GuvenlikSistemi(kimlik, ad));
            else
                Console.WriteLine("Gecersiz cihaz turu!");
        }

        static void CihazAcKapat(CihazYoneticisi yonetici, bool acilsinMi)
        {
            Console.Write("Cihaz Kimligi: ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Gecersiz ID formati!");
                return;
            }

            if (acilsinMi)
                yonetici.CihazAc(kimlik);
            else
                yonetici.CihazKapat(kimlik);
        }

        static void CihazAyarla(CihazYoneticisi yonetici)
        {
            Console.Write("Cihaz Kimligi: ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Gecersiz ID formati!");
                return;
            }

            Cihaz c = yonetici.CihazBul(kimlik);
            if (c == null)
            {
                Console.WriteLine("Hata: Cihaz bulunamadi!");
                return;
            }

            if (!(c is IAyarlanabilir))
            {
                Console.WriteLine("Bu cihaz ayarlanabilir degildir!");
                return;
            }

            if (!c.AcikMi)
            {
                Console.WriteLine("Hata: Kapali cihaz ayarlanamaz! Once cihazi acin.");
                return;
            }

            if (c is Lamba)
                Console.Write("Yeni parlaklik (1-100): ");
            else if (c is Klima)
                Console.Write("Yeni hedef sicaklik (16-30): ");

            if (!int.TryParse(Console.ReadLine(), out int deger))
            {
                Console.WriteLine("Hata: Sayisal bir deger girmelisiniz! Mevcut deger korundu.");
                return;
            }

            yonetici.CihazAyarla(kimlik, deger);
        }

        static void SenaryoCalistir(CihazYoneticisi yonetici, List<ISenaryo> senaryolar)
        {
            Console.WriteLine("--- MEVCUT SENARYOLAR ---");
            for (int i = 0; i < senaryolar.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {senaryolar[i].Ad}");
            }
            Console.Write("Calistirmak istediginiz senaryo: ");

            if (!int.TryParse(Console.ReadLine(), out int secim))
            {
                Console.WriteLine("Hata: Sayisal bir deger girmelisiniz!");
                return;
            }

            if (secim < 1 || secim > senaryolar.Count)
            {
                Console.WriteLine("Hata: Gecersiz senaryo secimi!");
                return;
            }

            ISenaryo secilenSenaryo = senaryolar[secim - 1];
            yonetici.SenaryoCalistir(secilenSenaryo);
        }
    }
}
