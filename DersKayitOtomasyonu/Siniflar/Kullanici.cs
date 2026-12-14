using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DersKayitOtomasyonu.Siniflar
{
   public abstract class Kullanici
    {
        public abstract string KullaniciTuru();
        private string kullaniciNo;
        private string adSoyad;
        private string sifre;

        public string KullaniciNo
        {
            get {return kullaniciNo; }
            set { kullaniciNo = value;}
        }

        public string AdSoyad
        {
            get { return adSoyad; }
            set {adSoyad = value; }
        }

        public string Sifre
        {
            get {return sifre; }
            set {  sifre = value;}
        }

    }
}
