using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DersKayitOtomasyonu.Siniflar
{
    public class Danisman:Kullanici
    {
        public override string KullaniciTuru()
        {
            return "Danışman";
        }
        private string uzmanlikAlani;

        public string UzmanlıkAlani
        {
            get {  return uzmanlikAlani;}
            set { uzmanlikAlani = value;}
        }

    }
}
