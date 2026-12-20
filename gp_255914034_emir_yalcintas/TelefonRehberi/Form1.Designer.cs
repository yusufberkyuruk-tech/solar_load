namespace TelefonRehberi
{
    partial class Form1
    {
        /// <summary>
        /// Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Kullanılan tüm kaynakları temizler.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.grpBilgiler = new System.Windows.Forms.GroupBox();
            this.chkFavori = new System.Windows.Forms.CheckBox();
            this.txtAdres = new System.Windows.Forms.TextBox();
            this.lblAdres = new System.Windows.Forms.Label();
            this.dtpDogumTarihi = new System.Windows.Forms.DateTimePicker();
            this.lblDogumTarihi = new System.Windows.Forms.Label();
            this.cmbGrup = new System.Windows.Forms.ComboBox();
            this.lblGrup = new System.Windows.Forms.Label();
            this.txtEposta = new System.Windows.Forms.TextBox();
            this.lblEposta = new System.Windows.Forms.Label();
            this.mtbTelefon = new System.Windows.Forms.MaskedTextBox();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.txtSoyad = new System.Windows.Forms.TextBox();
            this.lblSoyad = new System.Windows.Forms.Label();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.lblAd = new System.Windows.Forms.Label();
            this.txtKisiID = new System.Windows.Forms.TextBox();
            this.lblKisiID = new System.Windows.Forms.Label();
            this.grpIslemler = new System.Windows.Forms.GroupBox();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnListele = new System.Windows.Forms.Button();
            this.grpArama = new System.Windows.Forms.GroupBox();
            this.btnAra = new System.Windows.Forms.Button();
            this.cmbAraGrup = new System.Windows.Forms.ComboBox();
            this.lblAraGrup = new System.Windows.Forms.Label();
            this.txtAra = new System.Windows.Forms.TextBox();
            this.lblAra = new System.Windows.Forms.Label();
            this.dgvKisiler = new System.Windows.Forms.DataGridView();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblDurum = new System.Windows.Forms.ToolStripStatusLabel();
            this.grpBilgiler.SuspendLayout();
            this.grpIslemler.SuspendLayout();
            this.grpArama.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKisiler)).BeginInit();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            //
            // grpBilgiler
            //
            this.grpBilgiler.Controls.Add(this.chkFavori);
            this.grpBilgiler.Controls.Add(this.txtAdres);
            this.grpBilgiler.Controls.Add(this.lblAdres);
            this.grpBilgiler.Controls.Add(this.dtpDogumTarihi);
            this.grpBilgiler.Controls.Add(this.lblDogumTarihi);
            this.grpBilgiler.Controls.Add(this.cmbGrup);
            this.grpBilgiler.Controls.Add(this.lblGrup);
            this.grpBilgiler.Controls.Add(this.txtEposta);
            this.grpBilgiler.Controls.Add(this.lblEposta);
            this.grpBilgiler.Controls.Add(this.mtbTelefon);
            this.grpBilgiler.Controls.Add(this.lblTelefon);
            this.grpBilgiler.Controls.Add(this.txtSoyad);
            this.grpBilgiler.Controls.Add(this.lblSoyad);
            this.grpBilgiler.Controls.Add(this.txtAd);
            this.grpBilgiler.Controls.Add(this.lblAd);
            this.grpBilgiler.Controls.Add(this.txtKisiID);
            this.grpBilgiler.Controls.Add(this.lblKisiID);
            this.grpBilgiler.Location = new System.Drawing.Point(12, 12);
            this.grpBilgiler.Name = "grpBilgiler";
            this.grpBilgiler.Size = new System.Drawing.Size(340, 380);
            this.grpBilgiler.TabIndex = 0;
            this.grpBilgiler.TabStop = false;
            this.grpBilgiler.Text = "Kişi Bilgileri";
            //
            // lblKisiID
            //
            this.lblKisiID.AutoSize = true;
            this.lblKisiID.Location = new System.Drawing.Point(15, 33);
            this.lblKisiID.Name = "lblKisiID";
            this.lblKisiID.Size = new System.Drawing.Size(45, 15);
            this.lblKisiID.TabIndex = 0;
            this.lblKisiID.Text = "Kişi ID:";
            //
            // txtKisiID
            //
            this.txtKisiID.BackColor = System.Drawing.Color.Gainsboro;
            this.txtKisiID.Location = new System.Drawing.Point(115, 30);
            this.txtKisiID.Name = "txtKisiID";
            this.txtKisiID.ReadOnly = true;
            this.txtKisiID.Size = new System.Drawing.Size(80, 23);
            this.txtKisiID.TabIndex = 1;
            this.txtKisiID.TabStop = false;
            //
            // lblAd
            //
            this.lblAd.AutoSize = true;
            this.lblAd.Location = new System.Drawing.Point(15, 68);
            this.lblAd.Name = "lblAd";
            this.lblAd.Size = new System.Drawing.Size(27, 15);
            this.lblAd.TabIndex = 2;
            this.lblAd.Text = "Ad:";
            //
            // txtAd
            //
            this.txtAd.Location = new System.Drawing.Point(115, 65);
            this.txtAd.MaxLength = 50;
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new System.Drawing.Size(205, 23);
            this.txtAd.TabIndex = 3;
            //
            // lblSoyad
            //
            this.lblSoyad.AutoSize = true;
            this.lblSoyad.Location = new System.Drawing.Point(15, 103);
            this.lblSoyad.Name = "lblSoyad";
            this.lblSoyad.Size = new System.Drawing.Size(42, 15);
            this.lblSoyad.TabIndex = 4;
            this.lblSoyad.Text = "Soyad:";
            //
            // txtSoyad
            //
            this.txtSoyad.Location = new System.Drawing.Point(115, 100);
            this.txtSoyad.MaxLength = 50;
            this.txtSoyad.Name = "txtSoyad";
            this.txtSoyad.Size = new System.Drawing.Size(205, 23);
            this.txtSoyad.TabIndex = 5;
            //
            // lblTelefon
            //
            this.lblTelefon.AutoSize = true;
            this.lblTelefon.Location = new System.Drawing.Point(15, 138);
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.Size = new System.Drawing.Size(48, 15);
            this.lblTelefon.TabIndex = 6;
            this.lblTelefon.Text = "Telefon:";
            //
            // mtbTelefon
            //
            this.mtbTelefon.Location = new System.Drawing.Point(115, 135);
            this.mtbTelefon.Mask = "(999) 000-0000";
            this.mtbTelefon.Name = "mtbTelefon";
            this.mtbTelefon.Size = new System.Drawing.Size(120, 23);
            this.mtbTelefon.TabIndex = 7;
            //
            // lblEposta
            //
            this.lblEposta.AutoSize = true;
            this.lblEposta.Location = new System.Drawing.Point(15, 173);
            this.lblEposta.Name = "lblEposta";
            this.lblEposta.Size = new System.Drawing.Size(48, 15);
            this.lblEposta.TabIndex = 8;
            this.lblEposta.Text = "E-posta:";
            //
            // txtEposta
            //
            this.txtEposta.Location = new System.Drawing.Point(115, 170);
            this.txtEposta.MaxLength = 100;
            this.txtEposta.Name = "txtEposta";
            this.txtEposta.Size = new System.Drawing.Size(205, 23);
            this.txtEposta.TabIndex = 9;
            //
            // lblGrup
            //
            this.lblGrup.AutoSize = true;
            this.lblGrup.Location = new System.Drawing.Point(15, 208);
            this.lblGrup.Name = "lblGrup";
            this.lblGrup.Size = new System.Drawing.Size(36, 15);
            this.lblGrup.TabIndex = 10;
            this.lblGrup.Text = "Grup:";
            //
            // cmbGrup
            //
            this.cmbGrup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGrup.FormattingEnabled = true;
            this.cmbGrup.Items.AddRange(new object[] {
            "Aile",
            "Arkadaş",
            "İş",
            "Okul",
            "Diğer"});
            this.cmbGrup.Location = new System.Drawing.Point(115, 205);
            this.cmbGrup.Name = "cmbGrup";
            this.cmbGrup.Size = new System.Drawing.Size(150, 23);
            this.cmbGrup.TabIndex = 11;
            //
            // lblDogumTarihi
            //
            this.lblDogumTarihi.AutoSize = true;
            this.lblDogumTarihi.Location = new System.Drawing.Point(15, 243);
            this.lblDogumTarihi.Name = "lblDogumTarihi";
            this.lblDogumTarihi.Size = new System.Drawing.Size(80, 15);
            this.lblDogumTarihi.TabIndex = 12;
            this.lblDogumTarihi.Text = "Doğum Tarihi:";
            //
            // dtpDogumTarihi
            //
            this.dtpDogumTarihi.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDogumTarihi.Location = new System.Drawing.Point(115, 240);
            this.dtpDogumTarihi.Name = "dtpDogumTarihi";
            this.dtpDogumTarihi.Size = new System.Drawing.Size(120, 23);
            this.dtpDogumTarihi.TabIndex = 13;
            //
            // lblAdres
            //
            this.lblAdres.AutoSize = true;
            this.lblAdres.Location = new System.Drawing.Point(15, 278);
            this.lblAdres.Name = "lblAdres";
            this.lblAdres.Size = new System.Drawing.Size(40, 15);
            this.lblAdres.TabIndex = 14;
            this.lblAdres.Text = "Adres:";
            //
            // txtAdres
            //
            this.txtAdres.Location = new System.Drawing.Point(115, 275);
            this.txtAdres.MaxLength = 255;
            this.txtAdres.Multiline = true;
            this.txtAdres.Name = "txtAdres";
            this.txtAdres.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtAdres.Size = new System.Drawing.Size(205, 55);
            this.txtAdres.TabIndex = 15;
            //
            // chkFavori
            //
            this.chkFavori.AutoSize = true;
            this.chkFavori.Location = new System.Drawing.Point(115, 345);
            this.chkFavori.Name = "chkFavori";
            this.chkFavori.Size = new System.Drawing.Size(119, 19);
            this.chkFavori.TabIndex = 16;
            this.chkFavori.Text = "Favori kişi olarak işaretle";
            this.chkFavori.UseVisualStyleBackColor = true;
            //
            // grpIslemler
            //
            this.grpIslemler.Controls.Add(this.btnTemizle);
            this.grpIslemler.Controls.Add(this.btnSil);
            this.grpIslemler.Controls.Add(this.btnGuncelle);
            this.grpIslemler.Controls.Add(this.btnEkle);
            this.grpIslemler.Controls.Add(this.btnListele);
            this.grpIslemler.Location = new System.Drawing.Point(12, 400);
            this.grpIslemler.Name = "grpIslemler";
            this.grpIslemler.Size = new System.Drawing.Size(340, 125);
            this.grpIslemler.TabIndex = 1;
            this.grpIslemler.TabStop = false;
            this.grpIslemler.Text = "İşlemler";
            //
            // btnListele
            //
            this.btnListele.Location = new System.Drawing.Point(12, 25);
            this.btnListele.Name = "btnListele";
            this.btnListele.Size = new System.Drawing.Size(100, 40);
            this.btnListele.TabIndex = 0;
            this.btnListele.Text = "Listele";
            this.btnListele.UseVisualStyleBackColor = true;
            this.btnListele.Click += new System.EventHandler(this.btnListele_Click);
            //
            // btnEkle
            //
            this.btnEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(230)))), ((int)(((byte)(201)))));
            this.btnEkle.Location = new System.Drawing.Point(120, 25);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(100, 40);
            this.btnEkle.TabIndex = 1;
            this.btnEkle.Text = "Ekle";
            this.btnEkle.UseVisualStyleBackColor = false;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            //
            // btnGuncelle
            //
            this.btnGuncelle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(222)))), ((int)(((byte)(251)))));
            this.btnGuncelle.Location = new System.Drawing.Point(228, 25);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(100, 40);
            this.btnGuncelle.TabIndex = 2;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = false;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            //
            // btnSil
            //
            this.btnSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(205)))), ((int)(((byte)(210)))));
            this.btnSil.Location = new System.Drawing.Point(12, 73);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(100, 40);
            this.btnSil.TabIndex = 3;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            //
            // btnTemizle
            //
            this.btnTemizle.Location = new System.Drawing.Point(120, 73);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(100, 40);
            this.btnTemizle.TabIndex = 4;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.UseVisualStyleBackColor = true;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            //
            // grpArama
            //
            this.grpArama.Controls.Add(this.btnAra);
            this.grpArama.Controls.Add(this.cmbAraGrup);
            this.grpArama.Controls.Add(this.lblAraGrup);
            this.grpArama.Controls.Add(this.txtAra);
            this.grpArama.Controls.Add(this.lblAra);
            this.grpArama.Location = new System.Drawing.Point(365, 12);
            this.grpArama.Name = "grpArama";
            this.grpArama.Size = new System.Drawing.Size(660, 65);
            this.grpArama.TabIndex = 2;
            this.grpArama.TabStop = false;
            this.grpArama.Text = "Kişi Arama";
            //
            // lblAra
            //
            this.lblAra.AutoSize = true;
            this.lblAra.Location = new System.Drawing.Point(12, 29);
            this.lblAra.Name = "lblAra";
            this.lblAra.Size = new System.Drawing.Size(85, 15);
            this.lblAra.TabIndex = 0;
            this.lblAra.Text = "Aranacak ifade:";
            //
            // txtAra
            //
            this.txtAra.Location = new System.Drawing.Point(105, 26);
            this.txtAra.Name = "txtAra";
            this.txtAra.Size = new System.Drawing.Size(220, 23);
            this.txtAra.TabIndex = 1;
            this.txtAra.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtAra_KeyDown);
            //
            // lblAraGrup
            //
            this.lblAraGrup.AutoSize = true;
            this.lblAraGrup.Location = new System.Drawing.Point(340, 29);
            this.lblAraGrup.Name = "lblAraGrup";
            this.lblAraGrup.Size = new System.Drawing.Size(36, 15);
            this.lblAraGrup.TabIndex = 2;
            this.lblAraGrup.Text = "Grup:";
            //
            // cmbAraGrup
            //
            this.cmbAraGrup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAraGrup.FormattingEnabled = true;
            this.cmbAraGrup.Items.AddRange(new object[] {
            "Tümü",
            "Aile",
            "Arkadaş",
            "İş",
            "Okul",
            "Diğer"});
            this.cmbAraGrup.Location = new System.Drawing.Point(382, 26);
            this.cmbAraGrup.Name = "cmbAraGrup";
            this.cmbAraGrup.Size = new System.Drawing.Size(120, 23);
            this.cmbAraGrup.TabIndex = 3;
            //
            // btnAra
            //
            this.btnAra.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(243)))), ((int)(((byte)(205)))));
            this.btnAra.Location = new System.Drawing.Point(520, 20);
            this.btnAra.Name = "btnAra";
            this.btnAra.Size = new System.Drawing.Size(120, 34);
            this.btnAra.TabIndex = 4;
            this.btnAra.Text = "Ara";
            this.btnAra.UseVisualStyleBackColor = false;
            this.btnAra.Click += new System.EventHandler(this.btnAra_Click);
            //
            // dgvKisiler
            //
            this.dgvKisiler.AllowUserToAddRows = false;
            this.dgvKisiler.AllowUserToDeleteRows = false;
            this.dgvKisiler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKisiler.BackgroundColor = System.Drawing.Color.White;
            this.dgvKisiler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKisiler.Location = new System.Drawing.Point(365, 85);
            this.dgvKisiler.MultiSelect = false;
            this.dgvKisiler.Name = "dgvKisiler";
            this.dgvKisiler.ReadOnly = true;
            this.dgvKisiler.RowHeadersVisible = false;
            this.dgvKisiler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKisiler.Size = new System.Drawing.Size(660, 440);
            this.dgvKisiler.TabIndex = 3;
            this.dgvKisiler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvKisiler_CellClick);
            //
            // statusStrip1
            //
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblDurum});
            this.statusStrip1.Location = new System.Drawing.Point(0, 539);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1037, 22);
            this.statusStrip1.TabIndex = 4;
            //
            // lblDurum
            //
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(40, 17);
            this.lblDurum.Text = "Hazır";
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1037, 561);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.dgvKisiler);
            this.Controls.Add(this.grpArama);
            this.Controls.Add(this.grpIslemler);
            this.Controls.Add(this.grpBilgiler);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Telefon Rehberi Basit Otomasyonu";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.grpBilgiler.ResumeLayout(false);
            this.grpBilgiler.PerformLayout();
            this.grpIslemler.ResumeLayout(false);
            this.grpArama.ResumeLayout(false);
            this.grpArama.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKisiler)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpBilgiler;
        private System.Windows.Forms.Label lblKisiID;
        private System.Windows.Forms.TextBox txtKisiID;
        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.Label lblSoyad;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.MaskedTextBox mtbTelefon;
        private System.Windows.Forms.Label lblEposta;
        private System.Windows.Forms.TextBox txtEposta;
        private System.Windows.Forms.Label lblGrup;
        private System.Windows.Forms.ComboBox cmbGrup;
        private System.Windows.Forms.Label lblDogumTarihi;
        private System.Windows.Forms.DateTimePicker dtpDogumTarihi;
        private System.Windows.Forms.Label lblAdres;
        private System.Windows.Forms.TextBox txtAdres;
        private System.Windows.Forms.CheckBox chkFavori;
        private System.Windows.Forms.GroupBox grpIslemler;
        private System.Windows.Forms.Button btnListele;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.GroupBox grpArama;
        private System.Windows.Forms.Label lblAra;
        private System.Windows.Forms.TextBox txtAra;
        private System.Windows.Forms.Label lblAraGrup;
        private System.Windows.Forms.ComboBox cmbAraGrup;
        private System.Windows.Forms.Button btnAra;
        private System.Windows.Forms.DataGridView dgvKisiler;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblDurum;
    }
}
