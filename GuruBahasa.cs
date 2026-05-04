using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tugasPBOFSistemSekolah
{
    public class GuruBahasa : Guru
    {
        public GuruBahasa(string nama, int umur, string mataPelajaran) : base(nama, umur, mataPelajaran) { }
        //no 2e (buat method MengajarBahasa)
        public void MengajarBahasa()
        {
            Console.WriteLine($"{Nama} sedang mengajarkan siswanya SPOK.");
        }
    }
}
