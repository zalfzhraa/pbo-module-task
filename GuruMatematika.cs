using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tugasPBOFSistemSekolah
{
    public class GuruMatematika : Guru
{
    public GuruMatematika(string nama, int umur, string mataPelajaran) : base(nama, umur, mataPelajaran) { }
        //no 2e (buat method MengajarHitung)
        public void MengajarHitung()
    {
        Console.WriteLine($"{Nama} sedang mengajarkan trigonometri...");
    }
}
}
