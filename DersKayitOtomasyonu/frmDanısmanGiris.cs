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
    public partial class frmDanısmanGiris : Form
    {
        public frmDanısmanGiris()
        {
            InitializeComponent();
        }

        private KullaniciVeritabaniIslemleri kullaniciVT = new KullaniciVeritabaniIslemleri();

        private void FrmDanısmanGiris_Load(object sender, EventArgs e)
        {

        }

        private void frmDanısmanGiris_Load_1(object sender, EventArgs e)
        {

        }

        private void btnDanısmanAnamenu_Click(object sender, EventArgs e)
        {
            frmAnaMenu anaMenu = new frmAnaMenu();
            anaMenu.Show();
            this.Hide();
        }

        private void btnDanısmanGiris_Click(object sender, EventArgs e)
        {
            string danismanNo = textdanısmanno.Text;

            string sifre = textdanısmansifre.Text;

            Kullanici kullanici = kullaniciVT.KullaniciGetir(danismanNo, sifre);

            if (kullanici == null)

            {

                MessageBox.Show("Danışman numarası veya şifre yanlış.");

                return;

            }

            if (kullanici.KullaniciTuru() != "Danışman")

            {

                MessageBox.Show("Bu ekrana giriş yetkiniz yok.");

                return;

            }

            Danisman danisman = (Danisman)kullanici;

            frmDanısmanEkranı danismanEkranı = new frmDanısmanEkranı(danisman);

            danismanEkranı.Show();

            this.Hide();

        }
    }
}
