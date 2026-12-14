using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DersKayitOtomasyonu.Siniflar
{
    public class DanismanIslemleri
    {
        public void Onayla(DersKaydi kayit)
        {
            kayit.OnayDurumu = "Onayladı";
        }
        public void Reddet(DersKaydi kayit)
        {
            kayit.OnayDurumu = "Reddedildi";
        }
    }
}
