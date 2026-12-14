namespace DersKayitOtomasyonu
{
    partial class frmAnaMenu
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlUst = new System.Windows.Forms.Panel();
            this.lblAltBaslik = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.pnlOgrenci = new System.Windows.Forms.Panel();
            this.btnOgrenciGiris = new System.Windows.Forms.Button();
            this.lblOgrenciAciklama = new System.Windows.Forms.Label();
            this.picOgrenci = new System.Windows.Forms.PictureBox();
            this.lblOgrenciBaslik = new System.Windows.Forms.Label();
            this.pnlDanisman = new System.Windows.Forms.Panel();
            this.btnDanismanGiris = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.picDanisman = new System.Windows.Forms.PictureBox();
            this.lblDanismanBaslik = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblProjeAdi = new System.Windows.Forms.Label();
            this.pnlUst.SuspendLayout();
            this.pnlOgrenci.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picOgrenci)).BeginInit();
            this.pnlDanisman.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picDanisman)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlUst
            // 
            this.pnlUst.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(54)))), ((int)(((byte)(106)))));
            this.pnlUst.Controls.Add(this.lblAltBaslik);
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new System.Drawing.Size(981, 135);
            this.pnlUst.TabIndex = 0;
            this.pnlUst.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlUst_Paint);
            // 
            // lblAltBaslik
            // 
            this.lblAltBaslik.AutoSize = true;
            this.lblAltBaslik.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAltBaslik.ForeColor = System.Drawing.Color.White;
            this.lblAltBaslik.Location = new System.Drawing.Point(293, 92);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Size = new System.Drawing.Size(372, 29);
            this.lblAltBaslik.TabIndex = 1;
            this.lblAltBaslik.Text = "Üniversite Akademik Bilgi Sistemi";
            // 
            // lblBaslik
            // 
            this.lblBaslik.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(209, 23);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(640, 45);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "DERS KAYIT OTOMASYONU";
            // 
            // pnlOgrenci
            // 
            this.pnlOgrenci.BackColor = System.Drawing.Color.White;
            this.pnlOgrenci.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOgrenci.Controls.Add(this.btnOgrenciGiris);
            this.pnlOgrenci.Controls.Add(this.lblOgrenciAciklama);
            this.pnlOgrenci.Controls.Add(this.picOgrenci);
            this.pnlOgrenci.Controls.Add(this.lblOgrenciBaslik);
            this.pnlOgrenci.Location = new System.Drawing.Point(80, 180);
            this.pnlOgrenci.Name = "pnlOgrenci";
            this.pnlOgrenci.Size = new System.Drawing.Size(390, 280);
            this.pnlOgrenci.TabIndex = 1;
            // 
            // btnOgrenciGiris
            // 
            this.btnOgrenciGiris.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(99)))), ((int)(((byte)(181)))));
            this.btnOgrenciGiris.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOgrenciGiris.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnOgrenciGiris.ForeColor = System.Drawing.Color.White;
            this.btnOgrenciGiris.Location = new System.Drawing.Point(37, 179);
            this.btnOgrenciGiris.Name = "btnOgrenciGiris";
            this.btnOgrenciGiris.Size = new System.Drawing.Size(300, 45);
            this.btnOgrenciGiris.TabIndex = 3;
            this.btnOgrenciGiris.Text = "GİRİŞ YAP";
            this.btnOgrenciGiris.UseVisualStyleBackColor = false;
            this.btnOgrenciGiris.Click += new System.EventHandler(this.btnOgrenciGiris_Click);
            // 
            // lblOgrenciAciklama
            // 
            this.lblOgrenciAciklama.AutoSize = true;
            this.lblOgrenciAciklama.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(85)))), ((int)(((byte)(85)))));
            this.lblOgrenciAciklama.Location = new System.Drawing.Point(48, 137);
            this.lblOgrenciAciklama.Name = "lblOgrenciAciklama";
            this.lblOgrenciAciklama.Size = new System.Drawing.Size(279, 16);
            this.lblOgrenciAciklama.TabIndex = 2;
            this.lblOgrenciAciklama.Text = "Ders seçimi ve kayıt işlemleri için giriş yapınız.";
            // 
            // picOgrenci
            // 
            this.picOgrenci.Image = global::DersKayitOtomasyonu.Properties.Resources.WhatsApp_Image_2026_12_03_at_22_20_57;
            this.picOgrenci.Location = new System.Drawing.Point(135, 20);
            this.picOgrenci.Name = "picOgrenci";
            this.picOgrenci.Size = new System.Drawing.Size(100, 50);
            this.picOgrenci.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picOgrenci.TabIndex = 1;
            this.picOgrenci.TabStop = false;
            // 
            // lblOgrenciBaslik
            // 
            this.lblOgrenciBaslik.AutoSize = true;
            this.lblOgrenciBaslik.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblOgrenciBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(35)))), ((int)(((byte)(102)))), ((int)(((byte)(170)))));
            this.lblOgrenciBaslik.Location = new System.Drawing.Point(58, 87);
            this.lblOgrenciBaslik.Name = "lblOgrenciBaslik";
            this.lblOgrenciBaslik.Size = new System.Drawing.Size(247, 32);
            this.lblOgrenciBaslik.TabIndex = 0;
            this.lblOgrenciBaslik.Text = "ÖĞRENCİ GİRİŞİ";
            // 
            // pnlDanisman
            // 
            this.pnlDanisman.BackColor = System.Drawing.Color.White;
            this.pnlDanisman.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDanisman.Controls.Add(this.btnDanismanGiris);
            this.pnlDanisman.Controls.Add(this.label2);
            this.pnlDanisman.Controls.Add(this.picDanisman);
            this.pnlDanisman.Controls.Add(this.lblDanismanBaslik);
            this.pnlDanisman.Location = new System.Drawing.Point(530, 180);
            this.pnlDanisman.Name = "pnlDanisman";
            this.pnlDanisman.Size = new System.Drawing.Size(390, 280);
            this.pnlDanisman.TabIndex = 2;
            // 
            // btnDanismanGiris
            // 
            this.btnDanismanGiris.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(99)))), ((int)(((byte)(181)))));
            this.btnDanismanGiris.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDanismanGiris.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnDanismanGiris.ForeColor = System.Drawing.Color.White;
            this.btnDanismanGiris.Location = new System.Drawing.Point(51, 179);
            this.btnDanismanGiris.Name = "btnDanismanGiris";
            this.btnDanismanGiris.Size = new System.Drawing.Size(300, 45);
            this.btnDanismanGiris.TabIndex = 3;
            this.btnDanismanGiris.Text = "GİRİŞ YAP";
            this.btnDanismanGiris.UseVisualStyleBackColor = false;
            this.btnDanismanGiris.Click += new System.EventHandler(this.btnDanismanGiris_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(85)))), ((int)(((byte)(85)))));
            this.label2.Location = new System.Drawing.Point(39, 137);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(312, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "Öğrenci ders kayıtlarını onaylamak için giriş yapınız.";
            // 
            // picDanisman
            // 
            this.picDanisman.Image = global::DersKayitOtomasyonu.Properties.Resources.WhatsApp_Image_2026_12_03_at_22_20_58;
            this.picDanisman.Location = new System.Drawing.Point(142, 20);
            this.picDanisman.Name = "picDanisman";
            this.picDanisman.Size = new System.Drawing.Size(100, 50);
            this.picDanisman.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picDanisman.TabIndex = 1;
            this.picDanisman.TabStop = false;
            // 
            // lblDanismanBaslik
            // 
            this.lblDanismanBaslik.AutoSize = true;
            this.lblDanismanBaslik.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDanismanBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(35)))), ((int)(((byte)(102)))), ((int)(((byte)(170)))));
            this.lblDanismanBaslik.Location = new System.Drawing.Point(53, 87);
            this.lblDanismanBaslik.Name = "lblDanismanBaslik";
            this.lblDanismanBaslik.Size = new System.Drawing.Size(265, 32);
            this.lblDanismanBaslik.TabIndex = 0;
            this.lblDanismanBaslik.Text = "DANIŞMAN GİRİŞİ";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(54)))), ((int)(((byte)(106)))));
            this.panel1.Controls.Add(this.lblProjeAdi);
            this.panel1.Location = new System.Drawing.Point(0, 540);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(981, 70);
            this.panel1.TabIndex = 3;
            // 
            // lblProjeAdi
            // 
            this.lblProjeAdi.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblProjeAdi.ForeColor = System.Drawing.Color.White;
            this.lblProjeAdi.Location = new System.Drawing.Point(231, 14);
            this.lblProjeAdi.Name = "lblProjeAdi";
            this.lblProjeAdi.Size = new System.Drawing.Size(700, 30);
            this.lblProjeAdi.TabIndex = 0;
            this.lblProjeAdi.Text = "Nesne Tabanlı Programlama Dersi Projesi";
            // 
            // frmAnaMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(982, 603);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnlDanisman);
            this.Controls.Add(this.pnlOgrenci);
            this.Controls.Add(this.pnlUst);
            this.Name = "frmAnaMenu";
            this.Text = "Ders Kayıt Otomasyonu-Ana Menü";
            this.Load += new System.EventHandler(this.frmAnaMenu_Load);
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.pnlOgrenci.ResumeLayout(false);
            this.pnlOgrenci.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picOgrenci)).EndInit();
            this.pnlDanisman.ResumeLayout(false);
            this.pnlDanisman.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picDanisman)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.Panel pnlOgrenci;
        private System.Windows.Forms.Label lblOgrenciBaslik;
        private System.Windows.Forms.Panel pnlDanisman;
        private System.Windows.Forms.PictureBox picOgrenci;
        private System.Windows.Forms.PictureBox picDanisman;
        private System.Windows.Forms.Label lblDanismanBaslik;
        private System.Windows.Forms.Button btnOgrenciGiris;
        private System.Windows.Forms.Label lblOgrenciAciklama;
        private System.Windows.Forms.Button btnDanismanGiris;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblProjeAdi;
    }
}

