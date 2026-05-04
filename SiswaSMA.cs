using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tugasPBOFSistemSekolah
{
    public class SiswaSMA : Siswa
    {
        public SiswaSMA(string nama, int umur, string kelas) : base(nama, umur, kelas) { }
        //no 2d (buat method UjianNasional, override method aktivitas)
        public void UjianNasional()
        {
            Console.WriteLine($"{Nama} sedang menempuh Ujian Nasional.");
        }

        public override void Aktivitas()
        {
            Console.WriteLine($"{Nama} (siswa SMA) sedang fokus persiapan ujian.");
        }
    }
}
