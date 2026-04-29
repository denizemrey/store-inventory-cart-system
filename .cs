using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;


// Ürün bilgilerini tutan sınıf.
class Urun
{
    public string Isim { get; set; }
    public double Fiyat { get; set; }
    public int Stok { get; set; }
}

class Program
{
    // Admin girişinde kullanılacak sabit şifre
    const string AdminSifresi = "1234";
    const string UrunDosyaYolu = "urunler.json";


    static void Main(string[] args)
    {
        // Program başladığında varsayılan ürün listesi
        List<Urun> menu = UrunleriDosyadanOku();


        while (true)
        {
            Console.WriteLine("\n--- Giriş Menüsü ---");
            Console.WriteLine("1- Müşteri Girişi");
            Console.WriteLine("2- Admin Girişi");
            Console.WriteLine("0- Programdan Çık");
            Console.Write("Seçiminiz: ");

            string secim = Console.ReadLine();

            if (secim == "0")
            {
                break;
            }
            else if (secim == "1")
            {
                // Her müşteri girişi için yeni bir sepet oluşturur
                Dictionary<int, int> sepet = new Dictionary<int, int>();
                MusteriPaneli(menu, sepet);
            }
            else if (secim == "2")
            {
                Console.Write("Admin şifresi: ");
                string sifre = Console.ReadLine();

                if (sifre == AdminSifresi)
                {
                    AdminPaneli(menu);
                }
                else
                {
                    Console.WriteLine("Şifre hatalı.");
                }
            }
            else
            {
                Console.WriteLine("Geçersiz seçim.");
            }
        }
    }

    static void MusteriPaneli(List<Urun> menu, Dictionary<int, int> sepet)
    {
        while (true)
        {
            Console.WriteLine("\n--- Müşteri Menüsü ---");
            Console.WriteLine("1- Sepete Ekle");
            Console.WriteLine("2- Sepetten Çıkar");
            Console.WriteLine("3- Katalog Göster");
            Console.WriteLine("4- Fatura Yazdır");
            Console.WriteLine("0- Çıkış");
            Console.Write("Seçiminiz: ");

            string secim = Console.ReadLine();

            if (secim == "0")
            {
                break;
            }
            else if (secim == "1")
            {
                KatalogYazdir(menu);

                Console.Write("Eklenecek ürün numarası: ");
                string urunSecim = Console.ReadLine();

                if (!int.TryParse(urunSecim, out int secilenNumara))
                {
                    Console.WriteLine("Harf girdiniz.");
                    continue;
                }

                if (secilenNumara < 1 || secilenNumara > menu.Count)
                {
                    Console.WriteLine("Böyle bir ürün bulunmuyor.");
                    continue;
                }

                SepeteEkle(menu, sepet, secilenNumara);
            }
            else if (secim == "2")
            {
                Console.Write("Çıkarılacak ürün numarası: ");
                string urunSecim = Console.ReadLine();

                if (!int.TryParse(urunSecim, out int secilenNumara))
                {
                    Console.WriteLine("Harf girdiniz.");
                    continue;
                }

                if (secilenNumara < 1 || secilenNumara > menu.Count)
                {
                    Console.WriteLine("Böyle bir ürün bulunmuyor.");
                    continue;
                }

                SepettenCikar(menu, sepet, secilenNumara);
            }
            else if (secim == "3")
            {
                KatalogYazdir(menu);
            }
            else if (secim == "4")
            {
                FaturaYazdir(sepet, menu);
            }
            else
            {
                Console.WriteLine("Geçersiz işlem.");
            }
        }

        // Müşteri panelinden çıkarken son fatura gösterilir.
        FaturaYazdir(sepet, menu);
    }

    static void AdminPaneli(List<Urun> menu)
    {
        while (true)
        {
            Console.WriteLine("\n--- Admin Paneli ---");
            Console.WriteLine("1- Katalog Göster");
            Console.WriteLine("2- Stok Güncelle");
            Console.WriteLine("0- Admin Çıkış");
            Console.Write("Seçiminiz: ");

            string secim = Console.ReadLine();

            if (secim == "0")
            {
                break;
            }
            else if (secim == "1")
            {
                KatalogYazdir(menu);
            }
            else if (secim == "2")
            {
                KatalogYazdir(menu);

                Console.Write("Stoku güncellenecek ürün numarası: ");
                string urunSecim = Console.ReadLine();

                if (!int.TryParse(urunSecim, out int secilenNumara))
                {
                    Console.WriteLine("Hatalı giriş.");
                    continue;
                }

                if (secilenNumara < 1 || secilenNumara > menu.Count)
                {
                    Console.WriteLine("Böyle bir ürün bulunmuyor.");
                    continue;
                }

                Console.Write("Yeni stok miktarı: ");
                string stokSecim = Console.ReadLine();

                if (!int.TryParse(stokSecim, out int yeniStok))
                {
                    Console.WriteLine("Hatalı stok girişi.");
                    continue;
                }

                if (yeniStok < 0)
                {
                    Console.WriteLine("Stok negatif olamaz.");
                    continue;
                }

                Urun secilenUrun = menu[secilenNumara - 1];
                secilenUrun.Stok = yeniStok;
                UrunleriDosyayaKaydet(menu);

                Console.WriteLine(secilenUrun.Isim + " stok miktarı güncellendi.");

            }
            else
            {
                Console.WriteLine("Geçersiz seçim.");
            }
        }
    }

