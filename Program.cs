using tugasPBOFSistemSekolah;

class Program
{
    static void Main(string[] args)
    {
        Sekolah sekolahKu = new Sekolah();

        SiswaSD siswasd1 = new SiswaSD("Budi", 10, "4A");
        SiswaSMA siswasma1 = new SiswaSMA("Siska", 17, "12 IPA");
        SiswaSMA siswasma2 = new SiswaSMA("Sania", 17, "12 IPA");
        GuruMatematika guru1 = new GuruMatematika("Pak Heru", 40, "Matematika");
        GuruMatematika guru3 = new GuruMatematika("Pak Harto", 30, "Matematika");
        GuruBahasa guru2 = new GuruBahasa("Bu Ani", 35, "Bahasa Inggris");

        //memasukkan orang ke sekolah
        sekolahKu.TambahOrang(siswasd1);
        sekolahKu.TambahOrang(siswasma1);
        sekolahKu.TambahOrang(guru1);
        sekolahKu.TambahOrang(guru2);

        sekolahKu.DaftarOrang();

        guru1.InfoOrang();


        Console.WriteLine();
        Console.WriteLine("PANGGIL METHOD  KHUSUS");
        siswasd1.Main();
        siswasma1.UjianNasional();
        guru1.MengajarHitung();
        guru2.MengajarBahasa();


        //soal1
        Siswa siswaUmum = new Siswa("Sasa", 15, "9A");
        Guru guruUmum = new Guru("Pak Budi", 40, "IPA");

        siswaUmum.Aktivitas();
        guruUmum.Aktivitas();
        Console.WriteLine();

        //soal2
        guru1.MengajarHitung();
        Console.WriteLine();

        // soal3
        guru3.InfoOrang();
        guru3.Mengajar();
        Console.WriteLine();

        //soal4
        siswasma1.UjianNasional();
        Console.WriteLine();

        //soal5
        Orang orangRandom = new SiswaSD("Dodo", 10, "4B");
        orangRandom.Aktivitas();

        Console.ReadLine();
    }
}