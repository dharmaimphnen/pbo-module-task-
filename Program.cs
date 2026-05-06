//using System;
//using System.Collections.Generic;

//namespace SistemPerpustakaan
//{
//    // 2a. Kelas Item
//    public class Item
//    {
//        public string judul { get; set; }
//        public int tahun { get; set; }

//        public Item(string judul, int tahun)
//        {
//            this.judul = judul;
//            this.tahun = tahun;
//        }

//        // 3a. Method Deskripsi (menggunakan virtual agar bisa di-override)
//        public virtual void Deskripsi()
//        {
//            Console.WriteLine($"Item -> Judul: {judul}, Tahun: {tahun}");
//        }

//        // 3b. Method InfoItem
//        public void InfoItem()
//        {
//            Console.WriteLine($"Informasi Item: {judul} diterbitkan pada tahun {tahun}.");
//        }
//    }

//    // 2b. Kelas Buku mewarisi Item
//    public class Buku : Item
//    {
//        public string penulis { get; set; }

//        public Buku(string judul, int tahun, string penulis) : base(judul, tahun)
//        {
//            this.penulis = penulis;
//        }

//        // 4. Override Deskripsi
//        public override void Deskripsi()
//        {
//            Console.WriteLine($"Buku -> Judul: {judul}, Tahun: {tahun}, Penulis: {penulis}");
//        }

//        public void CekPenulis()
//        {
//            Console.WriteLine($"Penulis buku '{judul}' adalah {penulis}.");
//        }
//    }

//    // 2c. Kelas Majalah mewarisi Item
//    public class Majalah : Item
//    {
//        public int edisi { get; set; }

//        public Majalah(string judul, int tahun, int edisi) : base(judul, tahun)
//        {
//            this.edisi = edisi;
//        }

//        // 4. Override Deskripsi
//        public override void Deskripsi()
//        {
//            Console.WriteLine($"Majalah -> Judul: {judul}, Tahun: {tahun}, Edisi: {edisi}");
//        }

//        public void InfoEdisi()
//        {
//            Console.WriteLine($"Ini adalah majalah edisi ke-{edisi}.");
//        }
//    }

//    // 2d. Kelas Novel mewarisi Buku
//    public class Novel : Buku
//    {
//        public Novel(string judul, int tahun, string penulis) : base(judul, tahun, penulis) { }

//        public override void Deskripsi()
//        {
//            Console.WriteLine($"Novel -> Judul: {judul}, Tahun: {tahun}, Penulis: {penulis}");
//        }

//        public void BacaSinopsis()
//        {
//            Console.WriteLine($"Membaca sinopsis dari novel {judul}...");
//        }
//    }

//    // 2d. Kelas Komik mewarisi Buku
//    public class Komik : Buku
//    {
//        public Komik(string judul, int tahun, string penulis) : base(judul, tahun, penulis) { }

//        public override void Deskripsi()
//        {
//            Console.WriteLine($"Komik -> Judul: {judul}, Tahun: {tahun}, Penulis: {penulis}");
//        }

//        public void TampilkanIlustrasi()
//        {
//            Console.WriteLine($"Menampilkan ilustrasi karakter dari komik {judul}!");
//        }
//    }

//    // 2e. Kelas MajalahAnak mewarisi Majalah
//    public class MajalahAnak : Majalah
//    {
//        public MajalahAnak(string judul, int tahun, int edisi) : base(judul, tahun, edisi) { }

//        public override void Deskripsi()
//        {
//            Console.WriteLine($"Majalah Anak -> Judul: {judul}, Tahun: {tahun}, Edisi: {edisi}");
//        }

//        public void KategoriAnak()
//        {
//            Console.WriteLine($"Kategori: Majalah '{judul}' cocok untuk anak-anak.");
//        }
//    }

//    // 2e. Kelas MajalahTeknologi mewarisi Majalah
//    public class MajalahTeknologi : Majalah
//    {
//        public MajalahTeknologi(string judul, int tahun, int edisi) : base(judul, tahun, edisi) { }

//        public override void Deskripsi()
//        {
//            Console.WriteLine($"Majalah Teknologi -> Judul: {judul}, Tahun: {tahun}, Edisi: {edisi}");
//        }

//        public void TopikTeknologi()
//        {
//            Console.WriteLine($"Topik: Majalah '{judul}' membahas tren AI dan gadget terbaru.");
//        }
//    }

//    // 2f & 5. Kelas Perpustakaan
//    public class Perpustakaan
//    {
//        public List<Item> daftarItem = new List<Item>();

//        public void TambahItem(Item item)
//        {
//            daftarItem.Add(item);
//            Console.WriteLine($"[{item.judul}] berhasil ditambahkan ke perpustakaan.");
//        }

