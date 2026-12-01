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

    class Program
    {
        static void Main(string[] args)
        {
            List<Cihaz> cihazlar = new List<Cihaz>();

            cihazlar.Add(new Lamba(1, "Salon Lambasi"));
            cihazlar.Add(new Klima(2, "Salon Klimasi"));
            cihazlar.Add(new GuvenlikSistemi(3, "Ana Kapi Guvenlik"));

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
                    CihazlariListele(cihazlar);
                }
                else if (secim == "2")
                {
                    YeniCihazEkle(cihazlar);
                }
                else if (secim == "3")
                {
                    CihazAcKapat(cihazlar, true);
                }
                else if (secim == "4")
                {
                    CihazAcKapat(cihazlar, false);
                }
                else if (secim == "5")
                {
                    CihazAyarla(cihazlar);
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

        static void CihazlariListele(List<Cihaz> cihazlar)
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

        static void YeniCihazEkle(List<Cihaz> cihazlar)
        {
            Console.Write("Kimlik: ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Kimlik sayisal bir deger olmalidir!");
                return;
            }

            if (CihazBul(cihazlar, kimlik) != null)
            {
                Console.WriteLine("Hata: Bu kimlikte bir cihaz zaten var!");
                return;
            }

            Console.Write("Cihaz Adi: ");
            string ad = Console.ReadLine();

            Console.Write("Tur (1: Lamba, 2: Klima, 3: Guvenlik Sistemi): ");
            if (!int.TryParse(Console.ReadLine(), out int tur))
            {
                Console.WriteLine("Hata: Gecersiz tur secimi!");
                return;
            }

            if (tur == 1)
                cihazlar.Add(new Lamba(kimlik, ad));
            else if (tur == 2)
                cihazlar.Add(new Klima(kimlik, ad));
            else if (tur == 3)
                cihazlar.Add(new GuvenlikSistemi(kimlik, ad));
            else
            {
                Console.WriteLine("Gecersiz cihaz turu!");
                return;
            }

            Console.WriteLine("Cihaz eklendi.");
        }

        static void CihazAcKapat(List<Cihaz> cihazlar, bool acilsinMi)
        {
            Console.Write("Cihaz Kimligi: ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Gecersiz ID formati!");
                return;
            }

            Cihaz c = CihazBul(cihazlar, kimlik);
            if (c == null)
            {
                Console.WriteLine("Hata: Cihaz bulunamadi!");
                return;
            }

            try
            {
                if (acilsinMi)
                    c.Ac();
                else
                    c.Kapat();
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Uyari: {ex.Message}");
            }
        }

        static void CihazAyarla(List<Cihaz> cihazlar)
        {
            Console.Write("Cihaz Kimligi: ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Gecersiz ID formati!");
                return;
            }

            Cihaz c = CihazBul(cihazlar, kimlik);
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

                ayarlanabilirCihaz.Ayarla(deger);
            }
            else
            {
                Console.WriteLine("Bu cihaz ayarlanabilir degildir!");
            }
        }

        static Cihaz CihazBul(List<Cihaz> cihazlar, int kimlik)
        {
            foreach (Cihaz c in cihazlar)
            {
                if (c.Kimlik == kimlik)
                    return c;
            }
            return null;
        }
    }
}
