using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tugasPBOFSistemSekolah
{
    public class Siswa : Orang  //no 2b (buat property Kelas, buat method Belajar, override method aktivitas)
    {
        public string Kelas { get; set; }

        public Siswa(string nama, int umur, string kelas) : base(nama, umur)
        {
            Kelas = kelas;
        }

        public void Belajar()
        {
            Console.WriteLine($"{Nama} belajar di kelas {Kelas}.");
        }

        public override void Aktivitas()
        {
            Console.WriteLine($"{Nama} (seorang siswa) sedang mengikuti kegiatan belajar mengajar.");
        }
    }
}