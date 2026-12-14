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
    public partial class frmDanısmanEkranı : Form
    {
        private Danisman girisYapanDanisman;
        private DersKayitVeritabaniIslemleri kayitVT = new DersKayitVeritabaniIslemleri();
        private DersVeritabanıSistemleri dersVT = new DersVeritabanıSistemleri();
        public frmDanısmanEkranı()
        {
            InitializeComponent();
            DersKayitlariniListele();
        }

        private void DersKayitlariniListele()
        {
            var liste = VeriDeposu.DersKayitlari
    .Where(x => x.DanismanNo == girisYapanDanisman.KullaniciNo)
    .GroupBy(x => x.OgrenciNo).Select(grup => new
            {
                OgrenciNo = grup.Key,
                OgrenciAdi = grup.First().OgrenciAdi,
                SecilenDersler = string.Join(",", grup.Select(x => x.DersAdi)),

                OnayDurumu = grup.First().OnayDurumu
            }).ToList();
            dgvOgrenciDerskayıt.DataSource = null;
            dgvOgrenciDerskayıt.DataSource = liste;
        }
        public frmDanısmanEkranı(Danisman danisman)
        {
            InitializeComponent();
            girisYapanDanisman = danisman;
            lblDanısmanAdUstpnl.Text = girisYapanDanisman.AdSoyad;

            DersKayitlariniListele();
        }
        private void lblDanısmanUstpnl_Click(object sender, EventArgs e)
        {

        }

        private void btnDersYonetimeGec_Click(object sender, EventArgs e)
        {
            frmDersYonetimi dersYonetimi = new frmDersYonetimi();
            dersYonetimi.Show();
            this.Hide();
        }

        private void btnCıkısYap2_Click(object sender, EventArgs e)
        {
            frmAnaMenu anaMenu = new frmAnaMenu();
            anaMenu.Show();
            this.Hide();
        }

        private void frmDanısmanEkranı_Load(object sender, EventArgs e)
        {

        }

        private void btnOnayla_Click(object sender, EventArgs e)
        {
            if (dgvOgrenciDerskayıt.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir öğrenci seçiniz.");
                return;
            }

            string ogrenciNo = dgvOgrenciDerskayıt.SelectedRows[0]
                               .Cells["OgrenciNo"].Value.ToString();

            foreach (var kayit in VeriDeposu.DersKayitlari)
            {
                if (kayit.OgrenciNo == ogrenciNo)
                {
                    kayit.OnayDurumu = "Onaylandı";
                    kayitVT.DersKaydiGuncelle(kayit);
                }
            }

            DersKayitlariniListele();
            lblDetayDurum2.Text = "Onaylandı";

            MessageBox.Show("Öğrencinin dersleri onaylandı.");
        }

        private void btnReddet_Click(object sender, EventArgs e)
        {
            if (dgvOgrenciDerskayıt.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir öğrenci seçiniz.");
                return;
            }

            string ogrenciNo = dgvOgrenciDerskayıt.SelectedRows[0]
                               .Cells["OgrenciNo"].Value.ToString();

            foreach (var kayit in VeriDeposu.DersKayitlari)
            {
                if (kayit.OgrenciNo == ogrenciNo)
                {
                    kayit.OnayDurumu = "Reddedildi";
                    kayit.DanismanNotu = richtxtDanismanNotu.Text;

                    kayitVT.DersKaydiGuncelle(kayit);
                }
            }

            foreach (var kayit in VeriDeposu.DersKayitlari
         .Where(x => x.OgrenciNo == ogrenciNo).ToList())
            {
                Ders ders = VeriDeposu.Dersler
                    .FirstOrDefault(x => x.DersKodu == kayit.DersKodu);

                if (ders != null)
                {
                    ders.Kontenjan++;
                    dersVT.KontenjanGuncelle(ders.DersKodu, ders.Kontenjan);
                }
            }
            kayitVT.OgrencininDersKayitlariniSil(ogrenciNo);
            VeriDeposu.DersKayitlari.RemoveAll(x => x.OgrenciNo == ogrenciNo);
            
            DersKayitlariniListele();
            lblDetayDurum2.Text = "Reddedildi";

            MessageBox.Show("Öğrencinin dersleri reddedildi.");
        }

        private void btnDanısmanEkranıara_Click(object sender, EventArgs e)
        {
            var liste = VeriDeposu.DersKayitlari
    .Where(x => x.DanismanNo == girisYapanDanisman.KullaniciNo)
    .AsEnumerable();


            if (comboBoxOgrenci.Text != "Tüm Öğrenciler")
            {
                liste = liste.Where(x => x.OgrenciAdi == comboBoxOgrenci.Text);
            }

            
            if (comboBoxDurum.Text != "Tüm Durumlar")
            {
                liste = liste.Where(x => x.OnayDurumu == comboBoxDurum.Text);
            }

           
            var sonuc = liste
                .GroupBy(x => x.OgrenciNo)
                .Select(grup => new
                {
                    OgrenciNo = grup.Key,
                    OgrenciAdi = grup.First().OgrenciAdi,
                    SecilenDersler = string.Join(", ", grup.Select(x => x.DersAdi)),
                    OnayDurumu = grup.First().OnayDurumu
                }).ToList();

            dgvOgrenciDerskayıt.DataSource = null;
            dgvOgrenciDerskayıt.DataSource = sonuc;
        }

        private void dgvOgrenciDerskayıt_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            string ogrenciNo = dgvOgrenciDerskayıt.Rows[e.RowIndex]
                               .Cells["OgrenciNo"].Value.ToString();

            var kayitlar = VeriDeposu.DersKayitlari
                .Where(x => x.OgrenciNo == ogrenciNo)
                .ToList();

            lblDetayOgrenciNo2.Text = ogrenciNo;

            lblDetayOgrenciAd2.Text = kayitlar[0].OgrenciAdi;

            lblDetaySecilenDersler2.Text = string.Join(", ",
                kayitlar.Select(x => x.DersAdi));

            lblDetayDurum2.Text = kayitlar[0].OnayDurumu;
        }
    }
}
