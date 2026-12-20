using System;
using System.Data;
using System.Data.OleDb;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace TelefonRehberi
{
    public partial class Form1 : Form
    {
        // Veritabanı bin/Debug klasöründedir. Sabit yol yerine Application.StartupPath kullanılır.
        OleDbConnection baglanti = new OleDbConnection(
            @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Application.StartupPath + "\\Rehber.accdb;");

        const string TumKayitlarSql =
            "SELECT KisiID, Ad, Soyad, Telefon, Eposta, Grup, DogumTarihi, Adres, Favori FROM Kisiler ORDER BY KisiID";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbAraGrup.SelectedIndex = 0;   // "Tümü"
            dtpDogumTarihi.MaxDate = DateTime.Today;
            Temizle();
            Listele(TumKayitlarSql);
        }

        // ---------------------------------------------------------------
        // YARDIMCI METOTLAR
        // ---------------------------------------------------------------

        /// <summary>Verilen SELECT sorgusunu çalıştırıp sonucu DataGridView'e aktarır.</summary>
        private int Listele(string sql, params OleDbParameter[] parametreler)
        {
            try
            {
                OleDbDataAdapter da = new OleDbDataAdapter(sql, baglanti);
                da.SelectCommand.Parameters.AddRange(parametreler);
                DataTable dt = new DataTable();
                da.Fill(dt);                       // Fill bağlantıyı kendisi açıp kapatır
                dgvKisiler.DataSource = dt;
                BasliklariAyarla();
                lblDurum.Text = "Toplam kayıt: " + dt.Rows.Count;
                return dt.Rows.Count;
            }
            catch (InvalidOperationException ex)
            {
                // Genellikle "Microsoft.ACE.OLEDB.12.0 sağlayıcısı yerel makinede kayıtlı değil" hatası
                MessageBox.Show("Veritabanı sağlayıcısına ulaşılamadı.\n\n" + ex.Message +
                    "\n\nÇözüm: Microsoft Access Database Engine yüklü olmalı ve proje platformu (x86/x64) " +
                    "yüklü Office/Access sürümüyle aynı olmalıdır.",
                    "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıtlar listelenirken hata oluştu:\n" + ex.Message +
                    "\n\nVeritabanı yolu: " + Application.StartupPath + "\\Rehber.accdb",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return 0;
        }

        private void BasliklariAyarla()
        {
            if (dgvKisiler.Columns.Count == 0) return;
            dgvKisiler.Columns["KisiID"].HeaderText = "ID";
            dgvKisiler.Columns["Eposta"].HeaderText = "E-posta";
            dgvKisiler.Columns["DogumTarihi"].HeaderText = "Doğum Tarihi";
            dgvKisiler.Columns["DogumTarihi"].DefaultCellStyle.Format = "dd.MM.yyyy";
            dgvKisiler.Columns["KisiID"].FillWeight = 35;
            dgvKisiler.Columns["Favori"].FillWeight = 45;
            dgvKisiler.Columns["Eposta"].FillWeight = 170;
            dgvKisiler.Columns["Adres"].FillWeight = 150;
            dgvKisiler.Columns["Telefon"].FillWeight = 110;
            dgvKisiler.ClearSelection();
        }

        /// <summary>INSERT / UPDATE / DELETE komutlarını çalıştırır, etkilenen satır sayısını döndürür.</summary>
        private int KomutCalistir(OleDbCommand komut)
        {
            try
            {
                baglanti.Open();
                return komut.ExecuteNonQuery();
            }
            finally
            {
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
            }
        }

        /// <summary>Form alanlarındaki değerleri komuta parametre olarak ekler (sıra SQL'deki ? sırası ile aynı olmalıdır).</summary>
        private void FormParametreleriniEkle(OleDbCommand komut)
        {
            komut.Parameters.Add("@Ad", OleDbType.VarWChar).Value = txtAd.Text.Trim();
            komut.Parameters.Add("@Soyad", OleDbType.VarWChar).Value = txtSoyad.Text.Trim();
            komut.Parameters.Add("@Telefon", OleDbType.VarWChar).Value = mtbTelefon.Text;
            komut.Parameters.Add("@Eposta", OleDbType.VarWChar).Value = txtEposta.Text.Trim();
            komut.Parameters.Add("@Grup", OleDbType.VarWChar).Value = cmbGrup.Text;
            komut.Parameters.Add("@DogumTarihi", OleDbType.Date).Value = dtpDogumTarihi.Value.Date;
            komut.Parameters.Add("@Adres", OleDbType.VarWChar).Value = txtAdres.Text.Trim();
            komut.Parameters.Add("@Favori", OleDbType.Boolean).Value = chkFavori.Checked;
        }

        /// <summary>Kullanıcı girişlerini kontrol eder. Hata varsa mesaj gösterip false döner.</summary>
        private bool GirisleriKontrolEt()
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text))
                return Uyar("Ad alanı boş bırakılamaz.", txtAd);
            if (string.IsNullOrWhiteSpace(txtSoyad.Text))
                return Uyar("Soyad alanı boş bırakılamaz.", txtSoyad);
            if (!Regex.IsMatch(txtAd.Text.Trim() + txtSoyad.Text.Trim(), @"^[\p{L} ]+$"))
                return Uyar("Ad ve soyad yalnızca harflerden oluşmalıdır.", txtAd);
            if (!mtbTelefon.MaskCompleted)
                return Uyar("Telefon numarasını eksiksiz giriniz. Örnek: (532) 111-2233", mtbTelefon);
            if (txtEposta.Text.Trim() != "" &&
                !Regex.IsMatch(txtEposta.Text.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                return Uyar("Geçerli bir e-posta adresi giriniz. Örnek: ad.soyad@mail.com", txtEposta);
            if (cmbGrup.SelectedIndex < 0)
                return Uyar("Lütfen bir grup seçiniz.", cmbGrup);
            return true;
        }

        private bool Uyar(string mesaj, Control odak)
        {
            MessageBox.Show(mesaj, "Eksik / Hatalı Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            odak.Focus();
            return false;
        }

        /// <summary>Aynı telefon numarası başka bir kişide kayıtlı mı? (haricID: güncellenen kişinin kendisi)</summary>
        private bool TelefonKayitliMi(int haricID)
        {
            OleDbCommand komut = new OleDbCommand(
                "SELECT COUNT(*) FROM Kisiler WHERE Telefon = ? AND KisiID <> ?", baglanti);
            komut.Parameters.Add("@Telefon", OleDbType.VarWChar).Value = mtbTelefon.Text;
            komut.Parameters.Add("@KisiID", OleDbType.Integer).Value = haricID;
            try
            {
                baglanti.Open();
                return Convert.ToInt32(komut.ExecuteScalar()) > 0;
            }
            finally
            {
                baglanti.Close();
            }
        }

        private bool KayitSeciliMi()
        {
            if (txtKisiID.Text == "")
            {
                MessageBox.Show("Lütfen önce tablodan bir kişi seçiniz.", "Seçim Yapılmadı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            return true;
        }

        private void Temizle()
        {
            txtKisiID.Clear();
            txtAd.Clear();
            txtSoyad.Clear();
            mtbTelefon.Clear();
            txtEposta.Clear();
            cmbGrup.SelectedIndex = -1;
            dtpDogumTarihi.Value = DateTime.Today;
            txtAdres.Clear();
            chkFavori.Checked = false;
            txtAra.Clear();
            cmbAraGrup.SelectedIndex = 0;
            dgvKisiler.ClearSelection();
            txtAd.Focus();
        }

        // ---------------------------------------------------------------
        // LİSTELEME
        // ---------------------------------------------------------------
        private void btnListele_Click(object sender, EventArgs e)
        {
            int adet = Listele(TumKayitlarSql);
            lblDurum.Text = "Tüm kayıtlar listelendi. Toplam kayıt: " + adet;
        }

        // ---------------------------------------------------------------
        // DATAGRIDVIEW -> FORM ALANLARI
        // ---------------------------------------------------------------
        private void dgvKisiler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;   // başlık satırına tıklandıysa
            DataGridViewRow satir = dgvKisiler.Rows[e.RowIndex];

            txtKisiID.Text = satir.Cells["KisiID"].Value.ToString();
            txtAd.Text = satir.Cells["Ad"].Value.ToString();
            txtSoyad.Text = satir.Cells["Soyad"].Value.ToString();
            mtbTelefon.Text = satir.Cells["Telefon"].Value.ToString();
            txtEposta.Text = satir.Cells["Eposta"].Value.ToString();
            cmbGrup.SelectedItem = satir.Cells["Grup"].Value.ToString();
            txtAdres.Text = satir.Cells["Adres"].Value.ToString();
            chkFavori.Checked = satir.Cells["Favori"].Value != DBNull.Value &&
                                Convert.ToBoolean(satir.Cells["Favori"].Value);

            object tarih = satir.Cells["DogumTarihi"].Value;
            dtpDogumTarihi.Value = tarih == DBNull.Value ? DateTime.Today : Convert.ToDateTime(tarih);

            lblDurum.Text = "Seçilen kişi: " + txtAd.Text + " " + txtSoyad.Text;
        }

        // ---------------------------------------------------------------
        // EKLEME
        // ---------------------------------------------------------------
        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!GirisleriKontrolEt()) return;
            try
            {
                if (TelefonKayitliMi(0))
                {
                    MessageBox.Show("Bu telefon numarası rehberde zaten kayıtlı.", "Tekrarlanan Kayıt",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                OleDbCommand komut = new OleDbCommand(
                    "INSERT INTO Kisiler (Ad, Soyad, Telefon, Eposta, Grup, DogumTarihi, Adres, Favori) " +
                    "VALUES (?, ?, ?, ?, ?, ?, ?, ?)", baglanti);
                FormParametreleriniEkle(komut);

                if (KomutCalistir(komut) > 0)
                {
                    MessageBox.Show(txtAd.Text + " " + txtSoyad.Text + " rehbere başarıyla eklendi.",
                        "Kayıt Eklendi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Listele(TumKayitlarSql);
                    Temizle();
                }
                else
                {
                    MessageBox.Show("Kayıt eklenemedi.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt eklenirken hata oluştu:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------------------------------------------------------------
        // GÜNCELLEME
        // ---------------------------------------------------------------
        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (!KayitSeciliMi() || !GirisleriKontrolEt()) return;
            int id = Convert.ToInt32(txtKisiID.Text);
            try
            {
                if (TelefonKayitliMi(id))
                {
                    MessageBox.Show("Bu telefon numarası başka bir kişiye ait.", "Tekrarlanan Kayıt",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                OleDbCommand komut = new OleDbCommand(
                    "UPDATE Kisiler SET Ad = ?, Soyad = ?, Telefon = ?, Eposta = ?, Grup = ?, " +
                    "DogumTarihi = ?, Adres = ?, Favori = ? WHERE KisiID = ?", baglanti);
                FormParametreleriniEkle(komut);
                komut.Parameters.Add("@KisiID", OleDbType.Integer).Value = id;

                if (KomutCalistir(komut) > 0)
                {
                    MessageBox.Show("Kişi bilgileri başarıyla güncellendi.", "Kayıt Güncellendi",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Listele(TumKayitlarSql);
                    Temizle();
                }
                else
                {
                    MessageBox.Show("Güncellenecek kayıt bulunamadı. Kayıt silinmiş olabilir.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt güncellenirken hata oluştu:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------------------------------------------------------------
        // SİLME
        // ---------------------------------------------------------------
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (!KayitSeciliMi()) return;

            DialogResult cevap = MessageBox.Show(
                txtAd.Text + " " + txtSoyad.Text + " adlı kişiyi silmek istediğinize emin misiniz?",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes) return;

            try
            {
                OleDbCommand komut = new OleDbCommand("DELETE FROM Kisiler WHERE KisiID = ?", baglanti);
                komut.Parameters.Add("@KisiID", OleDbType.Integer).Value = Convert.ToInt32(txtKisiID.Text);

                if (KomutCalistir(komut) > 0)
                {
                    MessageBox.Show("Kişi rehberden silindi.", "Kayıt Silindi",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Listele(TumKayitlarSql);
                    Temizle();
                }
                else
                {
                    MessageBox.Show("Silinecek kayıt bulunamadı.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt silinirken hata oluştu:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------------------------------------------------------------
        // ARAMA
        // ---------------------------------------------------------------
        private void btnAra_Click(object sender, EventArgs e)
        {
            string ifade = txtAra.Text.Trim();
            bool grupFiltresi = cmbAraGrup.SelectedIndex > 0;   // 0 = "Tümü"

            if (ifade == "" && !grupFiltresi)
            {
                MessageBox.Show("Aramak için bir ifade yazınız veya bir grup seçiniz.", "Arama",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtAra.Focus();
                return;
            }

            string desen = "%" + ifade + "%";
            string sql = "SELECT KisiID, Ad, Soyad, Telefon, Eposta, Grup, DogumTarihi, Adres, Favori FROM Kisiler " +
                         "WHERE (Ad LIKE ? OR Soyad LIKE ? OR Telefon LIKE ? OR Eposta LIKE ? OR Adres LIKE ?)";
            if (grupFiltresi) sql += " AND Grup = ?";
            sql += " ORDER BY Ad, Soyad";

            OleDbParameter[] prm = new OleDbParameter[grupFiltresi ? 6 : 5];
            for (int i = 0; i < 5; i++)
                prm[i] = new OleDbParameter("@p" + i, OleDbType.VarWChar) { Value = desen };
            if (grupFiltresi)
                prm[5] = new OleDbParameter("@Grup", OleDbType.VarWChar) { Value = cmbAraGrup.Text };

            int adet = Listele(sql, prm);
            if (adet == 0)
            {
                MessageBox.Show("Aranan kritere uygun kişi bulunamadı.", "Sonuç Yok",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            lblDurum.Text = "Arama sonucu: " + adet + " kayıt bulundu.";
        }

        private void txtAra_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnAra_Click(sender, e);
                e.SuppressKeyPress = true;
            }
        }

        // ---------------------------------------------------------------
        // TEMİZLEME
        // ---------------------------------------------------------------
        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
            Listele(TumKayitlarSql);
            lblDurum.Text = "Form alanları temizlendi.";
        }
    }
}
