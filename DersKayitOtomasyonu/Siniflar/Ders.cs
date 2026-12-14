using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DersKayitOtomasyonu.Siniflar
{
    public class Ders
    {
        private string dersKodu;
        private string dersAdı;
        private int kredi;
        private int akts;
        private int kontenjan;
        public string DersGunu {  get; set;}
        public TimeSpan BaslangicSaati { get; set;}
        public TimeSpan BitisSaati { get; set;}
        public string OnKosulDersKodu {  get; set;}

        public string DersTuru { get; set; }

        public string DersKodu
        {
            get { return dersKodu; }
            set { dersKodu = value; }
        }
        public string DersAdı
        {
            get { return dersAdı; }
            set { dersAdı = value; }
        }
        public int Kredi
        {
            get { return kredi; }
            set { kredi = value; }
        }
        public int AKTS
        {
            get { return akts;}
            set { akts = value;}
        }
        public int Kontenjan
        {
            get { return kontenjan; }
            set {  kontenjan = value;}

        }
        public int ToplamKontenjan { get; set; }

    }
}
