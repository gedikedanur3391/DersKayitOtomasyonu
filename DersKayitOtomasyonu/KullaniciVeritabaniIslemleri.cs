using DersKayitOtomasyonu.Siniflar;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DersKayitOtomasyonu
{
    public class KullaniciVeritabaniIslemleri
    {
        public Kullanici KullaniciGetir(string kullaniciNo, string sifre)
        {
            VeritabaniBaglantisi vt = new VeritabaniBaglantisi();

            using (SqlConnection baglanti = vt.BaglantiGetir())
            {
                baglanti.Open();

                string sorgu = @"
        SELECT 
            k.KullaniciNo,
            k.AdSoyad,
            k.Sifre,
            k.KullaniciTuru,
            o.Bolum,
            o.Sinif,
            o.DanismanNo
        FROM Kullanicilar k
        LEFT JOIN Ogrenciler o ON k.KullaniciNo = o.KullaniciNo
        WHERE k.KullaniciNo = @no AND k.Sifre = @sifre";

                SqlCommand komut = new SqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@no", kullaniciNo);
                komut.Parameters.AddWithValue("@sifre", sifre);

                SqlDataReader okuyucu = komut.ExecuteReader();

                if (okuyucu.Read())
                {
                    if (okuyucu["KullaniciTuru"].ToString() == "Öğrenci")
                    {
                        Ogrenci ogrenci = new Ogrenci();

                        ogrenci.KullaniciNo = okuyucu["KullaniciNo"].ToString();
                        ogrenci.AdSoyad = okuyucu["AdSoyad"].ToString();
                        ogrenci.Sifre = okuyucu["Sifre"].ToString();
                        ogrenci.Bolum = okuyucu["Bolum"].ToString();
                        ogrenci.Sinif = Convert.ToInt32(okuyucu["Sinif"]);
                        ogrenci.DanismanNo = okuyucu["DanismanNo"].ToString();

                        return ogrenci;
                    }

                    if (okuyucu["KullaniciTuru"].ToString() == "Danışman")
                    {
                        Danisman danisman = new Danisman();

                        danisman.KullaniciNo = okuyucu["KullaniciNo"].ToString();
                        danisman.AdSoyad = okuyucu["AdSoyad"].ToString();
                        danisman.Sifre = okuyucu["Sifre"].ToString();

                        return danisman;
                    }
                }
            }

            return null;
        }
    }
}
