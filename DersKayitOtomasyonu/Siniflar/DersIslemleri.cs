using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace DersKayitOtomasyonu.Siniflar
{
    public class DersIslemleri
    {
        public List<Ders> Dersler = VeriDeposu.Dersler;
        public List <Ders> SecilenDersler = new List<Ders>();
        public bool DersEkle (Ders ders)
        {
            if (SecilenDersler.Contains(ders))
            {
                return false;
            }
            if (ders.Kontenjan > 0)
            {
                SecilenDersler.Add(ders);
                ders.Kontenjan--;
                return true;
            }
            return false;
        }
        public void DersCikar (Ders ders)
        {
            if (SecilenDersler.Contains(ders))
            {
                SecilenDersler.Remove(ders);
                ders.Kontenjan++;
            }
        }

        public bool DersZatenSecilmisMi(Ders ders)
        {
           return SecilenDersler.Contains (ders);
        }

        public bool DersCakisiyorMu(Ders yeniDers)
        {
            foreach (Ders secilenDers in SecilenDersler)
            {
                if (secilenDers.DersGunu == yeniDers.DersGunu && yeniDers.BaslangicSaati < secilenDers.BitisSaati && yeniDers.BitisSaati > secilenDers.BaslangicSaati)
                {
                    return true;
                } 
            }
            return false;
        }

        public bool OnKosulSaglanıyorMu(Ders ders, Ogrenci ogrenci)
        {
            if (string.IsNullOrEmpty(ders.OnKosulDersKodu))
            {
                return true;
            }

            if (ogrenci.GecilenDersler.Contains(ders.OnKosulDersKodu))
            {
                return true;
            }
            return false;
        }

        public bool DersGecilmisMi(Ders ders, Ogrenci ogrenci)
        {
            return ogrenci.GecilenDersler.Contains(ders.DersKodu);
        }
    }
}
