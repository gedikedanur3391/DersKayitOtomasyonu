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
    public partial class frmDersYonetimi : Form
    {
        public frmDersYonetimi()
        {
            InitializeComponent();
            DersleriListele();
            OnKosulDersleriniDoldur();

        }
        private DersIslemleri dersIslemleri = new DersIslemleri();
        private DersVeritabanıSistemleri dersVT = new DersVeritabanıSistemleri();

        private void DersleriListele()
        {
            dgvDersList.DataSource = null;
            dgvDersList.DataSource = dersIslemleri.Dersler;

            ToplamBilgileriGuncelle();
        }

        private void OnKosulDersleriniDoldur()
        {
            cmbOnKosulDers.Items.Clear();

            cmbOnKosulDers.Items.Add("Yok");

            foreach (Ders ders in dersIslemleri.Dersler)
            {
                cmbOnKosulDers.Items.Add(ders.DersAdı);
            }

            cmbOnKosulDers.SelectedIndex = 0;
        }
        private void ToplamBilgileriGuncelle()
        {

            lblToplamDersSayı.Text = dersIslemleri.Dersler.Count.ToString();

            lblToplamKontenjanSayı.Text = dersIslemleri.Dersler.Sum(x => x.ToplamKontenjan).ToString();

            lblKalanKontenjanSayı.Text = dersIslemleri.Dersler.Sum(x => x.Kontenjan).ToString();
        }
        
        private void grpDersBilgileri_Enter(object sender, EventArgs e)
        {

        }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            frmDanısmanEkranı danısmanEkranı = new frmDanısmanEkranı();
            danısmanEkranı.Show();
            this.Hide();
        }

        private void frmDersYonetimi_Load(object sender, EventArgs e)
        {

        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDersKodu.Text) ||
    string.IsNullOrWhiteSpace(txtDersAdı.Text) ||
    string.IsNullOrWhiteSpace(cmbDersGunu.Text) ||
    string.IsNullOrWhiteSpace(cmbDersSaati.Text) ||
    string.IsNullOrWhiteSpace(cmbDersTuru.Text) ||
    string.IsNullOrWhiteSpace(cmbOnKosulDers.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.");
                return;
            }

            if (dersIslemleri.Dersler.Any(x =>
    x.DersKodu == txtDersKodu.Text.Trim()))
            {
                MessageBox.Show("Bu ders koduyla kayıtlı bir ders zaten var.");
                return;
            }

            Ders yeniDers = new Ders();

            yeniDers.DersKodu = txtDersKodu.Text;
            yeniDers.DersAdı = txtDersAdı.Text;
            yeniDers.Kredi = (int)nudKredi.Value;
            yeniDers.AKTS = (int)nudAKTS.Value;
            yeniDers.Kontenjan = (int)nudKontenjan.Value;
            yeniDers.ToplamKontenjan = (int)nudKontenjan.Value;
            yeniDers.OnKosulDersKodu = cmbOnKosulDers.Text;
            yeniDers.DersTuru = cmbDersTuru.Text;
            yeniDers.DersGunu = cmbDersGunu.Text;

            string[] saatler = cmbDersSaati.Text.Split('-');

            yeniDers.BaslangicSaati = TimeSpan.Parse(saatler[0].Trim());
            yeniDers.BitisSaati = TimeSpan.Parse(saatler[1].Trim());

            if (cmbOnKosulDers.Text == "Yok")
            {
                yeniDers.OnKosulDersKodu = null;
            }
            else
            {
                Ders onKosulDersi = dersIslemleri.Dersler
                    .FirstOrDefault(x => x.DersAdı == cmbOnKosulDers.Text);

                yeniDers.OnKosulDersKodu = onKosulDersi.DersKodu;
            }

            dersVT.DersEkle(yeniDers);
            dersIslemleri.Dersler.Add(yeniDers);
            DersleriListele();

            MessageBox.Show("Ders başarıyla eklendi.");
        }

        private void dgvDersList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            Ders secilenDers = dgvDersList.Rows[e.RowIndex].DataBoundItem as Ders;

            txtDersKodu.Text = secilenDers.DersKodu;
            txtDersAdı.Text = secilenDers.DersAdı;

            nudKredi.Value = secilenDers.Kredi;
            nudAKTS.Value = secilenDers.AKTS;
            nudKontenjan.Value = secilenDers.Kontenjan;

            cmbDersGunu.Text = secilenDers.DersGunu;
            cmbDersTuru.Text = secilenDers.DersTuru;

            cmbDersSaati.Text =
                secilenDers.BaslangicSaati.ToString(@"hh\:mm") + " - " +
                secilenDers.BitisSaati.ToString(@"hh\:mm");

            if (string.IsNullOrEmpty(secilenDers.OnKosulDersKodu))
            {
                cmbOnKosulDers.Text = "Yok";
            }
            else
            {
                Ders onKosulDersi = dersIslemleri.Dersler
                    .FirstOrDefault(x => x.DersKodu == secilenDers.OnKosulDersKodu);

                if (onKosulDersi != null)
                {
                    cmbOnKosulDers.Text = onKosulDersi.DersAdı;
                }
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvDersList.CurrentRow == null)
            {
                MessageBox.Show("Lütfen güncellenecek bir ders seçin.");
                return;
            }

            Ders secilenDers = dgvDersList.CurrentRow.DataBoundItem as Ders;

            secilenDers.DersKodu = txtDersKodu.Text;
            secilenDers.DersAdı = txtDersAdı.Text;
            secilenDers.Kredi = (int)nudKredi.Value;
            secilenDers.AKTS = (int)nudAKTS.Value;
            secilenDers.Kontenjan = (int)nudKontenjan.Value;
            secilenDers.ToplamKontenjan = (int)nudKontenjan.Value;

            secilenDers.DersGunu = cmbDersGunu.Text;
            secilenDers.DersTuru = cmbDersTuru.Text;
           
            string[] saatler = cmbDersSaati.Text.Split('-');

            secilenDers.BaslangicSaati = TimeSpan.ParseExact(
     saatler[0].Trim(), @"hh\:mm", null);

            secilenDers.BitisSaati = TimeSpan.ParseExact(
                saatler[1].Trim(), @"hh\:mm", null);

            if (cmbOnKosulDers.Text == "Yok")
            {
                secilenDers.OnKosulDersKodu = null;
            }
            else
            {
                Ders onKosulDersi = dersIslemleri.Dersler
                    .FirstOrDefault(x => x.DersAdı == cmbOnKosulDers.Text);

                secilenDers.OnKosulDersKodu = onKosulDersi.DersKodu;
            }

            dersVT.DersGuncelle(secilenDers);
            DersleriListele();
            MessageBox.Show("Ders başarıyla güncellendi.");
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvDersList.CurrentRow == null)
            {
                MessageBox.Show("Lütfen silinecek bir ders seçin.");
                return;
            }
            Ders silinecekDers = dgvDersList.CurrentRow.DataBoundItem as Ders;
            dersIslemleri.Dersler.Remove(silinecekDers);

            dersVT.DersSil(silinecekDers.DersKodu);
            DersleriListele();
            MessageBox.Show("Ders başarıyla silindi.");
        }
    }
}
