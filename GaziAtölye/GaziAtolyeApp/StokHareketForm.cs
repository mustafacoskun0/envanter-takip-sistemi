using System;
using System.Drawing;
using System.Windows.Forms;

namespace GaziAtolyeApp
{
    public partial class StokHareketForm : Form
    {
        private readonly int _urunID;
        private readonly string _urunAd;
        private readonly int _mevcutStok;

        public StokHareketForm(int urunID, string urunAd, int mevcutStok)
        {
            InitializeComponent();
            KurArayuz();
            _urunID = urunID;
            _urunAd = urunAd;
            _mevcutStok = mevcutStok;

            lblUrunBilgi.Text = $"Ürün: {urunAd}";
            lblMevcutStok.Text = $"Mevcut Stok: {mevcutStok}";
            rbGiris.Checked = true;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            int miktar = (int)numMiktar.Value;
            if (miktar <= 0)
            {
                MessageBox.Show("Miktar 0'dan büyük olmalıdır.", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string hareketTipi = rbGiris.Checked ? "Giris" : "Cikis";

            if (hareketTipi == "Cikis" && miktar > _mevcutStok)
            {
                MessageBox.Show(
                    $"Yetersiz stok!\nMevcut: {_mevcutStok}, Çıkış istenen: {miktar}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DatabaseHelper.StokHareketi(
                    _urunID,
                    KullaniciSession.KullaniciID,
                    hareketTipi,
                    miktar,
                    txtAciklama.Text.Trim());

                MessageBox.Show("Stok hareketi başarıyla kaydedildi.", "Başarılı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("İşlem başarısız:\n" + ex.Message,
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
            this.lblBaslik.Text = "Stok Giriş / Çıkış";
            this.lblBaslik.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
            this.lblBaslik.ForeColor = metinKoyu;
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Location = new Point(25, 20);

            this.lblUrunBilgi = new Label();
            this.lblUrunBilgi.Text = "Ürün: -";
            this.lblUrunBilgi.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblUrunBilgi.ForeColor = metinKoyu;
            this.lblUrunBilgi.AutoSize = true;
            this.lblUrunBilgi.Location = new Point(25, 65);

            this.lblMevcutStok = new Label();
            this.lblMevcutStok.Text = "Mevcut Stok: 0";
            this.lblMevcutStok.Font = new Font("Segoe UI", 9.5F);
            this.lblMevcutStok.ForeColor = metinSoluk;
            this.lblMevcutStok.AutoSize = true;
            this.lblMevcutStok.Location = new Point(25, 92);

            this.grpHareketTipi = new GroupBox();
            this.grpHareketTipi.Text = "Hareket Tipi";
            this.grpHareketTipi.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            this.grpHareketTipi.Location = new Point(25, 130);
            this.grpHareketTipi.Size = new Size(390, 70);

            this.rbGiris = new RadioButton();
            this.rbGiris.Text = "⬇ Stok Girişi (depoya gelen)";
            this.rbGiris.Font = new Font("Segoe UI", 10F);
            this.rbGiris.ForeColor = Color.FromArgb(40, 167, 69);
            this.rbGiris.Location = new Point(20, 30);
            this.rbGiris.AutoSize = true;
            this.rbGiris.Checked = true;

            this.rbCikis = new RadioButton();
            this.rbCikis.Text = "⬆ Stok Çıkışı (kullanılan)";
            this.rbCikis.Font = new Font("Segoe UI", 10F);
            this.rbCikis.ForeColor = Color.FromArgb(220, 53, 69);
            this.rbCikis.Location = new Point(220, 30);
            this.rbCikis.AutoSize = true;

            this.grpHareketTipi.Controls.Add(this.rbGiris);
            this.grpHareketTipi.Controls.Add(this.rbCikis);

            this.lblMiktar = new Label();
            this.lblMiktar.Text = "MİKTAR";
            this.lblMiktar.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            this.lblMiktar.ForeColor = metinSoluk;
            this.lblMiktar.AutoSize = true;
            this.lblMiktar.Location = new Point(25, 215);

            this.numMiktar = new NumericUpDown();
            this.numMiktar.Location = new Point(25, 238);
            this.numMiktar.Size = new Size(390, 30);
            this.numMiktar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.numMiktar.Minimum = 1;
            this.numMiktar.Maximum = 99999;
            this.numMiktar.Value = 1;

            this.lblAciklama = new Label();
            this.lblAciklama.Text = "AÇIKLAMA (isteğe bağlı)";
            this.lblAciklama.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            this.lblAciklama.ForeColor = metinSoluk;
            this.lblAciklama.AutoSize = true;
            this.lblAciklama.Location = new Point(25, 280);

            this.txtAciklama = new TextBox();
            this.txtAciklama.Location = new Point(25, 303);
            this.txtAciklama.Size = new Size(390, 26);
            this.txtAciklama.Font = new Font("Segoe UI", 9.5F);
            this.txtAciklama.BorderStyle = BorderStyle.FixedSingle;

            this.btnIptal = new Button();
            this.btnIptal.Text = "İptal";
            this.btnIptal.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.btnIptal.BackColor = Color.FromArgb(220, 220, 220);
            this.btnIptal.ForeColor = metinKoyu;
            this.btnIptal.FlatStyle = FlatStyle.Flat;
            this.btnIptal.Location = new Point(190, 355);
            this.btnIptal.Size = new Size(100, 38);
            this.btnIptal.Cursor = Cursors.Hand;
            this.btnIptal.FlatAppearance.BorderSize = 0;
            this.btnIptal.Click += btnIptal_Click;

            this.btnKaydet = new Button();
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.btnKaydet.BackColor = Color.FromArgb(0, 123, 255);
            this.btnKaydet.ForeColor = Color.White;
            this.btnKaydet.FlatStyle = FlatStyle.Flat;
            this.btnKaydet.Location = new Point(300, 355);
            this.btnKaydet.Size = new Size(115, 38);
            this.btnKaydet.Cursor = Cursors.Hand;
            this.btnKaydet.FlatAppearance.BorderSize = 0;
            this.btnKaydet.Click += btnKaydet_Click;

            this.Controls.AddRange(new Control[] {
                lblBaslik, lblUrunBilgi, lblMevcutStok,
                grpHareketTipi, lblMiktar, numMiktar,
                lblAciklama, txtAciklama, btnIptal, btnKaydet
            });

            this.AcceptButton = btnKaydet;
            this.CancelButton = btnIptal;
            this.ResumeLayout(false);
        }
    }
}