    static void KatalogYazdir(List<Urun> menu)
    {
        Console.WriteLine("\n--- Katalog ---");

        for (int i = 0; i < menu.Count; i++)
        {
            Console.WriteLine((i + 1) + ". " + menu[i].Isim + " - " + menu[i].Fiyat + " TL" + " | Stok: " + menu[i].Stok);
        }
    }

    static void SepeteEkle(List<Urun> menu, Dictionary<int, int> sepet, int secilenNumara)
    {
        Urun secilenUrun = menu[secilenNumara - 1];

        // Stok yoksa ürün sepete eklenmez.
        if (secilenUrun.Stok <= 0)
        {
            Console.WriteLine("Ürün stokta kalmadı.");
            return;
        }

        // Ürün sepete eklenince stok 1 azalır.
        secilenUrun.Stok--;
        UrunleriDosyayaKaydet(menu);

        // Ürün sepette varsa adedi artırılır, yoksa ilk kez eklenir.
        if (sepet.ContainsKey(secilenNumara))
        {
            sepet[secilenNumara]++;
        }
        else
        {
            sepet.Add(secilenNumara, 1);
        }

        Console.WriteLine(secilenUrun.Isim + " sepete eklendi.");
    }

    static void SepettenCikar(List<Urun> menu, Dictionary<int, int> sepet, int secilenNumara)
    {
        // Ürün sepette yoksa çıkarma işlemi yapılmaz.
        if (!sepet.ContainsKey(secilenNumara))
        {
            Console.WriteLine("Bu ürün sepette yok.");
            return;
        }

        sepet[secilenNumara]--;

        // Ürün sepetten çıkarılınca stok geri artırılır.
        Urun secilenUrun = menu[secilenNumara - 1];
        secilenUrun.Stok++;
        UrunleriDosyayaKaydet(menu);

        // Adet 0 olursa ürün sepetten tamamen kaldırır
        if (sepet[secilenNumara] == 0)
        {
            sepet.Remove(secilenNumara);
        }

        Console.WriteLine(secilenUrun.Isim + " sepetten çıkarıldı.");
    }

    static void FaturaYazdir(Dictionary<int, int> sepet, List<Urun> menu)
    {
        if (sepet.Count == 0)
        {
            Console.WriteLine("\nSepet boş.");
            return;
        }

        Console.WriteLine("\n--- Sepet Özeti ---");
        double toplamHesap = 0;

        // Sepetteki her ürün için adet, satır toplamı ve genel toplam hesaplanır.
        foreach (var item in sepet)
        {
            int urunNo = item.Key;
            int adet = item.Value;

            Urun urun = menu[urunNo - 1];

            double satirToplam = urun.Fiyat * adet;
            toplamHesap += satirToplam;

            Console.WriteLine(urun.Isim + " x " + adet + " = " + satirToplam + " TL");
        }

        Console.WriteLine("\nToplam hesap: " + toplamHesap + " TL");
    }

    static List<Urun> VarsayilanUrunleriOlustur()
    {
        // Programın başlangıç ürünleri.
        Urun u1 = new Urun(); u1.Isim = "Sweatshirt"; u1.Fiyat = 60; u1.Stok = 10;
        Urun u2 = new Urun(); u2.Isim = "Çorap"; u2.Fiyat = 80; u2.Stok = 10;
        Urun u3 = new Urun(); u3.Isim = "Gömlek"; u3.Fiyat = 90; u3.Stok = 10;
        Urun u4 = new Urun(); u4.Isim = "Pantolon"; u4.Fiyat = 100; u4.Stok = 10;

        List<Urun> menu = new List<Urun>();
        menu.Add(u1);
        menu.Add(u2);
        menu.Add(u3);
        menu.Add(u4);

        return menu;
    }
    static List<Urun> UrunleriDosyadanOku()
    {
        // Eğer ürün dosyası yoksa varsayılan ürünler oluştur
        if (!File.Exists(UrunDosyaYolu))
        {
            List<Urun> varsayilanUrunler = VarsayilanUrunleriOlustur();

            // İlk çalıştırmada varsayılan ürünler JSON dosyasına kayit eder
            UrunleriDosyayaKaydet(varsayilanUrunler);

            return varsayilanUrunler;
        }

        // JSON dosyasındaki tüm metin okunur.
        string json = File.ReadAllText(UrunDosyaYolu);

        // Dosya boşsa programın hata vermemesi için varsayılan ürünler döndürür.
        if (string.IsNullOrWhiteSpace(json))
        {
            return VarsayilanUrunleriOlustur();
        }

        // JSON metni List<Urun> tipine dönüştürülür.
        List<Urun> urunler = JsonSerializer.Deserialize<List<Urun>>(json);

        // JSON okunamazsa veya sonuç boş gelirse varsayılan ürünler kullanır
        if (urunler == null)
        {
            return VarsayilanUrunleriOlustur();
        }

        // Dosyadan başarıyla okunan ürün listesi döndürür
        return urunler;
    }

    static void UrunleriDosyayaKaydet(List<Urun> menu)
    {
        // JSON dosyasının okunabilir ve düzenli görünmesi için ayar yapılır.
        JsonSerializerOptions ayarlar = new JsonSerializerOptions();
        ayarlar.WriteIndented = true;

        // Ürün listesi JSON formatına çevrilir.
        string json = JsonSerializer.Serialize(menu, ayarlar);

        // JSON metni urunler.json dosyasına yazılır.
        File.WriteAllText(UrunDosyaYolu, json);
    }

}
