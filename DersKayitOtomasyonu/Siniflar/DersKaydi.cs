using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DersKayitOtomasyonu.Siniflar
{
    public class DersKaydi
    {
        private string ogrenciNo;
        private string dersKodu;
        private string onayDurumu;
        public string OgrenciAdi {  get; set;}
        public string DersAdi { get; set;}
        public string DersGunu { get; set;}
        public string DersSaati {  get; set;}
        public string OgrenciNo
        {
            get { return ogrenciNo; }
            set { ogrenciNo = value; }
        }
        public string DersKodu
        {
            get { return dersKodu; }
            set { dersKodu = value; }
        }
        public string OnayDurumu
        {
            get { return onayDurumu;}
            set { onayDurumu = value;}
        }
        public string DanismanNotu { get; set; }
        public string DanismanNo { get; set;}
    }
}
