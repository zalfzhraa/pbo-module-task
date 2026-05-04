using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tugasPBOFSistemSekolah
{
    public class SiswaSD : Siswa
    {
        public SiswaSD(string nama, int umur, string kelas) : base(nama, umur, kelas) { }
        //no 2d (buat method Main, override method aktivitas)
        public void Main()
        {
            Console.WriteLine($"{Nama} sednag bermain di halaman sekolah.");
        }

        public override void Aktivitas()
        {
            Console.WriteLine($"{Nama} (siswa SD) sedang belajar sambil bermain.");
        }
    }
}
