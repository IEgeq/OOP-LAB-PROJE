using System;
using System.Collections.Generic;

namespace AkilliEvSistemi
{
    interface IKomutlar
    {
        void Ac();
        void Kapat();
    }

    enum CihazTuru
    {
        Lamba = 1,
        Klima = 2,
        GuvenlikSistemi = 3
    }

    class Cihaz : IKomutlar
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

        public void BilgileriGoster()
        {
            string durum = AcikMi ? "Acik" : "Kapali";
            Console.WriteLine($"ID: {Kimlik} | Ad: {Ad} | Tur: {Tur} | Durum: {durum}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Cihaz> cihazlar = new List<Cihaz>();

            cihazlar.Add(new Cihaz(1, "Salon Lambasi", CihazTuru.Lamba));
            cihazlar.Add(new Cihaz(2, "Ust Kat Klimasi", CihazTuru.Klima));
            cihazlar.Add(new Cihaz(3, "Kapi Guvenlik", CihazTuru.GuvenlikSistemi));

            while (true)
            {
                Console.WriteLine("\n--- AKILLI EV YONETIM MENUSU ---");
                Console.WriteLine("1. Cihazlari Listele");
                Console.WriteLine("2. Yeni Cihaz Ekle");
                Console.WriteLine("3. Cihaz Ac");
                Console.WriteLine("4. Cihaz Kapat");
                Console.WriteLine("0. Cikis");
                Console.Write("Seciminiz: ");

                string secim = Console.ReadLine();
                Console.WriteLine();

                switch (secim)
                {
                    case "1":
                        CihazlariListele(cihazlar);
                        break;
                    case "2":
                        YeniCihazEkle(cihazlar);
                        break;
                    case "3":
                        CihazDurumDegistir(cihazlar, true);
                        break;
                    case "4":
                        CihazDurumDegistir(cihazlar, false);
                        break;
                    case "0":
                        Console.WriteLine("Programdan cikiliyor...");
                        return;
                    default:
                        Console.WriteLine("Gecersiz secim! Lutfen tekrar deneyin.");
                        break;
                }
            }
        }

        static void CihazlariListele(List<Cihaz> cihazlar)
        {
            if (cihazlar.Count == 0)
            {
                Console.WriteLine("Sistemde kayitli cihaz bulunmuyor.");
                return;
            }

            Console.WriteLine("--- KAYITLI CIHAZLAR ---");
            foreach (Cihaz cihaz in cihazlar)
            {
                cihaz.BilgileriGoster();
            }
        }

        static void YeniCihazEkle(List<Cihaz> cihazlar)
        {
            Console.Write("Cihaz Kimligi (ID): ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Kimlik sayisal bir deger olmalidir!");
                return;
            }

            foreach (Cihaz mevcut in cihazlar)
            {
                if (mevcut.Kimlik == kimlik)
                {
                    Console.WriteLine($"Hata: {kimlik} kimligine sahip bir cihaz zaten mevcut!");
                    return;
                }
            }

            Console.Write("Cihaz Adi: ");
            string ad = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(ad))
            {
                Console.WriteLine("Hata: Cihaz adi bos birakilamaz!");
                return;
            }

            Console.WriteLine("Cihaz Turu Secin (1: Lamba, 2: Klima, 3: Guvenlik Sistemi): ");
            if (!int.TryParse(Console.ReadLine(), out int turSecim) || !Enum.IsDefined(typeof(CihazTuru), turSecim))
            {
                Console.WriteLine("Hata: Gecersiz cihaz turu sectiniz!");
                return;
            }

            CihazTuru secilenTur = (CihazTuru)turSecim;
            Cihaz yeniCihaz = new Cihaz(kimlik, ad, secilenTur);
            cihazlar.Add(yeniCihaz);

            Console.WriteLine("Yeni cihaz basariyla eklendi (Baslangic durumu: Kapali).");
        }

        static void CihazDurumDegistir(List<Cihaz> cihazlar, bool acilsinMi)
        {
            Console.Write("Islem yapilacak cihaz kimligi (ID): ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Gecersiz ID formati!");
                return;
            }

            Cihaz bulunanCihaz = null;
            foreach (Cihaz cihaz in cihazlar)
            {
                if (cihaz.Kimlik == kimlik)
                {
                    bulunanCihaz = cihaz;
                    break;
                }
            }

            if (bulunanCihaz == null)
            {
                Console.WriteLine($"Hata: {kimlik} kimligine sahip bir cihaz bulunamadi!");
                return;
            }

            try
            {
                if (acilsinMi)
                    bulunanCihaz.Ac();
                else
                    bulunanCihaz.Kapat();
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Uyari: {ex.Message}");
            }
        }
    }
}
