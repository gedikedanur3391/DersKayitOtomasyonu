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
    public partial class frmAnaMenu : Form
    {
        public frmAnaMenu()
        {
            InitializeComponent();

        }

        private void btnOgrenciGiris_Click(object sender, EventArgs e)
        {
            frmOgrenciGiris ogrenciGiris = new frmOgrenciGiris();
            ogrenciGiris.Show();
            this.Hide();
        }

        private void btnDanismanGiris_Click(object sender, EventArgs e)
        {
            frmDanısmanGiris danismanGiris = new frmDanısmanGiris();
            danismanGiris.Show();
            this.Hide();
        }

        private void pnlUst_Paint(object sender, PaintEventArgs e)
        {

        }

        private void frmAnaMenu_Load(object sender, EventArgs e)
        {

        }
    }
}
