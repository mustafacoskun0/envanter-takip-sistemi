using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace GaziAtolyeApp
{
    public partial class UrunEkleForm : Form
    {
        public UrunEkleForm()
        {
            InitializeComponent();
            KurArayuz();
            this.Load += UrunEkleForm_Load;
        }

        /// <summary>
        /// ComboBox SelectedValue'sundan güvenli int alır (DataRowView dahil).
        /// </summary>
        private int ComboID(ComboBox cmb, string sutunAdi)
        {
            try
            {
                if (cmb == null || cmb.SelectedValue == null) return 0;
                if (cmb.SelectedValue is int) return (int)cmb.SelectedValue;
                if (cmb.SelectedValue is System.Data.DataRowView drv)
                {
                    if (drv.Row.Table.Columns.Contains(sutunAdi))
                        return Convert.ToInt32(drv[sutunAdi]);
                    return 0;
                }
                int parsed;
                if (int.TryParse(cmb.SelectedValue.ToString(), out parsed)) return parsed;
                return 0;
            }
            catch { return 0; }
        }

        private void UrunEkleForm_Load(object sender, EventArgs e)
        {
            try
            {
                // ÖNCE Display/Value, SONRA DataSource (DataRowView hatasını önler)
                cmbKategori.DisplayMember = "KategoriAd";
                cmbKategori.ValueMember = "KategoriID";
                cmbKategori.DataSource = DatabaseHelper.Sorgula(
                    "SELECT KategoriID, KategoriAd FROM Kategoriler ORDER BY KategoriAd");

                cmbBirim.DisplayMember = "BirimAd";
                cmbBirim.ValueMember = "BirimID";
                cmbBirim.DataSource = DatabaseHelper.Sorgula(
                    "SELECT BirimID, BirimAd FROM Birimler ORDER BY BirimID");

                cmbRaf.DisplayMember = "RafAd";
                cmbRaf.ValueMember = "RafID";
                cmbRaf.DataSource = DatabaseHelper.Sorgula(
                    "SELECT RafID, RafAd FROM Raflar ORDER BY RafAd");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Liste yüklenemedi:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string urunAd = txtUrunAd.Text.Trim();

            if (string.IsNullOrEmpty(urunAd))
            {
                MessageBox.Show("Ürün adı boş olamaz.", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUrunAd.Focus();
                return;
            }

            try
            {
                int kid = ComboID(cmbKategori, "KategoriID");
                int bid = ComboID(cmbBirim,    "BirimID");
                int rid = ComboID(cmbRaf,      "RafID");

                if (kid == 0 || bid == 0 || rid == 0)
                {
                    MessageBox.Show("Lütfen kategori, birim ve raf seçiniz.", "Eksik Bilgi",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                int mevcut = (int)numMevcutStok.Value;
                int min = (int)numMinimumStok.Value;
                string aciklama = txtAciklama.Text.Trim();
                string notlar = txtNotlar.Text.Trim();

                DatabaseHelper.Calistir(
                    "INSERT INTO Urunler (UrunAd, Aciklama, KategoriID, BirimID, RafID, " +
                    "MevcutStok, MinimumStok, Notlar) " +
                    "VALUES (@ad, @ac, @kid, @bid, @rid, @mev, @min, @not)",
                    new SqlParameter("@ad",  urunAd),
                    new SqlParameter("@ac",  (object)aciklama ?? DBNull.Value),
                    new SqlParameter("@kid", kid),
                    new SqlParameter("@bid", bid),
                    new SqlParameter("@rid", rid),
                    new SqlParameter("@mev", mevcut),
                    new SqlParameter("@min", min),
                    new SqlParameter("@not", (object)notlar ?? DBNull.Value));

                MessageBox.Show("Ürün başarıyla eklendi.", "Başarılı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ürün eklenemedi:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    

        // === KurArayuz auto-injected ===

        private void KurArayuz()
        {
            Color metinKoyu = Color.FromArgb(33, 37, 41);
            Color metinSoluk = Color.FromArgb(108, 117, 125);

            this.SuspendLayout();

            this.lblBaslik = new Label();
            this.lblBaslik.Text = "Yeni Ürün Ekle";
            this.lblBaslik.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
            this.lblBaslik.ForeColor = metinKoyu;
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Location = new Point(25, 20);

            int yPos = 70;
            int inputWidth = 470;

            // ÜRÜN ADI
            this.lblUrunAd = YeniEtiket("ÜRÜN ADI", 25, yPos, metinSoluk);
            yPos += 22;
            this.txtUrunAd = YeniTextBox(25, yPos, inputWidth);
            this.txtUrunAd.Font = new Font("Segoe UI", 10F);
            yPos += 40;

            // AÇIKLAMA
            this.lblAciklama = YeniEtiket("AÇIKLAMA", 25, yPos, metinSoluk);
            yPos += 22;
            this.txtAciklama = YeniTextBox(25, yPos, inputWidth);
            yPos += 40;

            // Mevcut + Minimum stok yan yana
            this.lblMevcut = YeniEtiket("MEVCUT STOK", 25, yPos, metinSoluk);
            this.lblMinimum = YeniEtiket("MİNİMUM STOK", 270, yPos, metinSoluk);
            yPos += 22;
            this.numMevcutStok = new NumericUpDown();
            this.numMevcutStok.Location = new Point(25, yPos);
            this.numMevcutStok.Size = new Size(220, 28);
            this.numMevcutStok.Font = new Font("Segoe UI", 10F);
            this.numMevcutStok.Maximum = 999999;
            this.numMevcutStok.Minimum = 0;
            this.numMevcutStok.Value = 0;

            this.numMinimumStok = new NumericUpDown();
            this.numMinimumStok.Location = new Point(270, yPos);
            this.numMinimumStok.Size = new Size(220, 28);
            this.numMinimumStok.Font = new Font("Segoe UI", 10F);
            this.numMinimumStok.Maximum = 99999;
            this.numMinimumStok.Minimum = 0;
            this.numMinimumStok.Value = 5;
            yPos += 45;

            // Birim + Kategori yan yana
            this.lblBirim = YeniEtiket("BİRİM", 25, yPos, metinSoluk);
            this.lblKategori = YeniEtiket("KATEGORİ", 270, yPos, metinSoluk);
            yPos += 22;
            this.cmbBirim = new ComboBox();
            this.cmbBirim.Location = new Point(25, yPos);
            this.cmbBirim.Size = new Size(220, 28);
            this.cmbBirim.Font = new Font("Segoe UI", 10F);
            this.cmbBirim.DropDownStyle = ComboBoxStyle.DropDownList;

            this.cmbKategori = new ComboBox();
            this.cmbKategori.Location = new Point(270, yPos);
            this.cmbKategori.Size = new Size(220, 28);
            this.cmbKategori.Font = new Font("Segoe UI", 10F);
            this.cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            yPos += 45;

            // RAF
            this.lblRaf = YeniEtiket("RAF / KONUM", 25, yPos, metinSoluk);
            yPos += 22;
            this.cmbRaf = new ComboBox();
            this.cmbRaf.Location = new Point(25, yPos);
            this.cmbRaf.Size = new Size(inputWidth, 28);
            this.cmbRaf.Font = new Font("Segoe UI", 10F);
            this.cmbRaf.DropDownStyle = ComboBoxStyle.DropDownList;
            yPos += 45;

            // NOTLAR
            this.lblNotlar = YeniEtiket("NOTLAR (isteğe bağlı)", 25, yPos, metinSoluk);
            yPos += 22;
            this.txtNotlar = YeniTextBox(25, yPos, inputWidth);
            yPos += 50;

            // İPTAL
            this.btnIptal = new Button();
            this.btnIptal.Text = "İptal";
            this.btnIptal.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.btnIptal.BackColor = Color.FromArgb(220, 220, 220);
            this.btnIptal.ForeColor = metinKoyu;
            this.btnIptal.FlatStyle = FlatStyle.Flat;
            this.btnIptal.Location = new Point(275, yPos);
            this.btnIptal.Size = new Size(100, 38);
            this.btnIptal.Cursor = Cursors.Hand;
            this.btnIptal.FlatAppearance.BorderSize = 0;
            this.btnIptal.Click += btnIptal_Click;

            // KAYDET
            this.btnKaydet = new Button();
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.btnKaydet.BackColor = Color.FromArgb(0, 123, 255);
            this.btnKaydet.ForeColor = Color.White;
            this.btnKaydet.FlatStyle = FlatStyle.Flat;
            this.btnKaydet.Location = new Point(385, yPos);
            this.btnKaydet.Size = new Size(105, 38);
            this.btnKaydet.Cursor = Cursors.Hand;
            this.btnKaydet.FlatAppearance.BorderSize = 0;
            this.btnKaydet.Click += btnKaydet_Click;

            this.Controls.AddRange(new Control[] {
                lblBaslik, lblUrunAd, txtUrunAd, lblAciklama, txtAciklama,
                lblMevcut, lblMinimum, numMevcutStok, numMinimumStok,
                lblBirim, lblKategori, cmbBirim, cmbKategori,
                lblRaf, cmbRaf, lblNotlar, txtNotlar,
                btnIptal, btnKaydet
            });

            this.AcceptButton = this.btnKaydet;
            this.CancelButton = this.btnIptal;
            this.ResumeLayout(false);
        }

        private Label YeniEtiket(string text, int x, int y, Color color)
        {
            var l = new Label();
            l.Text = text;
            l.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            l.ForeColor = color;
            l.AutoSize = true;
            l.Location = new Point(x, y);
            return l;
        }

        private TextBox YeniTextBox(int x, int y, int width)
        {
            var t = new TextBox();
            t.Location = new Point(x, y);
            t.Size = new Size(width, 28);
            t.Font = new Font("Segoe UI", 9.5F);
            t.BorderStyle = BorderStyle.FixedSingle;
            return t;
        }
    }
}
