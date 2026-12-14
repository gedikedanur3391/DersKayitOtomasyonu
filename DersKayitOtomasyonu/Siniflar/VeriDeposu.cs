using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DersKayitOtomasyonu.Siniflar
{
    public static class VeriDeposu
    {
        public static List<DersKaydi> DersKayitlari = new List<DersKaydi>();
        public static List<Ders> Dersler = new List<Ders>();

        static VeriDeposu()
        {
            DersVeritabanıSistemleri dersVT = new DersVeritabanıSistemleri();
            Dersler = dersVT.DersleriGetir();

            DersKayitVeritabaniIslemleri kayitVT = new DersKayitVeritabaniIslemleri();
            DersKayitlari = kayitVT.DersKayitlariniGetir();
        }
    }
}
