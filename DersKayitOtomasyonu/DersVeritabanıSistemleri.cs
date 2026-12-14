using DersKayitOtomasyonu.Siniflar;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DersKayitOtomasyonu
{
  public class DersVeritabanıSistemleri
    {
        public List<Ders> DersleriGetir()
        {
            List<Ders> dersler = new List<Ders>();

            VeritabaniBaglantisi vt = new VeritabaniBaglantisi();

            using (SqlConnection baglanti = vt.BaglantiGetir())
            {
                baglanti.Open();

                string sorgu = "SELECT * FROM Dersler";

                SqlCommand komut = new SqlCommand(sorgu, baglanti);

                SqlDataReader okuyucu = komut.ExecuteReader();

                while (okuyucu.Read())
                {
                    Ders ders = new Ders();

                    ders.DersKodu = okuyucu["DersKodu"].ToString();
                    ders.DersAdı = okuyucu["DersAdi"].ToString();
                    ders.Kredi = Convert.ToInt32(okuyucu["Kredi"]);
                    ders.AKTS = Convert.ToInt32(okuyucu["AKTS"]);
                    ders.Kontenjan = Convert.ToInt32(okuyucu["Kontenjan"]);
                    ders.ToplamKontenjan = Convert.ToInt32(okuyucu["ToplamKontenjan"]);
                    ders.DersTuru = okuyucu["DersTuru"].ToString();

                    ders.DersGunu = okuyucu["DersGunu"].ToString();
                    ders.BaslangicSaati = (TimeSpan)okuyucu["BaslangicSaati"];
                    ders.BitisSaati = (TimeSpan)okuyucu["BitisSaati"];

                    ders.OnKosulDersKodu = okuyucu["OnKosulDersKodu"] == DBNull.Value
                        ? null
                        : okuyucu["OnKosulDersKodu"].ToString();

                    dersler.Add(ders);
                }
            }

            return dersler;
        }

        public void DersEkle(Ders ders)
        {
            VeritabaniBaglantisi vt = new VeritabaniBaglantisi();

            using (SqlConnection baglanti = vt.BaglantiGetir())
            {
                baglanti.Open();

                string sorgu = @"INSERT INTO Dersler
        (DersKodu, DersAdi, Kredi, AKTS, Kontenjan,
         ToplamKontenjan, DersGunu, BaslangicSaati,
         BitisSaati, OnKosulDersKodu, DersTuru)
        VALUES
        (@kod, @ad, @kredi, @akts, @kontenjan,
         @toplamKontenjan, @gun, @baslangic,
         @bitis, @onKosul, @tur)";

                SqlCommand komut = new SqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@kod", ders.DersKodu);
                komut.Parameters.AddWithValue("@ad", ders.DersAdı);
                komut.Parameters.AddWithValue("@kredi", ders.Kredi);
                komut.Parameters.AddWithValue("@akts", ders.AKTS);
                komut.Parameters.AddWithValue("@kontenjan", ders.Kontenjan);
                komut.Parameters.AddWithValue("@toplamKontenjan", ders.ToplamKontenjan);
                komut.Parameters.AddWithValue("@gun", ders.DersGunu);
                komut.Parameters.AddWithValue("@baslangic", ders.BaslangicSaati);
                komut.Parameters.AddWithValue("@bitis", ders.BitisSaati);

                komut.Parameters.AddWithValue("@onKosul",
                    string.IsNullOrEmpty(ders.OnKosulDersKodu)
                    ? (object)DBNull.Value
                    : ders.OnKosulDersKodu);

                komut.Parameters.AddWithValue("@tur", ders.DersTuru);

                komut.ExecuteNonQuery();
            }
        }

        public void DersGuncelle(Ders ders)
        {
            VeritabaniBaglantisi vt = new VeritabaniBaglantisi();

            using (SqlConnection baglanti = vt.BaglantiGetir())
            {
                baglanti.Open();

                string sorgu = @"UPDATE Dersler SET
        DersAdi = @ad,
        Kredi = @kredi,
        AKTS = @akts,
        Kontenjan = @kontenjan,
        ToplamKontenjan = @toplamKontenjan,
        DersGunu = @gun,
        BaslangicSaati = @baslangic,
        BitisSaati = @bitis,
        OnKosulDersKodu = @onKosul,
        DersTuru = @tur
        WHERE DersKodu = @kod";

                SqlCommand komut = new SqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@kod", ders.DersKodu);
                komut.Parameters.AddWithValue("@ad", ders.DersAdı);
                komut.Parameters.AddWithValue("@kredi", ders.Kredi);
                komut.Parameters.AddWithValue("@akts", ders.AKTS);
                komut.Parameters.AddWithValue("@kontenjan", ders.Kontenjan);
                komut.Parameters.AddWithValue("@toplamKontenjan", ders.ToplamKontenjan);
                komut.Parameters.AddWithValue("@gun", ders.DersGunu);
                komut.Parameters.AddWithValue("@baslangic", ders.BaslangicSaati);
                komut.Parameters.AddWithValue("@bitis", ders.BitisSaati);

                komut.Parameters.AddWithValue("@onKosul",
                    string.IsNullOrEmpty(ders.OnKosulDersKodu)
                    ? (object)DBNull.Value
                    : ders.OnKosulDersKodu);

                komut.Parameters.AddWithValue("@tur", ders.DersTuru);

                komut.ExecuteNonQuery();
            }
        }

        public void KontenjanGuncelle(string dersKodu, int kontenjan)
        {
            VeritabaniBaglantisi vt = new VeritabaniBaglantisi();

            using (SqlConnection baglanti = vt.BaglantiGetir())
            {
                baglanti.Open();

                string sorgu = @"UPDATE Dersler
                         SET Kontenjan = @kontenjan
                         WHERE DersKodu = @kod";

                SqlCommand komut = new SqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@kontenjan", kontenjan);
                komut.Parameters.AddWithValue("@kod", dersKodu);

                komut.ExecuteNonQuery();
            }
        }

        public void DersSil(string dersKodu)
        {
            VeritabaniBaglantisi vt = new VeritabaniBaglantisi();

            using (SqlConnection baglanti = vt.BaglantiGetir())
            {
                baglanti.Open();

                string sorgu = "DELETE FROM Dersler WHERE DersKodu = @kod";

                SqlCommand komut = new SqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@kod", dersKodu);

                komut.ExecuteNonQuery();
            }
        }
    }
}
