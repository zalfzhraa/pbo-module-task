using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tugasPBOFSistemSekolah
{
    public class Sekolah
    {
        private List<Orang> daftarOrang = new List<Orang>();

        public void TambahOrang(Orang orang)
        {
            daftarOrang.Add(orang);
        }

        public void DaftarOrang()   //no 2f (buat method DaftarOrang)
        {
            Console.WriteLine("--- DAFTAR ORANG YANG ADA DI SEKOLAH ---");
            foreach (var orang in daftarOrang)
            {
                orang.InfoOrang();
                orang.Aktivitas();
                Console.WriteLine();
            }
        }
    }
}
