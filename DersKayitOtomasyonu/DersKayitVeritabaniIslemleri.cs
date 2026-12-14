using DersKayitOtomasyonu.Siniflar;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DersKayitOtomasyonu
{
    internal class DersKayitVeritabaniIslemleri
    {
        public void DersKaydiEkle(DersKaydi kayit)
        {
            VeritabaniBaglantisi vt = new VeritabaniBaglantisi();

            using (SqlConnection baglanti = vt.BaglantiGetir())
            {
                baglanti.Open();

                string sorgu = @"INSERT INTO DersKayitlari
        (OgrenciNo, DersKodu, OnayDurumu, DanismanNotu)
        VALUES
        (@ogrenciNo, @dersKodu, @onayDurumu, @danismanNotu)";

                SqlCommand komut = new SqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@ogrenciNo", kayit.OgrenciNo);
                komut.Parameters.AddWithValue("@dersKodu", kayit.DersKodu);
                komut.Parameters.AddWithValue("@onayDurumu", kayit.OnayDurumu);

                komut.Parameters.AddWithValue("@danismanNotu",
                    string.IsNullOrWhiteSpace(kayit.DanismanNotu)
                    ? (object)DBNull.Value
                    : kayit.DanismanNotu);

                komut.ExecuteNonQuery();
            }
        }

        public List<DersKaydi> DersKayitlariniGetir()
        {
            List<DersKaydi> kayitlar = new List<DersKaydi>();

            VeritabaniBaglantisi vt = new VeritabaniBaglantisi();

            using (SqlConnection baglanti = vt.BaglantiGetir())
            {
                baglanti.Open();

                string sorgu = @"
        SELECT
            dk.OgrenciNo,
            k.AdSoyad AS OgrenciAdi,
            o.DanismanNo,
            dk.DersKodu,
            d.DersAdi AS DersAdi,
            d.DersGunu,
            CONVERT(varchar(5), d.BaslangicSaati, 108) + '-' +
            CONVERT(varchar(5), d.BitisSaati, 108) AS DersSaati,
            dk.OnayDurumu,
            dk.DanismanNotu
        FROM DersKayitlari dk
        INNER JOIN Ogrenciler o ON dk.OgrenciNo = o.KullaniciNo
        INNER JOIN Kullanicilar k ON o.KullaniciNo = k.KullaniciNo
        INNER JOIN Dersler d ON dk.DersKodu = d.DersKodu";

                SqlCommand komut = new SqlCommand(sorgu, baglanti);

                SqlDataReader okuyucu = komut.ExecuteReader();

                while (okuyucu.Read())
                {
                    DersKaydi kayit = new DersKaydi();

                    kayit.OgrenciNo = okuyucu["OgrenciNo"].ToString();
                    kayit.OgrenciAdi = okuyucu["OgrenciAdi"].ToString();
                    kayit.DanismanNo = okuyucu["DanismanNo"].ToString();
                    kayit.DersKodu = okuyucu["DersKodu"].ToString();
                    kayit.DersAdi = okuyucu["DersAdi"].ToString();
                    kayit.DersGunu = okuyucu["DersGunu"].ToString();
                    kayit.DersSaati = okuyucu["DersSaati"].ToString();
                    kayit.OnayDurumu = okuyucu["OnayDurumu"].ToString();

                    kayit.DanismanNotu = okuyucu["DanismanNotu"] == DBNull.Value
                        ? ""
                        : okuyucu["DanismanNotu"].ToString();

                    kayitlar.Add(kayit);
                }
            }

            return kayitlar;
        }

        public void DersKaydiGuncelle(DersKaydi kayit)
        {
            VeritabaniBaglantisi vt = new VeritabaniBaglantisi();

            using (SqlConnection baglanti = vt.BaglantiGetir())
            {
                baglanti.Open();

                string sorgu = @"
        UPDATE DersKayitlari
        SET OnayDurumu = @onayDurumu,
            DanismanNotu = @danismanNotu
        WHERE OgrenciNo = @ogrenciNo
        AND DersKodu = @dersKodu";

                SqlCommand komut = new SqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@onayDurumu", kayit.OnayDurumu);
                komut.Parameters.AddWithValue("@danismanNotu",
                    string.IsNullOrWhiteSpace(kayit.DanismanNotu)
                    ? (object)DBNull.Value
                    : kayit.DanismanNotu);
                komut.Parameters.AddWithValue("@ogrenciNo", kayit.OgrenciNo);
                komut.Parameters.AddWithValue("@dersKodu", kayit.DersKodu);

                komut.ExecuteNonQuery();
            }
        }

        public void OgrencininDersKayitlariniSil(string ogrenciNo)
        {
            VeritabaniBaglantisi vt = new VeritabaniBaglantisi();

            using (SqlConnection baglanti = vt.BaglantiGetir())
            {
                baglanti.Open();

                string sorgu = "DELETE FROM DersKayitlari WHERE OgrenciNo = @ogrenciNo";

                SqlCommand komut = new SqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@ogrenciNo", ogrenciNo);

                komut.ExecuteNonQuery();
            }
        }
    }
}