//        public void DaftarItem()
//        {
//            Console.WriteLine("\n=== DAFTAR ITEM PERPUSTAKAAN ===");
//            foreach (var item in daftarItem)
//            {
//                item.Deskripsi(); // Demonstrasi Polymorphism saat dipanggil
//            }
//            Console.WriteLine("================================\n");
//        }
//    }

//    // 6. Method Main
//    class Program
//    {
//        static void Main(string[] args)
//        {
//            // 6a. Buat objek perpustakaan
//            Perpustakaan perpusKota = new Perpustakaan();

//            // 6b. Buat beberapa objek item
//            Novel novel1 = new Novel("Laskar Pelangi", 2005, "Andrea Hirata");
//            Komik komik1 = new Komik("Detektif Conan", 1994, "Gosho Aoyama");
//            MajalahTeknologi techMagz = new MajalahTeknologi("InfoKomputer", 2023, 15);
//            MajalahAnak childMagz = new MajalahAnak("Bobo", 2024, 52);

//            // 6c. Tambahkan ke perpustakaan
//            perpusKota.TambahItem(novel1);
//            perpusKota.TambahItem(komik1);
//            perpusKota.TambahItem(techMagz);
//            perpusKota.TambahItem(childMagz);

//            // 6d & 6e. Tampilkan semua data & demonstrasi polymorphism
//            perpusKota.DaftarItem();

//            // 6f. Panggil method khusus
//            Console.WriteLine("=== MEMANGGIL METHOD KHUSUS ===");
//            novel1.BacaSinopsis();
//            komik1.TampilkanIlustrasi();
//            techMagz.TopikTeknologi();
//            childMagz.KategoriAnak();

//            // Jawaban Praktik untuk Soal No 3:
//            Console.WriteLine("\n--- Tes Soal 3 ---");
//            Console.WriteLine($"Info Lengkap Novel: {novel1.judul}, Terbit: {novel1.tahun}, Penulis: {novel1.penulis}");

//            // Jawaban Praktik untuk Soal No 5:
//            Console.WriteLine("\n--- Tes Soal 5 ---");
//            Item itemMisterius = new Komik("Naruto", 1999, "Masashi Kishimoto");
//            itemMisterius.Deskripsi();
//        }
//    }
//}

using System;
using System.Collections.Generic;

namespace SistemPerpustakaan
{
    // Kelas dasar
    public class Item
    {
        public string Judul { get; set; }
        public int Tahun { get; set; }

        public Item(string judul, int tahun)
        {
            Judul = judul;
            Tahun = tahun;
        }

        public virtual string Deskripsi()
        {
            return $"Item -> Judul: {Judul}, Tahun: {Tahun}";
        }

        public virtual string InfoItem()
        {
            return $"Judul: {Judul}, Tahun: {Tahun}";
        }
    }

    // Kelas Buku
    public class Buku : Item
    {
        public string Penulis { get; set; }

        public Buku(string judul, int tahun, string penulis)
            : base(judul, tahun)
        {
            Penulis = penulis;
        }

        public string CekPenulis()
        {
            return $"Penulis buku ini adalah: {Penulis}";
        }

        public override string Deskripsi()
        {
            return $"Buku -> Judul: {Judul}, Tahun: {Tahun}, Penulis: {Penulis}";
        }

        public override string InfoItem()
        {
            return $"Judul: {Judul}, Tahun: {Tahun}, Penulis: {Penulis}";
        }
    }

    // Kelas Majalah
    public class Majalah : Item
    {
        public int Edisi { get; set; }

        public Majalah(string judul, int tahun, int edisi)
            : base(judul, tahun)
        {
            Edisi = edisi;
        }

        public string InfoEdisi()
        {
            return $"Edisi majalah ini adalah: {Edisi}";
        }

        public override string Deskripsi()
        {
            return $"Majalah -> Judul: {Judul}, Tahun: {Tahun}, Edisi: {Edisi}";
        }

        public override string InfoItem()
        {
            return $"Judul: {Judul}, Tahun: {Tahun}, Edisi: {Edisi}";
        }
    }

    // Novel turunan Buku
    public class Novel : Buku
    {
        public string Sinopsis { get; set; }

        public Novel(string judul, int tahun, string penulis, string sinopsis)
            : base(judul, tahun, penulis)
        {
            Sinopsis = sinopsis;
        }

        public string BacaSinopsis()
        {
            return $"Sinopsis Novel: {Sinopsis}";
        }

        public override string Deskripsi()
        {
            return $"Novel -> Judul: {Judul}, Tahun: {Tahun}, Penulis: {Penulis}, Sinopsis: {Sinopsis}";
        }
    }

