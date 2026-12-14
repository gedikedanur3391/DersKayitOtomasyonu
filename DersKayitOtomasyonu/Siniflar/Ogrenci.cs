using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace DersKayitOtomasyonu.Siniflar
{
    public class Ogrenci:Kullanici
    {
        public override string KullaniciTuru()
        {
            return "Öğrenci";
            
        }
        public string DanismanNo { get; set; }
        private string bolum;
        private int sinif;
        public List<string> GecilenDersler = new List<string>();

        public string Bolum
        {
            get { return bolum; }
            set { bolum = value; }
        }

        public int Sinif
        {
            get { return sinif; }
            set { sinif = value; }

        }


    }
}
