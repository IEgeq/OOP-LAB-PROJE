using System;
using System.Collections.Generic;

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

    class KonsolBildirimServisi : IBildirimServisi
    {
        public void BildirimGonder(string mesaj)
        {
            Console.WriteLine($"Bildirim: {mesaj}");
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

        public Cihaz(int kimlik, string ad, CihazTuru tur)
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
            Console.WriteLine($"{Ad} acildi.");
        }

        public void Kapat()
        {
            if (!AcikMi)
            {
                throw new InvalidOperationException($"{Ad} zaten kapali!");
            }
            AcikMi = false;
            Console.WriteLine($"{Ad} kapatildi.");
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
                Console.WriteLine("Hata: Kapali lamba ayarlanamaz!");
                return;
            }

            if (deger < 1 || deger > 100)
            {
                Console.WriteLine("Hata: Parlaklik 1-100 arasinda olmalidir! Mevcut deger korundu.");
                return;
            }

            Parlaklik = deger;
            Console.WriteLine($"Parlaklik %{Parlaklik} olarak ayarlandi.");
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
                Console.WriteLine("Hata: Kapali klima ayarlanamaz!");
                return;
            }

            if (deger < 16 || deger > 30)
            {
                Console.WriteLine("Hata: Sicaklik 16-30 derece arasinda olmalidir! Mevcut deger korundu.");
                return;
            }

            HedefSicaklik = deger;
            Console.WriteLine($"Hedef sicaklik {HedefSicaklik} C olarak ayarlandi.");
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

    class CihazYoneticisi
    {
        private List<Cihaz> cihazlar;
        private IBildirimServisi bildirimServisi;

        public CihazYoneticisi(IBildirimServisi bildirimServisi)
        {
            cihazlar = new List<Cihaz>();
            this.bildirimServisi = bildirimServisi;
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

        public void YeniCihazEkle()
        {
            Console.Write("Kimlik: ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Kimlik sayisal bir deger olmalidir!");
                return;
            }

            if (CihazBul(kimlik) != null)
            {
                Console.WriteLine("Hata: Bu kimlikte bir cihaz zaten var!");
                return;
            }

            Console.Write("Cihaz Adi: ");
            string ad = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(ad))
            {
                Console.WriteLine("Hata: Cihaz adi bos olamaz!");
                return;
            }

            Console.Write("Tur (1: Lamba, 2: Klima, 3: Guvenlik Sistemi): ");
            if (!int.TryParse(Console.ReadLine(), out int tur))
            {
                Console.WriteLine("Hata: Gecersiz tur secimi!");
                return;
            }

            Cihaz yeniCihaz;

            if (tur == 1)
                yeniCihaz = new Lamba(kimlik, ad);
            else if (tur == 2)
                yeniCihaz = new Klima(kimlik, ad);
            else if (tur == 3)
                yeniCihaz = new GuvenlikSistemi(kimlik, ad);
            else
            {
                Console.WriteLine("Gecersiz cihaz turu!");
                return;
            }

            cihazlar.Add(yeniCihaz);
            Console.WriteLine("Cihaz eklendi.");
            bildirimServisi.BildirimGonder($"{yeniCihaz.Ad} sisteme eklendi.");
        }

        public void CihazAc()
        {
            Console.Write("Cihaz Kimligi: ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Gecersiz ID formati!");
                return;
            }

            Cihaz c = CihazBul(kimlik);
            if (c == null)
            {
                Console.WriteLine("Hata: Cihaz bulunamadi!");
                return;
            }

            try
            {
                c.Ac();
                bildirimServisi.BildirimGonder($"{c.Ad} acildi.");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Uyari: {ex.Message}");
            }
        }

        public void CihazKapat()
        {
            Console.Write("Cihaz Kimligi: ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Gecersiz ID formati!");
                return;
            }

            Cihaz c = CihazBul(kimlik);
            if (c == null)
            {
                Console.WriteLine("Hata: Cihaz bulunamadi!");
                return;
            }

            try
            {
                c.Kapat();
                bildirimServisi.BildirimGonder($"{c.Ad} kapatildi.");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Uyari: {ex.Message}");
            }
        }

        public void CihazAyarla()
        {
            Console.Write("Cihaz Kimligi: ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Gecersiz ID formati!");
                return;
            }

            Cihaz c = CihazBul(kimlik);
            if (c == null)
            {
                Console.WriteLine("Hata: Cihaz bulunamadi!");
                return;
            }

            if (c is IAyarlanabilir ayarlanabilirCihaz)
            {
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

                if (c is Lamba && (deger < 1 || deger > 100))
                {
                    ayarlanabilirCihaz.Ayarla(deger);
                    return;
                }

                if (c is Klima && (deger < 16 || deger > 30))
                {
                    ayarlanabilirCihaz.Ayarla(deger);
                    return;
                }

                ayarlanabilirCihaz.Ayarla(deger);

                if (c is Lamba lamba)
                    bildirimServisi.BildirimGonder($"{c.Ad} parlakligi %{lamba.Parlaklik} olarak ayarlandi.");
                else if (c is Klima klima)
                    bildirimServisi.BildirimGonder($"{c.Ad} {klima.HedefSicaklik} dereceye ayarlandi.");
            }
            else
            {
                Console.WriteLine("Bu cihaz ayarlanabilir degildir!");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
            CihazYoneticisi cihazYoneticisi = new CihazYoneticisi(bildirimServisi);

            while (true)
            {
                Console.WriteLine("\n--- AKILLI EV YONETIM MENUSU ---");
                Console.WriteLine("1. Cihazlari Listele");
                Console.WriteLine("2. Yeni Cihaz Ekle");
                Console.WriteLine("3. Cihaz Ac");
                Console.WriteLine("4. Cihaz Kapat");
                Console.WriteLine("5. Cihaz Ayarla");
                Console.WriteLine("0. Cikis");
                Console.Write("Seciminiz: ");

                string secim = Console.ReadLine();
                Console.WriteLine();

                if (secim == "1")
                {
                    cihazYoneticisi.CihazlariListele();
                }
                else if (secim == "2")
                {
                    cihazYoneticisi.YeniCihazEkle();
                }
                else if (secim == "3")
                {
                    cihazYoneticisi.CihazAc();
                }
                else if (secim == "4")
                {
                    cihazYoneticisi.CihazKapat();
                }
                else if (secim == "5")
                {
                    cihazYoneticisi.CihazAyarla();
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
    }
}
