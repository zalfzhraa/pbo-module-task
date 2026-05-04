using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tugasPBOFSistemSekolah
{
    public class Guru : Orang
    {
        public string MataPelajaran { get; set; }    //no 2c (buat property MataPelajaran, buat method Mengajar, override method aktivitas)

        public Guru(string nama, int umur, string mataPelajaran) : base(nama, umur)
        {
            MataPelajaran = mataPelajaran;
        }

        public void Mengajar()
        {
            Console.WriteLine($"{Nama} mengajar mata pelajaran {MataPelajaran}.");
        }

        public override void Aktivitas()
        {
            Console.WriteLine($"{Nama} sedang memberikan materi di kelas.");
        }
    }
}
