using DersKayitOtomasyonu.Siniflar;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DersKayitOtomasyonu
{
    public partial class frmOgrenciGiris : Form
    {
        public frmOgrenciGiris()
        {
            InitializeComponent();
        }

        private KullaniciVeritabaniIslemleri kullaniciVT = new KullaniciVeritabaniIslemleri();

        private void btnogrencianamenu_Click(object sender, EventArgs e)
        {
            frmAnaMenu anaMenu = new frmAnaMenu();
            anaMenu.Show();
            this.Hide();
        }

        private void btnGirisOgrenci_Click(object sender, EventArgs e)
        {
            string ogrenciNo = textOgrenciNo.Text;
            string sifre = textOgrenciSifre.Text;

            Kullanici kullanici = kullaniciVT.KullaniciGetir(ogrenciNo, sifre);

            if (kullanici == null)
            {
                MessageBox.Show("Öğrenci numarası veya şifre yanlış.");
                return;
            }

            if (kullanici.KullaniciTuru() != "Öğrenci")
            {
                MessageBox.Show("Bu ekrana giriş yetkiniz yok.");
                return;
            }

            Ogrenci ogrenci = (Ogrenci)kullanici;

            if (ogrenci.KullaniciNo == "2021001")
            {
                ogrenci.GecilenDersler.Add("YBS201");
            }

            frmOgrenciEkranı ogrenciEkranı = new frmOgrenciEkranı(ogrenci);
            ogrenciEkranı.Show();
            this.Hide();
        }
    }
}
