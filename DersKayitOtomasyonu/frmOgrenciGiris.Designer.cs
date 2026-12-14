namespace DersKayitOtomasyonu
{
    partial class frmOgrenciGiris
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlOgrenciGirisUst = new System.Windows.Forms.Panel();
            this.picOgrenciGirisEkranı = new System.Windows.Forms.PictureBox();
            this.lblOgrenciGiris = new System.Windows.Forms.Label();
            this.lblogrencinumara = new System.Windows.Forms.Label();
            this.textOgrenciNo = new System.Windows.Forms.TextBox();
            this.lblogrencisifre = new System.Windows.Forms.Label();
            this.textOgrenciSifre = new System.Windows.Forms.TextBox();
            this.btnGirisOgrenci = new System.Windows.Forms.Button();
            this.btnogrencianamenu = new System.Windows.Forms.Button();
            this.pnlOgrenciGirisUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picOgrenciGirisEkranı)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlOgrenciGirisUst
            // 
            this.pnlOgrenciGirisUst.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(54)))), ((int)(((byte)(106)))));
            this.pnlOgrenciGirisUst.Controls.Add(this.picOgrenciGirisEkranı);
            this.pnlOgrenciGirisUst.Controls.Add(this.lblOgrenciGiris);
            this.pnlOgrenciGirisUst.Location = new System.Drawing.Point(0, 0);
            this.pnlOgrenciGirisUst.Name = "pnlOgrenciGirisUst";
            this.pnlOgrenciGirisUst.Size = new System.Drawing.Size(1000, 85);
            this.pnlOgrenciGirisUst.TabIndex = 0;
            // 
            // picOgrenciGirisEkranı
            // 
            this.picOgrenciGirisEkranı.Image = global::DersKayitOtomasyonu.Properties.Resources.öğrenci;
            this.picOgrenciGirisEkranı.Location = new System.Drawing.Point(3, 12);
            this.picOgrenciGirisEkranı.Name = "picOgrenciGirisEkranı";
            this.picOgrenciGirisEkranı.Size = new System.Drawing.Size(114, 57);
            this.picOgrenciGirisEkranı.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picOgrenciGirisEkranı.TabIndex = 1;
            this.picOgrenciGirisEkranı.TabStop = false;
            // 
            // lblOgrenciGiris
            // 
            this.lblOgrenciGiris.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblOgrenciGiris.ForeColor = System.Drawing.Color.White;
            this.lblOgrenciGiris.Location = new System.Drawing.Point(110, 19);
            this.lblOgrenciGiris.Name = "lblOgrenciGiris";
            this.lblOgrenciGiris.Size = new System.Drawing.Size(500, 55);
            this.lblOgrenciGiris.TabIndex = 0;
            this.lblOgrenciGiris.Text = "ÖĞRENCİ GİRİŞİ";
            // 
            // lblogrencinumara
            // 
            this.lblogrencinumara.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblogrencinumara.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(53)))), ((int)(((byte)(74)))));
            this.lblogrencinumara.Location = new System.Drawing.Point(300, 189);
            this.lblogrencinumara.Name = "lblogrencinumara";
            this.lblogrencinumara.Size = new System.Drawing.Size(380, 37);
            this.lblogrencinumara.TabIndex = 1;
            this.lblogrencinumara.Text = "Öğrenci Numarası";
            // 
            // textOgrenciNo
            // 
            this.textOgrenciNo.Location = new System.Drawing.Point(300, 243);
            this.textOgrenciNo.Name = "textOgrenciNo";
            this.textOgrenciNo.Size = new System.Drawing.Size(380, 22);
            this.textOgrenciNo.TabIndex = 2;
            // 
            // lblogrencisifre
            // 
            this.lblogrencisifre.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblogrencisifre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(53)))), ((int)(((byte)(74)))));
            this.lblogrencisifre.Location = new System.Drawing.Point(300, 298);
            this.lblogrencisifre.Name = "lblogrencisifre";
            this.lblogrencisifre.Size = new System.Drawing.Size(100, 37);
            this.lblogrencisifre.TabIndex = 3;
            this.lblogrencisifre.Text = "Şifre";
            // 
            // textOgrenciSifre
            // 
            this.textOgrenciSifre.Location = new System.Drawing.Point(300, 350);
            this.textOgrenciSifre.Name = "textOgrenciSifre";
            this.textOgrenciSifre.Size = new System.Drawing.Size(380, 22);
            this.textOgrenciSifre.TabIndex = 4;
            this.textOgrenciSifre.UseSystemPasswordChar = true;
            // 
            // btnGirisOgrenci
            // 
            this.btnGirisOgrenci.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(54)))), ((int)(((byte)(106)))));
            this.btnGirisOgrenci.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGirisOgrenci.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGirisOgrenci.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGirisOgrenci.ForeColor = System.Drawing.Color.White;
            this.btnGirisOgrenci.Location = new System.Drawing.Point(318, 421);
            this.btnGirisOgrenci.Name = "btnGirisOgrenci";
            this.btnGirisOgrenci.Size = new System.Drawing.Size(338, 45);
            this.btnGirisOgrenci.TabIndex = 5;
            this.btnGirisOgrenci.Text = "GİRİŞ YAP";
            this.btnGirisOgrenci.UseVisualStyleBackColor = false;
            this.btnGirisOgrenci.Click += new System.EventHandler(this.btnGirisOgrenci_Click);
            // 
            // btnogrencianamenu
            // 
            this.btnogrencianamenu.BackColor = System.Drawing.SystemColors.Control;
            this.btnogrencianamenu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnogrencianamenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnogrencianamenu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(54)))), ((int)(((byte)(106)))));
            this.btnogrencianamenu.Location = new System.Drawing.Point(318, 482);
            this.btnogrencianamenu.Name = "btnogrencianamenu";
            this.btnogrencianamenu.Size = new System.Drawing.Size(338, 40);
            this.btnogrencianamenu.TabIndex = 6;
            this.btnogrencianamenu.Text = "Ana Menüye Dön";
            this.btnogrencianamenu.UseVisualStyleBackColor = false;
            this.btnogrencianamenu.Click += new System.EventHandler(this.btnogrencianamenu_Click);
            // 
            // frmOgrenciGiris
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(982, 603);
            this.Controls.Add(this.btnogrencianamenu);
            this.Controls.Add(this.btnGirisOgrenci);
            this.Controls.Add(this.textOgrenciSifre);
            this.Controls.Add(this.lblogrencisifre);
            this.Controls.Add(this.textOgrenciNo);
            this.Controls.Add(this.lblogrencinumara);
            this.Controls.Add(this.pnlOgrenciGirisUst);
            this.Name = "frmOgrenciGiris";
            this.Text = "ÖĞRENCİ GİRİŞ EKRANI";
            this.pnlOgrenciGirisUst.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picOgrenciGirisEkranı)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlOgrenciGirisUst;
        private System.Windows.Forms.Label lblOgrenciGiris;
        private System.Windows.Forms.PictureBox picOgrenciGirisEkranı;
        private System.Windows.Forms.Label lblogrencinumara;
        private System.Windows.Forms.TextBox textOgrenciNo;
        private System.Windows.Forms.Label lblogrencisifre;
        private System.Windows.Forms.TextBox textOgrenciSifre;
        private System.Windows.Forms.Button btnGirisOgrenci;
        private System.Windows.Forms.Button btnogrencianamenu;
    }
}