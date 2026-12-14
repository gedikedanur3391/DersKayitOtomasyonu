namespace DersKayitOtomasyonu
{
    partial class frmDersYonetimi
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
            this.pnlDersYonetimi = new System.Windows.Forms.Panel();
            this.btnGeriDon = new System.Windows.Forms.Button();
            this.lblDersYonetimi = new System.Windows.Forms.Label();
            this.picDersYonetimi = new System.Windows.Forms.PictureBox();
            this.grpDersBilgileri = new System.Windows.Forms.GroupBox();
            this.nudKontenjan = new System.Windows.Forms.NumericUpDown();
            this.nudAKTS = new System.Windows.Forms.NumericUpDown();
            this.nudKredi = new System.Windows.Forms.NumericUpDown();
            this.cmbDersTuru = new System.Windows.Forms.ComboBox();
            this.cmbOnKosulDers = new System.Windows.Forms.ComboBox();
            this.cmbDersSaati = new System.Windows.Forms.ComboBox();
            this.txtDersAdı = new System.Windows.Forms.TextBox();
            this.txtDersKodu = new System.Windows.Forms.TextBox();
            this.lblDersTuru = new System.Windows.Forms.Label();
            this.lblOnKosulDers = new System.Windows.Forms.Label();
            this.lblKontenjan = new System.Windows.Forms.Label();
            this.lblDersSaat = new System.Windows.Forms.Label();
            this.lblAKTS = new System.Windows.Forms.Label();
            this.lbkKredi = new System.Windows.Forms.Label();
            this.lblDersAdı = new System.Windows.Forms.Label();
            this.lblDersKodu = new System.Windows.Forms.Label();
            this.grpDersListesi = new System.Windows.Forms.GroupBox();
            this.dgvDersList = new System.Windows.Forms.DataGridView();
            this.pnlToplamDers = new System.Windows.Forms.Panel();
            this.lblToplamDersSayı = new System.Windows.Forms.Label();
            this.lblToplamDersBaşlık = new System.Windows.Forms.Label();
            this.pnlToplamKontejan = new System.Windows.Forms.Panel();
            this.lblToplamKontenjanSayı = new System.Windows.Forms.Label();
            this.lblToplamKontenjan = new System.Windows.Forms.Label();
            this.pnlKalanKontejan = new System.Windows.Forms.Panel();
            this.lblKalanKontenjanSayı = new System.Windows.Forms.Label();
            this.lblKalanKontenjan = new System.Windows.Forms.Label();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.lblDersGunu = new System.Windows.Forms.Label();
            this.cmbDersGunu = new System.Windows.Forms.ComboBox();
            this.pnlDersYonetimi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picDersYonetimi)).BeginInit();
            this.grpDersBilgileri.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudKontenjan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAKTS)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudKredi)).BeginInit();
            this.grpDersListesi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDersList)).BeginInit();
            this.pnlToplamDers.SuspendLayout();
            this.pnlToplamKontejan.SuspendLayout();
            this.pnlKalanKontejan.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlDersYonetimi
            // 
            this.pnlDersYonetimi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(54)))), ((int)(((byte)(106)))));
            this.pnlDersYonetimi.Controls.Add(this.btnGeriDon);
            this.pnlDersYonetimi.Controls.Add(this.lblDersYonetimi);
            this.pnlDersYonetimi.Controls.Add(this.picDersYonetimi);
            this.pnlDersYonetimi.Location = new System.Drawing.Point(0, 0);
            this.pnlDersYonetimi.Name = "pnlDersYonetimi";
            this.pnlDersYonetimi.Size = new System.Drawing.Size(1034, 85);
            this.pnlDersYonetimi.TabIndex = 0;
            // 
            // btnGeriDon
            // 
            this.btnGeriDon.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGeriDon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(54)))), ((int)(((byte)(106)))));
            this.btnGeriDon.Location = new System.Drawing.Point(834, 19);
            this.btnGeriDon.Name = "btnGeriDon";
            this.btnGeriDon.Size = new System.Drawing.Size(86, 38);
            this.btnGeriDon.TabIndex = 2;
            this.btnGeriDon.Text = "Geri Dön";
            this.btnGeriDon.UseVisualStyleBackColor = true;
            this.btnGeriDon.Click += new System.EventHandler(this.btnGeriDon_Click);
            // 
            // lblDersYonetimi
            // 
            this.lblDersYonetimi.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDersYonetimi.ForeColor = System.Drawing.Color.White;
            this.lblDersYonetimi.Location = new System.Drawing.Point(110, 19);
            this.lblDersYonetimi.Name = "lblDersYonetimi";
            this.lblDersYonetimi.Size = new System.Drawing.Size(500, 55);
            this.lblDersYonetimi.TabIndex = 1;
            this.lblDersYonetimi.Text = "DERS YÖNETİMİ";
            // 
            // picDersYonetimi
            // 
            this.picDersYonetimi.Image = global::DersKayitOtomasyonu.Properties.Resources.WhatsApp_Image_2026_12_07_at_16_10_50;
            this.picDersYonetimi.Location = new System.Drawing.Point(3, 3);
            this.picDersYonetimi.Name = "picDersYonetimi";
            this.picDersYonetimi.Size = new System.Drawing.Size(114, 69);
            this.picDersYonetimi.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picDersYonetimi.TabIndex = 0;
            this.picDersYonetimi.TabStop = false;
            // 
            // grpDersBilgileri
            // 
            this.grpDersBilgileri.BackColor = System.Drawing.Color.White;
            this.grpDersBilgileri.Controls.Add(this.cmbDersGunu);
            this.grpDersBilgileri.Controls.Add(this.lblDersGunu);
            this.grpDersBilgileri.Controls.Add(this.nudKontenjan);
            this.grpDersBilgileri.Controls.Add(this.nudAKTS);
            this.grpDersBilgileri.Controls.Add(this.nudKredi);
            this.grpDersBilgileri.Controls.Add(this.cmbDersTuru);
            this.grpDersBilgileri.Controls.Add(this.cmbOnKosulDers);
            this.grpDersBilgileri.Controls.Add(this.cmbDersSaati);
            this.grpDersBilgileri.Controls.Add(this.txtDersAdı);
            this.grpDersBilgileri.Controls.Add(this.txtDersKodu);
            this.grpDersBilgileri.Controls.Add(this.lblDersTuru);
            this.grpDersBilgileri.Controls.Add(this.lblOnKosulDers);
            this.grpDersBilgileri.Controls.Add(this.lblKontenjan);
            this.grpDersBilgileri.Controls.Add(this.lblDersSaat);
            this.grpDersBilgileri.Controls.Add(this.lblAKTS);
            this.grpDersBilgileri.Controls.Add(this.lbkKredi);
            this.grpDersBilgileri.Controls.Add(this.lblDersAdı);
            this.grpDersBilgileri.Controls.Add(this.lblDersKodu);
            this.grpDersBilgileri.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.grpDersBilgileri.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(54)))), ((int)(((byte)(106)))));
            this.grpDersBilgileri.Location = new System.Drawing.Point(12, 101);
            this.grpDersBilgileri.Name = "grpDersBilgileri";
            this.grpDersBilgileri.Size = new System.Drawing.Size(375, 406);
            this.grpDersBilgileri.TabIndex = 1;
            this.grpDersBilgileri.TabStop = false;
            this.grpDersBilgileri.Text = "Ders Bilgileri";
            this.grpDersBilgileri.Enter += new System.EventHandler(this.grpDersBilgileri_Enter);
            // 
            // nudKontenjan
            // 
            this.nudKontenjan.Location = new System.Drawing.Point(156, 275);
            this.nudKontenjan.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudKontenjan.Name = "nudKontenjan";
            this.nudKontenjan.Size = new System.Drawing.Size(120, 22);
            this.nudKontenjan.TabIndex = 15;
            this.nudKontenjan.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // nudAKTS
            // 
            this.nudAKTS.Location = new System.Drawing.Point(156, 155);
            this.nudAKTS.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudAKTS.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudAKTS.Name = "nudAKTS";
            this.nudAKTS.Size = new System.Drawing.Size(120, 22);
            this.nudAKTS.TabIndex = 14;
            this.nudAKTS.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // nudKredi
            // 
            this.nudKredi.Location = new System.Drawing.Point(156, 115);
            this.nudKredi.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudKredi.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudKredi.Name = "nudKredi";
            this.nudKredi.Size = new System.Drawing.Size(120, 22);
            this.nudKredi.TabIndex = 13;
            this.nudKredi.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // cmbDersTuru
            // 
            this.cmbDersTuru.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDersTuru.FormattingEnabled = true;
            this.cmbDersTuru.Items.AddRange(new object[] {
            "Seçmeli",
            "Zorunlu"});
            this.cmbDersTuru.Location = new System.Drawing.Point(156, 355);
            this.cmbDersTuru.Name = "cmbDersTuru";
            this.cmbDersTuru.Size = new System.Drawing.Size(199, 24);
            this.cmbDersTuru.TabIndex = 12;
            // 
            // cmbOnKosulDers
            // 
            this.cmbOnKosulDers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOnKosulDers.FormattingEnabled = true;
            this.cmbOnKosulDers.Items.AddRange(new object[] {
            "Yok",
            "Veri Tabanı Yönetim Sistemleri",
            "Nesne Tabanlı Programlama",
            "Bilişim Matematiği",
            "İleri Veri Tabanı Yönetimi"});
            this.cmbOnKosulDers.Location = new System.Drawing.Point(156, 315);
            this.cmbOnKosulDers.Name = "cmbOnKosulDers";
            this.cmbOnKosulDers.Size = new System.Drawing.Size(199, 24);
            this.cmbOnKosulDers.TabIndex = 11;
            // 
            // cmbDersSaati
            // 
            this.cmbDersSaati.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDersSaati.FormattingEnabled = true;
            this.cmbDersSaati.Items.AddRange(new object[] {
            "09:00 - 11:00",
            "11:00 - 13:00",
            "13:00 - 15:00",
            "15:00 - 17:00"});
            this.cmbDersSaati.Location = new System.Drawing.Point(156, 195);
            this.cmbDersSaati.Name = "cmbDersSaati";
            this.cmbDersSaati.Size = new System.Drawing.Size(199, 24);
            this.cmbDersSaati.TabIndex = 10;
            // 
            // txtDersAdı
            // 
            this.txtDersAdı.Location = new System.Drawing.Point(156, 75);
            this.txtDersAdı.Name = "txtDersAdı";
            this.txtDersAdı.Size = new System.Drawing.Size(199, 22);
            this.txtDersAdı.TabIndex = 9;
            // 
            // txtDersKodu
            // 
            this.txtDersKodu.Location = new System.Drawing.Point(156, 35);
            this.txtDersKodu.Name = "txtDersKodu";
            this.txtDersKodu.Size = new System.Drawing.Size(189, 22);
            this.txtDersKodu.TabIndex = 8;
            // 
            // lblDersTuru
            // 
            this.lblDersTuru.AutoSize = true;
            this.lblDersTuru.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDersTuru.ForeColor = System.Drawing.Color.Black;
            this.lblDersTuru.Location = new System.Drawing.Point(20, 355);
            this.lblDersTuru.Name = "lblDersTuru";
            this.lblDersTuru.Size = new System.Drawing.Size(93, 18);
            this.lblDersTuru.TabIndex = 7;
            this.lblDersTuru.Text = "Ders Türü :";
            // 
            // lblOnKosulDers
            // 
            this.lblOnKosulDers.AutoSize = true;
            this.lblOnKosulDers.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblOnKosulDers.ForeColor = System.Drawing.Color.Black;
            this.lblOnKosulDers.Location = new System.Drawing.Point(20, 315);
            this.lblOnKosulDers.Name = "lblOnKosulDers";
            this.lblOnKosulDers.Size = new System.Drawing.Size(129, 18);
            this.lblOnKosulDers.TabIndex = 6;
            this.lblOnKosulDers.Text = "Ön Koşul Ders :";
            // 
            // lblKontenjan
            // 
            this.lblKontenjan.AutoSize = true;
            this.lblKontenjan.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKontenjan.ForeColor = System.Drawing.Color.Black;
            this.lblKontenjan.Location = new System.Drawing.Point(20, 275);
            this.lblKontenjan.Name = "lblKontenjan";
            this.lblKontenjan.Size = new System.Drawing.Size(93, 18);
            this.lblKontenjan.TabIndex = 5;
            this.lblKontenjan.Text = "Kontenjan :";
            // 
            // lblDersSaat
            // 
            this.lblDersSaat.AutoSize = true;
            this.lblDersSaat.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDersSaat.ForeColor = System.Drawing.Color.Black;
            this.lblDersSaat.Location = new System.Drawing.Point(20, 195);
            this.lblDersSaat.Name = "lblDersSaat";
            this.lblDersSaat.Size = new System.Drawing.Size(97, 18);
            this.lblDersSaat.TabIndex = 4;
            this.lblDersSaat.Text = "Ders Saati :";
            // 
            // lblAKTS
            // 
            this.lblAKTS.AutoSize = true;
            this.lblAKTS.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAKTS.ForeColor = System.Drawing.Color.Black;
            this.lblAKTS.Location = new System.Drawing.Point(20, 155);
            this.lblAKTS.Name = "lblAKTS";
            this.lblAKTS.Size = new System.Drawing.Size(60, 18);
            this.lblAKTS.TabIndex = 3;
            this.lblAKTS.Text = "AKTS :";
            // 
            // lbkKredi
            // 
            this.lbkKredi.AutoSize = true;
            this.lbkKredi.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbkKredi.ForeColor = System.Drawing.Color.Black;
            this.lbkKredi.Location = new System.Drawing.Point(20, 115);
            this.lbkKredi.Name = "lbkKredi";
            this.lbkKredi.Size = new System.Drawing.Size(57, 18);
            this.lbkKredi.TabIndex = 2;
            this.lbkKredi.Text = "Kredi :";
            // 
            // lblDersAdı
            // 
            this.lblDersAdı.AutoSize = true;
            this.lblDersAdı.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDersAdı.ForeColor = System.Drawing.Color.Black;
            this.lblDersAdı.Location = new System.Drawing.Point(20, 75);
            this.lblDersAdı.Name = "lblDersAdı";
            this.lblDersAdı.Size = new System.Drawing.Size(82, 18);
            this.lblDersAdı.TabIndex = 1;
            this.lblDersAdı.Text = "Ders Adı :";
            // 
            // lblDersKodu
            // 
            this.lblDersKodu.AutoSize = true;
            this.lblDersKodu.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDersKodu.ForeColor = System.Drawing.Color.Black;
            this.lblDersKodu.Location = new System.Drawing.Point(20, 35);
            this.lblDersKodu.Name = "lblDersKodu";
            this.lblDersKodu.Size = new System.Drawing.Size(98, 18);
            this.lblDersKodu.TabIndex = 0;
            this.lblDersKodu.Text = "Ders Kodu :";
            // 
            // grpDersListesi
            // 
            this.grpDersListesi.BackColor = System.Drawing.Color.White;
            this.grpDersListesi.Controls.Add(this.dgvDersList);
            this.grpDersListesi.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.grpDersListesi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(54)))), ((int)(((byte)(106)))));
            this.grpDersListesi.Location = new System.Drawing.Point(409, 101);
            this.grpDersListesi.Name = "grpDersListesi";
            this.grpDersListesi.Size = new System.Drawing.Size(561, 316);
            this.grpDersListesi.TabIndex = 2;
            this.grpDersListesi.TabStop = false;
            this.grpDersListesi.Text = "Ders Listesi";
            // 
            // dgvDersList
            // 
            this.dgvDersList.AllowUserToAddRows = false;
            this.dgvDersList.AllowUserToDeleteRows = false;
            this.dgvDersList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDersList.BackgroundColor = System.Drawing.Color.White;
            this.dgvDersList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDersList.Location = new System.Drawing.Point(12, 27);
            this.dgvDersList.MultiSelect = false;
            this.dgvDersList.Name = "dgvDersList";
            this.dgvDersList.ReadOnly = true;
            this.dgvDersList.RowHeadersVisible = false;
            this.dgvDersList.RowHeadersWidth = 51;
            this.dgvDersList.RowTemplate.Height = 24;
            this.dgvDersList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDersList.Size = new System.Drawing.Size(538, 272);
            this.dgvDersList.TabIndex = 0;
            this.dgvDersList.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDersList_CellClick);
            // 
            // pnlToplamDers
            // 
            this.pnlToplamDers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(238)))), ((int)(((byte)(255)))));
            this.pnlToplamDers.Controls.Add(this.lblToplamDersSayı);
            this.pnlToplamDers.Controls.Add(this.lblToplamDersBaşlık);
            this.pnlToplamDers.Location = new System.Drawing.Point(409, 455);
            this.pnlToplamDers.Name = "pnlToplamDers";
            this.pnlToplamDers.Size = new System.Drawing.Size(178, 92);
            this.pnlToplamDers.TabIndex = 3;
            // 
            // lblToplamDersSayı
            // 
            this.lblToplamDersSayı.AutoSize = true;
            this.lblToplamDersSayı.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblToplamDersSayı.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblToplamDersSayı.Location = new System.Drawing.Point(76, 55);
            this.lblToplamDersSayı.Name = "lblToplamDersSayı";
            this.lblToplamDersSayı.Size = new System.Drawing.Size(17, 18);
            this.lblToplamDersSayı.TabIndex = 1;
            this.lblToplamDersSayı.Text = "5";
            // 
            // lblToplamDersBaşlık
            // 
            this.lblToplamDersBaşlık.AutoSize = true;
            this.lblToplamDersBaşlık.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblToplamDersBaşlık.Location = new System.Drawing.Point(34, 20);
            this.lblToplamDersBaşlık.Name = "lblToplamDersBaşlık";
            this.lblToplamDersBaşlık.Size = new System.Drawing.Size(105, 18);
            this.lblToplamDersBaşlık.TabIndex = 0;
            this.lblToplamDersBaşlık.Text = "Toplam Ders";
            // 
            // pnlToplamKontejan
            // 
            this.pnlToplamKontejan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(243)))), ((int)(((byte)(229)))));
            this.pnlToplamKontejan.Controls.Add(this.lblToplamKontenjanSayı);
            this.pnlToplamKontejan.Controls.Add(this.lblToplamKontenjan);
            this.pnlToplamKontejan.Location = new System.Drawing.Point(593, 455);
            this.pnlToplamKontejan.Name = "pnlToplamKontejan";
            this.pnlToplamKontejan.Size = new System.Drawing.Size(193, 92);
            this.pnlToplamKontejan.TabIndex = 4;
            // 
            // lblToplamKontenjanSayı
            // 
            this.lblToplamKontenjanSayı.AutoSize = true;
            this.lblToplamKontenjanSayı.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblToplamKontenjanSayı.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblToplamKontenjanSayı.Location = new System.Drawing.Point(66, 57);
            this.lblToplamKontenjanSayı.Name = "lblToplamKontenjanSayı";
            this.lblToplamKontenjanSayı.Size = new System.Drawing.Size(35, 18);
            this.lblToplamKontenjanSayı.TabIndex = 1;
            this.lblToplamKontenjanSayı.Text = "145";
            // 
            // lblToplamKontenjan
            // 
            this.lblToplamKontenjan.AutoSize = true;
            this.lblToplamKontenjan.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblToplamKontenjan.Location = new System.Drawing.Point(23, 20);
            this.lblToplamKontenjan.Name = "lblToplamKontenjan";
            this.lblToplamKontenjan.Size = new System.Drawing.Size(144, 18);
            this.lblToplamKontenjan.TabIndex = 0;
            this.lblToplamKontenjan.Text = "Toplam Kontenjan";
            // 
            // pnlKalanKontejan
            // 
            this.pnlKalanKontejan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(240)))), ((int)(((byte)(217)))));
            this.pnlKalanKontejan.Controls.Add(this.lblKalanKontenjanSayı);
            this.pnlKalanKontejan.Controls.Add(this.lblKalanKontenjan);
            this.pnlKalanKontejan.Location = new System.Drawing.Point(792, 455);
            this.pnlKalanKontejan.Name = "pnlKalanKontejan";
            this.pnlKalanKontejan.Size = new System.Drawing.Size(178, 92);
            this.pnlKalanKontejan.TabIndex = 5;
            // 
            // lblKalanKontenjanSayı
            // 
            this.lblKalanKontenjanSayı.AutoSize = true;
            this.lblKalanKontenjanSayı.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKalanKontenjanSayı.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblKalanKontenjanSayı.Location = new System.Drawing.Point(68, 58);
            this.lblKalanKontenjanSayı.Name = "lblKalanKontenjanSayı";
            this.lblKalanKontenjanSayı.Size = new System.Drawing.Size(26, 18);
            this.lblKalanKontenjanSayı.TabIndex = 1;
            this.lblKalanKontenjanSayı.Text = "49";
            // 
            // lblKalanKontenjan
            // 
            this.lblKalanKontenjan.AutoSize = true;
            this.lblKalanKontenjan.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKalanKontenjan.Location = new System.Drawing.Point(26, 20);
            this.lblKalanKontenjan.Name = "lblKalanKontenjan";
            this.lblKalanKontenjan.Size = new System.Drawing.Size(130, 18);
            this.lblKalanKontenjan.TabIndex = 0;
            this.lblKalanKontenjan.Text = "Kalan Kontenjan";
            // 
            // btnEkle
            // 
            this.btnEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(91)))), ((int)(((byte)(170)))));
            this.btnEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEkle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnEkle.ForeColor = System.Drawing.Color.White;
            this.btnEkle.Location = new System.Drawing.Point(17, 531);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(100, 45);
            this.btnEkle.TabIndex = 6;
            this.btnEkle.Text = "EKLE";
            this.btnEkle.UseVisualStyleBackColor = false;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(128)))), ((int)(((byte)(60)))));
            this.btnGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuncelle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnGuncelle.Location = new System.Drawing.Point(134, 531);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(113, 45);
            this.btnGuncelle.TabIndex = 7;
            this.btnGuncelle.Text = "GÜNCELLE";
            this.btnGuncelle.UseVisualStyleBackColor = false;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnSil
            // 
            this.btnSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.Location = new System.Drawing.Point(267, 531);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(100, 45);
            this.btnSil.TabIndex = 8;
            this.btnSil.Text = "SİL";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // lblDersGunu
            // 
            this.lblDersGunu.AutoSize = true;
            this.lblDersGunu.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDersGunu.ForeColor = System.Drawing.Color.Black;
            this.lblDersGunu.Location = new System.Drawing.Point(20, 235);
            this.lblDersGunu.Name = "lblDersGunu";
            this.lblDersGunu.Size = new System.Drawing.Size(94, 18);
            this.lblDersGunu.TabIndex = 16;
            this.lblDersGunu.Text = "Ders Günü:";
            // 
            // cmbDersGunu
            // 
            this.cmbDersGunu.FormattingEnabled = true;
            this.cmbDersGunu.Items.AddRange(new object[] {
            "Pazartesi",
            "Salı",
            "Çarşamba",
            "Perşembe",
            "Cuma"});
            this.cmbDersGunu.Location = new System.Drawing.Point(155, 234);
            this.cmbDersGunu.Name = "cmbDersGunu";
            this.cmbDersGunu.Size = new System.Drawing.Size(200, 24);
            this.cmbDersGunu.TabIndex = 17;
            // 
            // frmDersYonetimi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(982, 603);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.btnEkle);
            this.Controls.Add(this.pnlKalanKontejan);
            this.Controls.Add(this.pnlToplamKontejan);
            this.Controls.Add(this.pnlToplamDers);
            this.Controls.Add(this.grpDersListesi);
            this.Controls.Add(this.grpDersBilgileri);
            this.Controls.Add(this.pnlDersYonetimi);
            this.Name = "frmDersYonetimi";
            this.Text = "frmDersYonetimi";
            this.Load += new System.EventHandler(this.frmDersYonetimi_Load);
            this.pnlDersYonetimi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picDersYonetimi)).EndInit();
            this.grpDersBilgileri.ResumeLayout(false);
            this.grpDersBilgileri.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudKontenjan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAKTS)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudKredi)).EndInit();
            this.grpDersListesi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDersList)).EndInit();
            this.pnlToplamDers.ResumeLayout(false);
            this.pnlToplamDers.PerformLayout();
            this.pnlToplamKontejan.ResumeLayout(false);
            this.pnlToplamKontejan.PerformLayout();
            this.pnlKalanKontejan.ResumeLayout(false);
            this.pnlKalanKontejan.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlDersYonetimi;
        private System.Windows.Forms.PictureBox picDersYonetimi;
        private System.Windows.Forms.Label lblDersYonetimi;
        private System.Windows.Forms.GroupBox grpDersBilgileri;
        private System.Windows.Forms.Label lblAKTS;
        private System.Windows.Forms.Label lbkKredi;
        private System.Windows.Forms.Label lblDersAdı;
        private System.Windows.Forms.Label lblDersKodu;
        private System.Windows.Forms.Label lblDersTuru;
        private System.Windows.Forms.Label lblOnKosulDers;
        private System.Windows.Forms.Label lblKontenjan;
        private System.Windows.Forms.Label lblDersSaat;
        private System.Windows.Forms.ComboBox cmbDersTuru;
        private System.Windows.Forms.ComboBox cmbOnKosulDers;
        private System.Windows.Forms.ComboBox cmbDersSaati;
        private System.Windows.Forms.TextBox txtDersAdı;
        private System.Windows.Forms.TextBox txtDersKodu;
        private System.Windows.Forms.GroupBox grpDersListesi;
        private System.Windows.Forms.DataGridView dgvDersList;
        private System.Windows.Forms.Panel pnlToplamDers;
        private System.Windows.Forms.Panel pnlToplamKontejan;
        private System.Windows.Forms.Panel pnlKalanKontejan;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.NumericUpDown nudKontenjan;
        private System.Windows.Forms.NumericUpDown nudAKTS;
        private System.Windows.Forms.NumericUpDown nudKredi;
        private System.Windows.Forms.Button btnGeriDon;
        private System.Windows.Forms.Label lblToplamDersSayı;
        private System.Windows.Forms.Label lblToplamDersBaşlık;
        private System.Windows.Forms.Label lblToplamKontenjan;
        private System.Windows.Forms.Label lblToplamKontenjanSayı;
        private System.Windows.Forms.Label lblKalanKontenjanSayı;
        private System.Windows.Forms.Label lblKalanKontenjan;
        private System.Windows.Forms.Label lblDersGunu;
        private System.Windows.Forms.ComboBox cmbDersGunu;
    }
}