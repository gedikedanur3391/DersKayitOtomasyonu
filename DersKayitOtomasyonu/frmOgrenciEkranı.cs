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
using System.Drawing.Text;
namespace DersKayitOtomasyonu
{
    public partial class frmOgrenciEkranı : Form
    {
        private Ogrenci girisYapanOgrenci;
        private DersIslemleri dersIslemleri=new DersIslemleri();
        private DersKayitVeritabaniIslemleri kayitVT = new DersKayitVeritabaniIslemleri();
        private DersVeritabanıSistemleri dersVT = new DersVeritabanıSistemleri();
        public frmOgrenciEkranı()
        {
            InitializeComponent();
        }

        public frmOgrenciEkranı(Ogrenci ogrenci)
        {
            InitializeComponent();
            girisYapanOgrenci = ogrenci;

            lblOgrenciNo2.Text = girisYapanOgrenci.KullaniciNo;
            lblOgrenciAd2.Text = girisYapanOgrenci.AdSoyad;
            lblOgrenciBolum2.Text = girisYapanOgrenci.Bolum;
            lblOgrenciSinif2.Text = girisYapanOgrenci.Sinif.ToString();
            lblUstpnlOgrAd.Text = girisYapanOgrenci.AdSoyad;

            DersleriListele();
        }
        private void DersleriListele()
        {
            dgvDersler.DataSource = null;

            dgvDersler.DataSource = dersIslemleri.Dersler;
            dgvSecilenDersler.DataSource = null;


        }
        private void ToplamlarıGuncelle()
        {
            int toplamKredi = dersIslemleri.SecilenDersler.Sum(x => x.Kredi);
            int toplamAKTS = dersIslemleri.SecilenDersler.Sum(x => x.AKTS);

            lbltoplamkredi2.Text = toplamKredi.ToString();
            lblakts.Text = toplamAKTS.ToString();
        }
        private void OnayDurumunuGuncelle()
        {
            VeriDeposu.DersKayitlari = kayitVT.DersKayitlariniGetir();

            var kayitlar = VeriDeposu.DersKayitlari
                .Where(x => x.OgrenciNo == girisYapanOgrenci.KullaniciNo)
                .ToList();

            if (kayitlar.Count == 0)
            {
                lblOnayDurumu2.Text = "";
                lblDanismanNotu2.Text = "";
                return;
            }

            lblOnayDurumu2.Text = string.Join(", ",
                kayitlar.Select(x => x.OnayDurumu).Distinct());
            lblDanismanNotu2.Text = kayitlar.Select(x => x.DanismanNotu).FirstOrDefault(x => !string.IsNullOrWhiteSpace(x)) ?? "";
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnOgrenciCıkıs_Click(object sender, EventArgs e)
        {
            frmAnaMenu anaMenu = new frmAnaMenu();
            anaMenu.Show();
            this.Hide();
        }

        private void frmOgrenciEkranı_Load(object sender, EventArgs e)
        {

        }

        private void btnDersEkle_Click(object sender, EventArgs e)
        {
            if (VeriDeposu.DersKayitlari.Any(x =>
    x.OgrenciNo == girisYapanOgrenci.KullaniciNo &&
    x.OnayDurumu != "Reddedildi"))
            {
                MessageBox.Show("Ders kayıtlarınız danışman tarafından değerlendirilmiş veya onay bekliyor. Yeni ders ekleyemezsiniz.");
                return;
            }

            if (dgvDersler.CurrentRow == null)
            {
                MessageBox.Show("Lütfen bir ders seçiniz.");
                return;
            }

            Ders secilenDers = dgvDersler.CurrentRow.DataBoundItem as Ders;
            if (dersIslemleri.DersZatenSecilmisMi(secilenDers))
            {
                MessageBox.Show("Bu ders zaten seçilmiş.");
                return;
            }
            if(dersIslemleri.DersGecilmisMi(secilenDers, girisYapanOgrenci))
            {
                MessageBox.Show("Bu dersi daha önce aldınız.");
                return;
            }
            if(!dersIslemleri.OnKosulSaglanıyorMu(secilenDers, girisYapanOgrenci))
            {
                lblonkosul2.Text = "Bu dersi alabilmek için önce"  + secilenDers.OnKosulDersKodu +  "dersini geçmelisiniz.";
                return;
            }
            if (dersIslemleri.DersCakisiyorMu(secilenDers))
            {
                MessageBox.Show("Bu ders seçtiğiniz başka bir dersle çakışıyor.");
                return;
            }
            bool eklendi = dersIslemleri.DersEkle(secilenDers);

            if (eklendi)
            {
                dgvSecilenDersler.DataSource = null;
                dgvSecilenDersler.DataSource = dersIslemleri.SecilenDersler;

                dgvDersler.DataSource = null;
                dgvDersler.DataSource = dersIslemleri.Dersler;

                ToplamlarıGuncelle();

                MessageBox.Show("Ders başarıyla eklendi.");
            }

            else
            {
                MessageBox.Show("Bu dersin kontenjanı dolmuştur.");
            }
        }

        private void btnDersCıkar_Click(object sender, EventArgs e)
        {
            if(dgvSecilenDersler.CurrentRow == null)
            {
                MessageBox.Show("Lütfen çıkarmak istediğiniz derssi seçiniz");
                return;
            }
            Ders secilenDers = dgvSecilenDersler.CurrentRow.DataBoundItem as Ders;
            dersIslemleri.DersCikar(secilenDers);
            
            dgvSecilenDersler.DataSource = null;
            dgvSecilenDersler.DataSource = dersIslemleri.SecilenDersler;

            dgvDersler.DataSource = null;
            dgvDersler.DataSource = dersIslemleri.Dersler;

            ToplamlarıGuncelle();

            MessageBox.Show("Ders başarıyla çıkarıldı.");

        }

        private void btnDanısmanaGönder_Click(object sender, EventArgs e)
        {

            if(dersIslemleri.SecilenDersler.Count == 0)
            {
                MessageBox.Show("Danışmana göndermek için önce ders seçiniz.");
                return;
            }

            if (VeriDeposu.DersKayitlari.Any(x =>
    x.OgrenciNo == girisYapanOgrenci.KullaniciNo &&
    x.OnayDurumu != "Reddedildi"))
            {
                MessageBox.Show("Ders kayıtlarınız zaten danışmana gönderilmiş.");
                return;
            }

            foreach (Ders ders in dersIslemleri.SecilenDersler)
            {
                DersKaydi kayit = new DersKaydi();

                kayit.OgrenciNo = girisYapanOgrenci.KullaniciNo;
                kayit.OgrenciAdi = girisYapanOgrenci.AdSoyad;


                kayit.DersKodu = ders.DersKodu;
                kayit.DersAdi = ders.DersAdı;
                kayit.DersGunu = ders.DersGunu;
                kayit.DersSaati = ders.BaslangicSaati.ToString(@"hh\:mm") + "-" + ders.BitisSaati.ToString(@"hh\:mm");

                kayit.OnayDurumu = "Onay Bekliyor";

                kayitVT.DersKaydiEkle(kayit);
                dersVT.KontenjanGuncelle(ders.DersKodu, ders.Kontenjan);
                VeriDeposu.DersKayitlari.Add(kayit);
            }
            MessageBox.Show("Dersler danışman onayına gönderildi.");
            OnayDurumunuGuncelle();
               
        }

        private void pnlKrediBilgi_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnDersAra_Click(object sender, EventArgs e)
        {
            string aranan = txtDersAra.Text.Trim().ToLower();

            var sonuc = dersIslemleri.Dersler.Where(x =>
                x.DersKodu.ToLower().Contains(aranan) ||
                x.DersAdı.ToLower().Contains(aranan)
            ).ToList();

            dgvDersler.DataSource = null;
            dgvDersler.DataSource = sonuc;
        }

        private void txtDersAra_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDersAra.Text))
            {
                dgvDersler.DataSource = null;
                dgvDersler.DataSource = dersIslemleri.Dersler;
            }
        }

        private void frmOgrenciEkranı_Activated(object sender, EventArgs e)
        {
            OnayDurumunuGuncelle();
        }
    }
}
