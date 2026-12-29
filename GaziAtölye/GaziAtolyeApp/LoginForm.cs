using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace GaziAtolyeApp
{
    public partial class LoginForm : Form
    {
        // Paint handler'ları için paş çizgi rengi
        private readonly Color _cizgi = Color.FromArgb(222, 226, 230);

        public LoginForm()
        {
            InitializeComponent();
            KurArayuz();
        }

        // ============================================================
        // Tüm arayüz buradan kurulur. Designer parser dokunmaz.
        // ============================================================
        private void KurArayuz()
        {
            Color anaRenk         = Color.FromArgb(220, 53, 69);
            Color yesilButon      = Color.FromArgb(40, 167, 69);
            Color yesilButonHover = Color.FromArgb(33, 136, 56);
            Color maviButon       = Color.FromArgb(0, 123, 255);
            Color metinKoyu       = Color.FromArgb(33, 37, 41);
            Color metinSoluk      = Color.FromArgb(108, 117, 125);
            Color arkaSoluk       = Color.FromArgb(248, 249, 250);

            this.SuspendLayout();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 9.5F);

            // Üst Panel
            this.pnlUst = new Panel();
            this.pnlUst.Dock = DockStyle.Top;
            this.pnlUst.Height = 130;
            this.pnlUst.BackColor = Color.White;
            this.pnlUst.Paint += PnlUst_Paint;

            // Sol logo — Gazi Üniversitesi
            this.picGazi = new PictureBox();
            this.picGazi.Size = new Size(90, 90);
            this.picGazi.Location = new Point(20, 20);
            this.picGazi.SizeMode = PictureBoxSizeMode.Zoom;
            this.picGazi.BackColor = Color.Transparent;
            try {
                string yol = System.IO.Path.Combine(
                    System.IO.Path.GetDirectoryName(
                        System.Reflection.Assembly.GetExecutingAssembly().Location),
                    "Resources", "logo_gazi.jpg");
                this.picGazi.Image = Image.FromFile(yol);
            } catch { }

            // Sağ logo — Milli Teknoloji Atölyeleri
            this.picMilli = new PictureBox();
            this.picMilli.Size = new Size(90, 90);
            this.picMilli.Location = new Point(780, 20);
            this.picMilli.SizeMode = PictureBoxSizeMode.Zoom;
            this.picMilli.BackColor = Color.Transparent;
            try {
                string yol = System.IO.Path.Combine(
                    System.IO.Path.GetDirectoryName(
                        System.Reflection.Assembly.GetExecutingAssembly().Location),
                    "Resources", "logo_milli.jpg");
                this.picMilli.Image = Image.FromFile(yol);
            } catch { }

            // Başlık ve alt başlık: logolar arasında tam ortalı
            // Form genişliği 900, sol logo 20-110, sağ logo 780-870
            // Orta alan: 120 ile 780 arası = 660px genişlik
            int ortaBaslangic = 120;
            int ortaGenislik  = 660; // 780 - 120

            this.lblBaslik = new Label();
            this.lblBaslik.Text = "Gazi Milli Teknoloji Atölyesi Girişi";
            this.lblBaslik.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
            this.lblBaslik.ForeColor = metinKoyu;
            this.lblBaslik.AutoSize = false;
            this.lblBaslik.Size = new Size(ortaGenislik, 40);
            this.lblBaslik.Location = new Point(ortaBaslangic, 28);
            this.lblBaslik.TextAlign = ContentAlignment.MiddleCenter;

            this.lblAltBaslik = new Label();
            this.lblAltBaslik.Text = "Atölye İmkanlarını Görüntüle veya Yönetici Girişi Yapın";
            this.lblAltBaslik.Font = new Font("Segoe UI", 10F);
            this.lblAltBaslik.ForeColor = metinSoluk;
            this.lblAltBaslik.AutoSize = false;
            this.lblAltBaslik.Size = new Size(ortaGenislik, 24);
            this.lblAltBaslik.Location = new Point(ortaBaslangic, 76);
            this.lblAltBaslik.TextAlign = ContentAlignment.MiddleCenter;

            this.pnlUst.Controls.Add(this.picGazi);
            this.pnlUst.Controls.Add(this.picMilli);
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Controls.Add(this.lblAltBaslik);

            // Sol Panel — Ziyaretçi
            this.pnlSol = new Panel();
            this.pnlSol.Location = new Point(40, 160);
            this.pnlSol.Size = new Size(380, 340);
            this.pnlSol.BackColor = arkaSoluk;
            this.pnlSol.Paint += PnlSol_Paint;

            this.lblZiyaretciBaslik = new Label();
            this.lblZiyaretciBaslik.Text = "Ziyaretçi Erişimi";
            this.lblZiyaretciBaslik.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
            this.lblZiyaretciBaslik.ForeColor = metinKoyu;
            this.lblZiyaretciBaslik.AutoSize = true;
            this.lblZiyaretciBaslik.Location = new Point(30, 30);

            this.btnZiyaretci = new Button();
            this.btnZiyaretci.Text = "👁  Atölye İmkanlarını Gör";
            this.btnZiyaretci.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            this.btnZiyaretci.BackColor = yesilButon;
            this.btnZiyaretci.ForeColor = Color.White;
            this.btnZiyaretci.FlatStyle = FlatStyle.Flat;
            this.btnZiyaretci.FlatAppearance.BorderSize = 0;
            this.btnZiyaretci.FlatAppearance.MouseOverBackColor = yesilButonHover;
            this.btnZiyaretci.Location = new Point(30, 110);
            this.btnZiyaretci.Size = new Size(320, 70);
            this.btnZiyaretci.Cursor = Cursors.Hand;
            this.btnZiyaretci.Click += btnZiyaretci_Click;

            this.lblZiyaretciAciklama = new Label();
            this.lblZiyaretciAciklama.Text =
                "Ziyaretçiler sadece cihazları ve\ngenel bilgileri görüntüleyebilir.\n\n" +
                "• Ürün listesini görüntüleme\n• Arama ve filtreleme\n• Stok durumu inceleme";
            this.lblZiyaretciAciklama.Font = new Font("Segoe UI", 9.5F);
            this.lblZiyaretciAciklama.ForeColor = metinSoluk;
            this.lblZiyaretciAciklama.Location = new Point(30, 200);
            this.lblZiyaretciAciklama.Size = new Size(320, 130);

            this.pnlSol.Controls.Add(this.lblZiyaretciBaslik);
            this.pnlSol.Controls.Add(this.btnZiyaretci);
            this.pnlSol.Controls.Add(this.lblZiyaretciAciklama);

            // Sağ Panel — Yönetici
            this.pnlSag = new Panel();
            this.pnlSag.Location = new Point(460, 160);
            this.pnlSag.Size = new Size(400, 340);
            this.pnlSag.BackColor = Color.White;
            this.pnlSag.Paint += PnlSag_Paint;

            this.lblYoneticiBaslik = new Label();
            this.lblYoneticiBaslik.Text = "Yönetici Girişi";
            this.lblYoneticiBaslik.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
            this.lblYoneticiBaslik.ForeColor = metinKoyu;
            this.lblYoneticiBaslik.AutoSize = true;
            this.lblYoneticiBaslik.Location = new Point(30, 30);

            this.lblKullaniciAdi = new Label();
            this.lblKullaniciAdi.Text = "👤  Kullanıcı Adı";
            this.lblKullaniciAdi.Font = new Font("Segoe UI", 10F);
            this.lblKullaniciAdi.ForeColor = metinKoyu;
            this.lblKullaniciAdi.AutoSize = true;
            this.lblKullaniciAdi.Location = new Point(30, 90);

            this.txtKullaniciAdi = new TextBox();
            this.txtKullaniciAdi.Font = new Font("Segoe UI", 11F);
            this.txtKullaniciAdi.Location = new Point(30, 115);
            this.txtKullaniciAdi.Size = new Size(340, 30);
            this.txtKullaniciAdi.BorderStyle = BorderStyle.FixedSingle;

            this.lblSifre = new Label();
            this.lblSifre.Text = "🔒  Şifre";
            this.lblSifre.Font = new Font("Segoe UI", 10F);
            this.lblSifre.ForeColor = metinKoyu;
            this.lblSifre.AutoSize = true;
            this.lblSifre.Location = new Point(30, 160);

            this.txtSifre = new TextBox();
            this.txtSifre.Font = new Font("Segoe UI", 11F);
            this.txtSifre.Location = new Point(30, 185);
            this.txtSifre.Size = new Size(340, 30);
            this.txtSifre.BorderStyle = BorderStyle.FixedSingle;
            this.txtSifre.UseSystemPasswordChar = true;
            this.txtSifre.KeyDown += txtSifre_KeyDown;

            this.lnkSifreUnuttum = new LinkLabel();
            this.lnkSifreUnuttum.Text = "Şifremi Unuttum";
            this.lnkSifreUnuttum.Font = new Font("Segoe UI", 9F);
            this.lnkSifreUnuttum.LinkColor = maviButon;
            this.lnkSifreUnuttum.AutoSize = true;
            this.lnkSifreUnuttum.Location = new Point(280, 220);
            this.lnkSifreUnuttum.LinkClicked += lnkSifreUnuttum_LinkClicked;

            this.btnGirisYap = new Button();
            this.btnGirisYap.Text = "Giriş Yap";
            this.btnGirisYap.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            this.btnGirisYap.BackColor = maviButon;
            this.btnGirisYap.ForeColor = Color.White;
            this.btnGirisYap.FlatStyle = FlatStyle.Flat;
            this.btnGirisYap.FlatAppearance.BorderSize = 0;
            this.btnGirisYap.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 105, 217);
            this.btnGirisYap.Location = new Point(30, 260);
            this.btnGirisYap.Size = new Size(340, 50);
            this.btnGirisYap.Cursor = Cursors.Hand;
            this.btnGirisYap.Click += btnGirisYap_Click;

            this.pnlSag.Controls.Add(this.lblYoneticiBaslik);
            this.pnlSag.Controls.Add(this.lblKullaniciAdi);
            this.pnlSag.Controls.Add(this.txtKullaniciAdi);
            this.pnlSag.Controls.Add(this.lblSifre);
            this.pnlSag.Controls.Add(this.txtSifre);
            this.pnlSag.Controls.Add(this.lnkSifreUnuttum);
            this.pnlSag.Controls.Add(this.btnGirisYap);

            // Alt yazı
            this.lblGazi = new Label();
            this.lblGazi.Text = "Gazi Milli Teknoloji Atölyesi  ·  BMT-110 Projesi";
            this.lblGazi.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            this.lblGazi.ForeColor = metinSoluk;
            this.lblGazi.AutoSize = true;
            this.lblGazi.Location = new Point(295, 525);

            this.Controls.Add(this.pnlUst);
            this.Controls.Add(this.pnlSol);
            this.Controls.Add(this.pnlSag);
            this.Controls.Add(this.lblGazi);

            this.AcceptButton = this.btnGirisYap;
            this.ResumeLayout(false);
        }

        private void PnlUst_Paint(object sender, PaintEventArgs e)
        {
            using (var pen = new Pen(_cizgi, 1))
                e.Graphics.DrawLine(pen, 0, this.pnlUst.Height - 1,
                                          this.pnlUst.Width, this.pnlUst.Height - 1);
        }

        private void PnlSol_Paint(object sender, PaintEventArgs e)
        {
            using (var pen = new Pen(_cizgi, 1))
                e.Graphics.DrawRectangle(pen, 0, 0,
                    this.pnlSol.Width - 1, this.pnlSol.Height - 1);
        }

        private void PnlSag_Paint(object sender, PaintEventArgs e)
        {
            using (var pen = new Pen(_cizgi, 1))
                e.Graphics.DrawRectangle(pen, 0, 0,
                    this.pnlSag.Width - 1, this.pnlSag.Height - 1);
        }

        /// <summary>
        /// Ziyaretçi olarak giriş - şifre gerektirmez, sadece görüntüleme yetkisi.
        /// </summary>
        private void btnZiyaretci_Click(object sender, EventArgs e)
        {
            KullaniciSession.ZiyaretciYap();
            AcAnaForm();
        }

        /// <summary>
        /// Yönetici girişi - kullanıcı adı + şifre ile doğrulama.
        /// sp_KullaniciGiris stored procedure'ı çağrılır.
        /// </summary>
        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text;

            if (string.IsNullOrEmpty(kullaniciAdi) || string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifre giriniz.",
                    "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var dt = DatabaseHelper.ProsedurCalistir("sp_KullaniciGiris",
                    new SqlParameter("@KullaniciAdi", SqlDbType.NVarChar, 50) { Value = kullaniciAdi },
                    new SqlParameter("@Sifre",        SqlDbType.NVarChar, 100) { Value = sifre });

                if (dt.Rows.Count > 0)
                {
                    var row = dt.Rows[0];
                    KullaniciSession.GirisYap(
                        Convert.ToInt32(row["KullaniciID"]),
                        row["KullaniciAdi"].ToString(),
                        row["AdSoyad"].ToString(),
                        row["Rol"].ToString());

                    AcAnaForm();
                }
                else
                {
                    MessageBox.Show("Kullanıcı adı veya şifre hatalı!",
                        "Giriş Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtSifre.Clear();
                    txtSifre.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Giriş sırasında bir hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lnkSifreUnuttum_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show(
                "Şifrenizi unuttuysanız sistem yöneticisi ile iletişime geçiniz.\n\n" +
                "E-posta: hayrimustafacoskun@gmail.com",
                "Şifremi Unuttum", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void AcAnaForm()
        {
            this.Hide();
            var ana = new AnaForm();
            ana.FormClosed += (s, ev) =>
            {
                // AnaForm kapandığında LoginForm hâlâ gizliyse (Girişe Dön ile dönülmedi) uygulamayı kapat
                if (!this.Visible)
                    this.Close();
            };
            ana.Show();
        }

        // Enter tuşuyla giriş yapma
        private void txtSifre_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnGirisYap_Click(sender, e);
                e.SuppressKeyPress = true;
            }
        }
    }
}