    // Komik turunan Buku
    public class Komik : Buku
    {
        public int JumlahHalaman { get; set; }

        public Komik(string judul, int tahun, string penulis, int jumlahHalaman)
            : base(judul, tahun, penulis)
        {
            JumlahHalaman = jumlahHalaman;
        }

        public string TampilkanIlustrasi()
        {
            return $"Komik ini memiliki {JumlahHalaman} halaman ilustrasi.";
        }

        public override string Deskripsi()
        {
            return $"Komik -> Judul: {Judul}, Tahun: {Tahun}, Penulis: {Penulis}, Halaman: {JumlahHalaman}";
        }
    }

    // Majalah Anak turunan Majalah
    public class MajalahAnak : Majalah
    {
        public string Tema { get; set; }

        public MajalahAnak(string judul, int tahun, int edisi, string tema)
            : base(judul, tahun, edisi)
        {
            Tema = tema;
        }

        public string KategoriAnak()
        {
            return $"Majalah anak dengan tema: {Tema}";
        }

        public override string Deskripsi()
        {
            return $"Majalah Anak -> Judul: {Judul}, Tahun: {Tahun}, Edisi: {Edisi}, Tema: {Tema}";
        }
    }

    // Majalah Teknologi turunan Majalah
    public class MajalahTeknologi : Majalah
    {
        public string Topik { get; set; }

        public MajalahTeknologi(string judul, int tahun, int edisi, string topik)
            : base(judul, tahun, edisi)
        {
            Topik = topik;
        }

        public string TopikTeknologi()
        {
            return $"Topik teknologi pada majalah ini: {Topik}";
        }

        public override string Deskripsi()
        {
            return $"Majalah Teknologi -> Judul: {Judul}, Tahun: {Tahun}, Edisi: {Edisi}, Topik: {Topik}";
        }
    }

    // Kelas Perpustakaan
    public class Perpustakaan
    {
        private List<Item> koleksi = new List<Item>();

        public void TambahItem(Item item)
        {
            koleksi.Add(item);
        }

        public void DaftarItem()
        {
            Console.WriteLine("===== DAFTAR ITEM PERPUSTAKAAN =====");
            foreach (Item item in koleksi)
            {
                Console.WriteLine(item.Deskripsi());
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Buat objek perpustakaan
            Perpustakaan perpustakaan = new Perpustakaan();

            // Buat beberapa objek item
            Novel novel = new Novel(
                "Petualangan Mas Rusdi dan Mas Hambali",
                2005,
                "Amba Sigh",
                "Kisah petualangan anak-anak ngawi."
            );

            Komik komik = new Komik(
                "Pertempuran Rakyat Rongawi",
                1995,
                "Leon Subiyanto Kennedy",
                200
            );

            Majalah majalah = new Majalah(
                "Wowok",
                2022,
                12
            );

            MajalahAnak majalahAnak = new MajalahAnak(
                "Wowok and Friends",
                2023,
                5,
                "Cerita dan edukasi anak"
            );

            MajalahTeknologi majalahTeknologi = new MajalahTeknologi(
                "Bapak ku Kopling",
                2024,
                8,
                "Otomotif"
            );

            // Tambahkan ke perpustakaan
            perpustakaan.TambahItem(novel);
            perpustakaan.TambahItem(komik);
            perpustakaan.TambahItem(majalah);
            perpustakaan.TambahItem(majalahAnak);
            perpustakaan.TambahItem(majalahTeknologi);

            // Tampilkan semua data
            perpustakaan.DaftarItem();

            Console.WriteLine();
            Console.WriteLine("===== METHOD KHUSUS =====");
            Console.WriteLine(novel.BacaSinopsis());
            Console.WriteLine(komik.TampilkanIlustrasi());
            Console.WriteLine(majalah.InfoEdisi());
            Console.WriteLine(majalahAnak.KategoriAnak());
            Console.WriteLine(majalahTeknologi.TopikTeknologi());
            Console.WriteLine(novel.CekPenulis());

            Console.WriteLine();
            Console.WriteLine("===== POLYMORPHISM =====");
            Item item1 = new Novel(
                "Yes King",
                2014,
                "King Nasir",
                "Petualangan Yanto dan teman-temannya di dunia Suki."
            );

            Item item2 = new Komik(
                "Saruto",
                2002,
                "Masasih Kasih",
                500
            );

            Console.WriteLine(item1.Deskripsi());
            Console.WriteLine(item2.Deskripsi());

            Console.WriteLine();
            Console.WriteLine("===== INFO LENGKAP NOVEL =====");
            Console.WriteLine(novel.InfoItem());

            Console.ReadKey();
        }
    }
}