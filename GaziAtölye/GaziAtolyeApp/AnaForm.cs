using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace GaziAtolyeApp
{
    public partial class AnaForm : Form
    {
        private DataTable kategoriler;
        private DataTable raflar;

        public AnaForm()
        {
            try
            {
                InitializeComponent();
                KurArayuz();
                this.Load += AnaForm_Load;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ana form oluşturulurken hata:\n\n" + ex.Message +
                    "\n\nTip: " + ex.GetType().Name +
                    "\n\nDetay:\n" + ex.StackTrace,
                    "Constructor Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ============================================================
        // KurArayuz - tüm UI buradan kurulur. Designer parser dokunmaz.
        // ============================================================
        private void KurArayuz()
        {
            // Renkler
            Color anaRenk     = Color.FromArgb(220, 53, 69);
            Color metinKoyu   = Color.FromArgb(33, 37, 41);
            Color metinSoluk  = Color.FromArgb(108, 117, 125);
            Color arkaPlan    = Color.FromArgb(248, 249, 250);
            Color cizgi       = Color.FromArgb(222, 226, 230);
            Color yesil       = Color.FromArgb(40, 167, 69);
            Color maviButon   = Color.FromArgb(0, 123, 255);

            this.SuspendLayout();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1100, 650);
            this.BackColor = arkaPlan;
            this.Font = new Font("Segoe UI", 9.5F);
            this.WindowState = FormWindowState.Maximized;

            // ====== ÜST BAŞLIK ŞERİDİ ======
            this.pnlUst = new Panel();
            this.pnlUst.Dock = DockStyle.Top;
            this.pnlUst.Height = 60;
            this.pnlUst.BackColor = anaRenk;

            this.lblBaslik = new Label();
            this.lblBaslik.Text = "🔧  Gazi Milli Teknoloji Atölyesi - Envanter Yönetim Sistemi";
            this.lblBaslik.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            this.lblBaslik.ForeColor = Color.White;
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Location = new Point(20, 18);

            this.lblKullaniciBilgi = new Label();
            this.lblKullaniciBilgi.Text = "Kullanıcı";
            this.lblKullaniciBilgi.Font = new Font("Segoe UI", 10F);
            this.lblKullaniciBilgi.ForeColor = Color.White;
            this.lblKullaniciBilgi.AutoSize = true;
            this.lblKullaniciBilgi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblKullaniciBilgi.Location = new Point(900, 21);

            this.btnCikis = new Button();
            this.btnCikis.Text = "⎋ Çıkış";
            this.btnCikis.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            this.btnCikis.BackColor = Color.FromArgb(180, 30, 45);
            this.btnCikis.ForeColor = Color.White;
            this.btnCikis.FlatStyle = FlatStyle.Flat;
            this.btnCikis.Size = new Size(85, 32);
            this.btnCikis.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnCikis.Cursor = Cursors.Hand;
            this.btnCikis.FlatAppearance.BorderSize = 0;
            this.btnCikis.Click += btnCikis_Click;

            this.btnGiriseDon = new Button();
            this.btnGiriseDon.Text = "← Giriş Ekranına Geri Dön";
            this.btnGiriseDon.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            this.btnGiriseDon.BackColor = Color.FromArgb(70, 70, 100);
            this.btnGiriseDon.ForeColor = Color.White;
            this.btnGiriseDon.FlatStyle = FlatStyle.Flat;
            this.btnGiriseDon.Size = new Size(185, 32);
            this.btnGiriseDon.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnGiriseDon.Cursor = Cursors.Hand;
            this.btnGiriseDon.FlatAppearance.BorderSize = 0;
            this.btnGiriseDon.Click += btnGiriseDon_Click;

            // Resize eventinde sağa dayalı konumlar hesaplanır
            this.pnlUst.Resize += (s, ev) =>
            {
                int sag = this.pnlUst.Width;
                this.btnCikis.Location    = new Point(sag - 95,  14);
                this.btnGiriseDon.Location = new Point(sag - 290, 14);
                this.lblKullaniciBilgi.Location = new Point(sag - 490, 21);
            };

            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Controls.Add(this.lblKullaniciBilgi);
            this.pnlUst.Controls.Add(this.btnCikis);
            this.pnlUst.Controls.Add(this.btnGiriseDon);

            this.lblZiyaretciUyari = new Label();
            this.lblZiyaretciUyari.Text = "ℹ Ziyaretçi modundasınız - Sadece görüntüleme yetkiniz var. Düzenleme için Yönetici girişi yapın.";
            this.lblZiyaretciUyari.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            this.lblZiyaretciUyari.ForeColor = Color.FromArgb(13, 110, 253);
            this.lblZiyaretciUyari.BackColor = Color.FromArgb(207, 226, 255);
            this.lblZiyaretciUyari.Dock = DockStyle.Top;
            this.lblZiyaretciUyari.Height = 30;
            this.lblZiyaretciUyari.TextAlign = ContentAlignment.MiddleCenter;
            this.lblZiyaretciUyari.Visible = false;

            // ====== ÖZET KARTLARI ======
            this.pnlOzet = new Panel();
            this.pnlOzet.Dock = DockStyle.Top;
            this.pnlOzet.Height = 110;
            this.pnlOzet.BackColor = arkaPlan;
            this.pnlOzet.Padding = new Padding(20, 15, 20, 10);

            // KART 1 - Toplam Ürün
            this.kartToplam = new Panel();
            this.kartToplam.Size = new Size(270, 80);
            this.kartToplam.BackColor = arkaPlan;
            this.kartToplam.BorderStyle = BorderStyle.FixedSingle;
            this.kartToplam.Location = new Point(20, 15);
            this.kartToplam.Cursor = Cursors.Hand;
            this.kartToplam.Click += (s, e) => KartFiltrele(null);
            this.lblToplamUrunBaslik = new Label();
            this.lblToplamUrunBaslik.Text = "TOPLAM ÜRÜN";
            this.lblToplamUrunBaslik.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            this.lblToplamUrunBaslik.ForeColor = metinKoyu;
            this.lblToplamUrunBaslik.AutoSize = true;
            this.lblToplamUrunBaslik.Location = new Point(15, 12);
            this.lblToplamUrunBaslik.Cursor = Cursors.Hand;
            this.lblToplamUrunBaslik.Click += (s, e) => KartFiltrele(null);
            this.lblToplamUrun = new Label();
            this.lblToplamUrun.Text = "0";
            this.lblToplamUrun.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            this.lblToplamUrun.ForeColor = metinKoyu;
            this.lblToplamUrun.AutoSize = true;
            this.lblToplamUrun.Location = new Point(15, 30);
            this.lblToplamUrun.Cursor = Cursors.Hand;
            this.lblToplamUrun.Click += (s, e) => KartFiltrele(null);
            this.kartToplam.Controls.Add(this.lblToplamUrunBaslik);
            this.kartToplam.Controls.Add(this.lblToplamUrun);

            // KART 2 - Kritik Stok
            this.kartKritik = new Panel();
            this.kartKritik.Size = new Size(270, 80);
            this.kartKritik.BackColor = arkaPlan;
            this.kartKritik.BorderStyle = BorderStyle.FixedSingle;
            this.kartKritik.Location = new Point(310, 15);
            this.kartKritik.Cursor = Cursors.Hand;
            this.kartKritik.Click += (s, e) => KartFiltrele("Kritik");
            this.lblKritikBaslik = new Label();
            this.lblKritikBaslik.Text = "KRİTİK STOK";
            this.lblKritikBaslik.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            this.lblKritikBaslik.ForeColor = Color.FromArgb(220, 53, 69);
            this.lblKritikBaslik.AutoSize = true;
            this.lblKritikBaslik.Location = new Point(15, 12);
            this.lblKritikBaslik.Cursor = Cursors.Hand;
            this.lblKritikBaslik.Click += (s, e) => KartFiltrele("Kritik");
            this.lblKritikUrun = new Label();
            this.lblKritikUrun.Text = "0";
            this.lblKritikUrun.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            this.lblKritikUrun.ForeColor = Color.FromArgb(220, 53, 69);
            this.lblKritikUrun.AutoSize = true;
            this.lblKritikUrun.Location = new Point(15, 30);
            this.lblKritikUrun.Cursor = Cursors.Hand;
            this.lblKritikUrun.Click += (s, e) => KartFiltrele("Kritik");
            this.kartKritik.Controls.Add(this.lblKritikBaslik);
            this.kartKritik.Controls.Add(this.lblKritikUrun);

            // KART 3 - Az Stok
            this.kartAz = new Panel();
            this.kartAz.Size = new Size(270, 80);
            this.kartAz.BackColor = arkaPlan;
            this.kartAz.BorderStyle = BorderStyle.FixedSingle;
            this.kartAz.Location = new Point(600, 15);
            this.kartAz.Cursor = Cursors.Hand;
            this.kartAz.Click += (s, e) => KartFiltrele("Az");
            this.lblAzBaslik = new Label();
            this.lblAzBaslik.Text = "AZ STOK";
            this.lblAzBaslik.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            this.lblAzBaslik.ForeColor = Color.FromArgb(255, 140, 0);
            this.lblAzBaslik.AutoSize = true;
            this.lblAzBaslik.Location = new Point(15, 12);
            this.lblAzBaslik.Cursor = Cursors.Hand;
            this.lblAzBaslik.Click += (s, e) => KartFiltrele("Az");
            this.lblAzUrun = new Label();
            this.lblAzUrun.Text = "0";
            this.lblAzUrun.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            this.lblAzUrun.ForeColor = Color.FromArgb(255, 140, 0);
            this.lblAzUrun.AutoSize = true;
            this.lblAzUrun.Location = new Point(15, 30);
            this.lblAzUrun.Cursor = Cursors.Hand;
            this.lblAzUrun.Click += (s, e) => KartFiltrele("Az");
            this.kartAz.Controls.Add(this.lblAzBaslik);
            this.kartAz.Controls.Add(this.lblAzUrun);

            // KART 4 - Yeterli Stok
            this.kartYeterli = new Panel();
            this.kartYeterli.Size = new Size(270, 80);
            this.kartYeterli.BackColor = arkaPlan;
            this.kartYeterli.BorderStyle = BorderStyle.FixedSingle;
            this.kartYeterli.Location = new Point(890, 15);
            this.kartYeterli.Cursor = Cursors.Hand;
            this.kartYeterli.Click += (s, e) => KartFiltrele("Yeterli");
            this.lblYeterliBaslik = new Label();
            this.lblYeterliBaslik.Text = "YETERLİ STOK";
            this.lblYeterliBaslik.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            this.lblYeterliBaslik.ForeColor = yesil;
            this.lblYeterliBaslik.AutoSize = true;
            this.lblYeterliBaslik.Location = new Point(15, 12);
            this.lblYeterliBaslik.Cursor = Cursors.Hand;
            this.lblYeterliBaslik.Click += (s, e) => KartFiltrele("Yeterli");
            this.lblYeterliUrun = new Label();
            this.lblYeterliUrun.Text = "0";
            this.lblYeterliUrun.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            this.lblYeterliUrun.ForeColor = yesil;
            this.lblYeterliUrun.AutoSize = true;
            this.lblYeterliUrun.Location = new Point(15, 30);
            this.lblYeterliUrun.Cursor = Cursors.Hand;
            this.lblYeterliUrun.Click += (s, e) => KartFiltrele("Yeterli");
            this.kartYeterli.Controls.Add(this.lblYeterliBaslik);
            this.kartYeterli.Controls.Add(this.lblYeterliUrun);

            this.pnlOzet.Controls.Add(this.kartToplam);
            this.pnlOzet.Controls.Add(this.kartKritik);
            this.pnlOzet.Controls.Add(this.kartAz);
            this.pnlOzet.Controls.Add(this.kartYeterli);

            // ====== ARAÇ ÇUBUĞU ======
            this.pnlAraclar = new Panel();
            this.pnlAraclar.Dock = DockStyle.Top;
            this.pnlAraclar.Height = 75;
            this.pnlAraclar.BackColor = Color.White;
            this.pnlAraclar.Padding = new Padding(20, 10, 20, 10);

            Label lblArama = new Label();
            lblArama.Text = "🔍 Arama:";
            lblArama.AutoSize = true;
            lblArama.Location = new Point(20, 12);
            lblArama.Font = new Font("Segoe UI", 9F);

            this.txtArama = new TextBox();
            this.txtArama.Location = new Point(20, 32);
            this.txtArama.Size = new Size(180, 26);
            this.txtArama.Font = new Font("Segoe UI", 10F);
            this.txtArama.BorderStyle = BorderStyle.FixedSingle;
            this.txtArama.KeyDown += txtArama_KeyDown;

            Label lblK = new Label();
            lblK.Text = "Kategori:";
            lblK.AutoSize = true;
            lblK.Location = new Point(215, 12);
            lblK.Font = new Font("Segoe UI", 9F);

            this.cmbKategori = new ComboBox();
            this.cmbKategori.Location = new Point(215, 32);
            this.cmbKategori.Size = new Size(160, 26);
            this.cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbKategori.Font = new Font("Segoe UI", 9.5F);
            this.cmbKategori.SelectedIndexChanged += cmbFiltre_SelectedIndexChanged;

            this.lblRaf = new Label();
            this.lblRaf.Text = "Raf:";
            this.lblRaf.AutoSize = true;
            this.lblRaf.Location = new Point(390, 12);
            this.lblRaf.Font = new Font("Segoe UI", 9F);

            this.cmbRaf = new ComboBox();
            this.cmbRaf.Location = new Point(390, 32);
            this.cmbRaf.Size = new Size(220, 26);
            this.cmbRaf.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbRaf.Font = new Font("Segoe UI", 9.5F);
            this.cmbRaf.SelectedIndexChanged += cmbFiltre_SelectedIndexChanged;

            // chkSadeceKritik kaldırıldı — kartlara tıklayarak filtreleme yapılıyor

            this.btnAra = YeniButon("Ara", maviButon, 625, 32, 75);
            this.btnAra.Click += btnAra_Click;

            this.btnYenile = YeniButon("↻ Yenile", Color.Gray, 710, 32, 90);
            this.btnYenile.Click += btnYenile_Click;

            Color acikGri = Color.FromArgb(173, 181, 189);

            this.btnUrunEkle = YeniButon("+ Yeni Ürün Ekle", yesil, 815, 32, 130);
            this.btnUrunEkle.Click += btnUrunEkle_Click;

            this.btnStokHareket = YeniButon("⇆ Stok Hareketi", Color.FromArgb(108, 117, 125), 955, 32, 130);
            this.btnStokHareket.Click += btnStokHareket_Click;

            this.btnRapor = YeniButon("📊 Raporlar", Color.FromArgb(102, 16, 242), 1095, 32, 110);
            this.btnRapor.Click += btnRapor_Click;

            this.btnUrunSil = YeniButon("🗑 Ürün Sil", anaRenk, 1215, 32, 95);
            this.btnUrunSil.Click += btnUrunSil_Click;

            this.pnlAraclar.Controls.AddRange(new Control[] {
                lblArama, txtArama, lblK, cmbKategori, lblRaf, cmbRaf,
                btnAra, btnYenile, btnUrunEkle,
                btnStokHareket, btnRapor, btnUrunSil
            });

            // ====== ÜRÜN TABLOSU ======
            this.dgvUrunler = new DataGridView();
            this.dgvUrunler.Dock = DockStyle.Fill;
            this.dgvUrunler.BackgroundColor = Color.White;
            this.dgvUrunler.BorderStyle = BorderStyle.None;
            this.dgvUrunler.AllowUserToAddRows = false;
            this.dgvUrunler.AllowUserToDeleteRows = false;
            this.dgvUrunler.ReadOnly = true;
            this.dgvUrunler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvUrunler.MultiSelect = false;
            this.dgvUrunler.RowHeadersVisible = false;
            this.dgvUrunler.GridColor = cizgi;
            this.dgvUrunler.Font = new Font("Segoe UI", 9.5F);
            this.dgvUrunler.ColumnHeadersHeight = 38;
            this.dgvUrunler.EnableHeadersVisualStyles = false;
            // HIZ İÇİN: AllCells çok yavaş (her satırı ölçer) - Fill kullanıyoruz
            this.dgvUrunler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            // Çizim performansı için DoubleBuffered
            typeof(DataGridView).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty |
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic,
                null, this.dgvUrunler, new object[] { true });
            this.dgvUrunler.ColumnHeadersDefaultCellStyle.BackColor = arkaPlan;
            this.dgvUrunler.ColumnHeadersDefaultCellStyle.ForeColor = metinKoyu;
            this.dgvUrunler.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.dgvUrunler.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(252, 252, 252);
            this.dgvUrunler.DefaultCellStyle.SelectionBackColor = Color.FromArgb(207, 226, 255);
            this.dgvUrunler.DefaultCellStyle.SelectionForeColor = metinKoyu;
            this.dgvUrunler.RowTemplate.Height = 32;
            this.dgvUrunler.DataBindingComplete += DgvUrunler_DataBindingComplete;

            // ====== ALT BİLGİ ======
            this.pnlAlt = new Panel();
            this.pnlAlt.Dock = DockStyle.Bottom;
            this.pnlAlt.Height = 26;
            this.pnlAlt.BackColor = arkaPlan;
            this.pnlAlt.Padding = new Padding(20, 4, 20, 0);

            this.lblSonucSayisi = new Label();
            this.lblSonucSayisi.Text = "0 ürün listeleniyor";
            this.lblSonucSayisi.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            this.lblSonucSayisi.ForeColor = metinSoluk;
            this.lblSonucSayisi.AutoSize = true;
            this.lblSonucSayisi.Location = new Point(20, 5);
            this.pnlAlt.Controls.Add(this.lblSonucSayisi);

            // ====== FORMA EKLE ======
            this.Controls.Add(this.dgvUrunler);
            this.Controls.Add(this.pnlAlt);
            this.Controls.Add(this.pnlAraclar);
            this.Controls.Add(this.pnlOzet);
            this.Controls.Add(this.lblZiyaretciUyari);
            this.Controls.Add(this.pnlUst);

            this.ResumeLayout(false);
        }

        private Button YeniButon(string text, Color renk, int x, int y, int width)
        {
            var b = new Button();
            b.Text = text;
            b.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            b.BackColor = renk;
            b.ForeColor = Color.White;
            b.FlatStyle = FlatStyle.Flat;
            b.Location = new Point(x, y);
            b.Size = new Size(width, 28);
            b.Cursor = Cursors.Hand;
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private void DgvUrunler_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            BoyaDurumHucreleri();
        }

        private void AnaForm_Load(object sender, EventArgs e)
        {
            string asama = "başlangıç";
            try
            {
                asama = "kullanıcı bilgisi";
                lblKullaniciBilgi.Text = $"👤 {KullaniciSession.AdSoyad}  ({KullaniciSession.Rol})";

                asama = "yetkiler";
                YetkileriUygula();

                asama = "filtreler";
                FiltreleriDoldur();

                asama = "dashboard";
                DashboardOzetiYukle();

                asama = "ürünler";
                UrunleriYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ana ekran yüklenirken hata oluştu.\n\n" +
                    "Aşama: " + asama + "\n\n" +
                    "Hata: " + ex.Message + "\n\n" +
                    "Tip: " + ex.GetType().Name + "\n\n" +
                    "Detay:\n" + ex.StackTrace,
                    "Yükleme Hatası - " + asama,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Kullanıcının rolüne göre buton ve filtreleri gösterir/gizler.
        /// Ziyaretçi: sadece görüntüleme (ürün listesi); Personel: ekleme/stok; Admin: hepsi.
        /// </summary>
        private void YetkileriUygula()
        {
            bool ziyaretci = KullaniciSession.Ziyaretci;
            bool admin     = KullaniciSession.Admin;

            // Ziyaretçide butonlar tamamen gizlenir
            btnUrunEkle.Visible    = !ziyaretci;
            btnUrunSil.Visible     = admin;
            btnStokHareket.Visible = !ziyaretci;
            btnRapor.Visible       = !ziyaretci;

            // Raf etiketi ve dropdown ziyaretçide gizlenir
            lblRaf.Visible         = !ziyaretci;
            cmbRaf.Visible         = !ziyaretci;

            // Ziyaretçide raf gizlenince "Ara / Yenile" butonları sola kayar.
            // Admin/Personel'de raf + dropdown sonrasına (625) konumlanır.
            int kontrolBaslangic = ziyaretci ? 390 : 625;
            btnAra.Location    = new Point(kontrolBaslangic, 32);
            btnYenile.Location = new Point(kontrolBaslangic + 85, 32);

            // Ziyaretçi uyarı bandı
            if (ziyaretci)
            {
                lblZiyaretciUyari.Visible = true;
            }
        }

        /// <summary>
        /// Üstteki sayaç kartlarını doldurur (Toplam, Kritik, Az, Yeterli)
        /// </summary>
        private void DashboardOzetiYukle()
        {
            try
            {
                var dt = DatabaseHelper.ProsedurCalistir("sp_DashboardOzet");
                if (dt.Rows.Count > 0)
                {
                    var r = dt.Rows[0];
                    lblToplamUrun.Text = r["ToplamUrun"].ToString();
                    lblKritikUrun.Text = (Convert.ToInt32(r["TukenenUrun"]) +
                                          Convert.ToInt32(r["KritikUrun"])).ToString();
                    lblAzUrun.Text     = r["AzUrun"].ToString();
                    lblYeterliUrun.Text= r["YeterliUrun"].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Özet bilgileri alınamadı:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Filtre dropdown'larını doldurur (kategori, raf)
        /// </summary>
        private void FiltreleriDoldur()
        {
            try
            {
                // Yükleme sırasında SelectedIndexChanged tetiklenmesin
                cmbKategori.SelectedIndexChanged -= cmbFiltre_SelectedIndexChanged;
                cmbRaf.SelectedIndexChanged -= cmbFiltre_SelectedIndexChanged;

                kategoriler = DatabaseHelper.Sorgula(
                    "SELECT KategoriID, KategoriAd FROM Kategoriler ORDER BY KategoriAd");
                var ktRow = kategoriler.NewRow();
                ktRow["KategoriID"] = 0;
                ktRow["KategoriAd"] = "— Tümü —";
                kategoriler.Rows.InsertAt(ktRow, 0);
                // ÖNCE DisplayMember/ValueMember, SONRA DataSource
                cmbKategori.DisplayMember = "KategoriAd";
                cmbKategori.ValueMember = "KategoriID";
                cmbKategori.DataSource = kategoriler;
                cmbKategori.SelectedIndex = 0;

                raflar = DatabaseHelper.Sorgula(
                    "SELECT RafID, RafAd FROM Raflar ORDER BY RafAd");
                var rfRow = raflar.NewRow();
                rfRow["RafID"] = 0;
                rfRow["RafAd"] = "— Tümü —";
                raflar.Rows.InsertAt(rfRow, 0);
                cmbRaf.DisplayMember = "RafAd";
                cmbRaf.ValueMember = "RafID";
                cmbRaf.DataSource = raflar;
                cmbRaf.SelectedIndex = 0;

                // Event'leri tekrar bağla
                cmbKategori.SelectedIndexChanged += cmbFiltre_SelectedIndexChanged;
                cmbRaf.SelectedIndexChanged += cmbFiltre_SelectedIndexChanged;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Filtreler yüklenemedi:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// DataGridView'da ürünleri listeler. sp_UrunAra ile filtre uygular.
        /// </summary>
        /// <summary>
        /// ComboBox SelectedValue'sundan güvenli int alır.
        /// DataSource bağlı ComboBox'lar yükleme sırasında DataRowView döndürebilir,
        /// bu method bu durumu güvenli şekilde 0 olarak kabul eder.
        /// </summary>
        private int GuvenliComboID(ComboBox cmb, string sutunAdi)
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

        // Kart filtresi için aktif durum (null = tümü)
        private string _kartDurum = null;

        private void UrunleriYukle()
        {
            Cursor.Current = Cursors.WaitCursor;
            dgvUrunler.SuspendLayout();
            try
            {
                string arama = txtArama.Text.Trim();
                int kategoriID = GuvenliComboID(cmbKategori, "KategoriID");
                int rafID = GuvenliComboID(cmbRaf, "RafID");

                var dt = DatabaseHelper.ProsedurCalistir("sp_UrunAra",
                    new SqlParameter("@Anahtar",     SqlDbType.NVarChar, 200) {
                        Value = string.IsNullOrEmpty(arama) ? (object)DBNull.Value : arama },
                    new SqlParameter("@KategoriID",  SqlDbType.Int) {
                        Value = kategoriID == 0 ? (object)DBNull.Value : kategoriID },
                    new SqlParameter("@RafID",       SqlDbType.Int) {
                        Value = rafID == 0 ? (object)DBNull.Value : rafID },
                    new SqlParameter("@SadeceKritik", SqlDbType.Bit) { Value = 0 });

                // Kart filtresi uygulanıyorsa client tarafında süz
                if (!string.IsNullOrEmpty(_kartDurum))
                {
                    var gorunum = dt.DefaultView;
                    if (_kartDurum == "Kritik")
                        gorunum.RowFilter = "Durum = 'Kritik' OR Durum = 'Tükendi'";
                    else
                        gorunum.RowFilter = $"Durum = '{_kartDurum}'";
                    dt = gorunum.ToTable();
                }

                dgvUrunler.DataSource = dt;
                AyarlaSutunlari();
                string filtreMesaj = _kartDurum != null ? $" ({_kartDurum} filtresi)" : "";
                lblSonucSayisi.Text = $"{dt.Rows.Count} ürün listeleniyor{filtreMesaj}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ürünler yüklenemedi:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                dgvUrunler.ResumeLayout();
                Cursor.Current = Cursors.Default;
            }
        }

        /// <summary>
        /// Karta tıklanınca o durumdaki ürünleri filtreler.
        /// durum=null ise tüm ürünler gösterilir.
        /// </summary>
        private void KartFiltrele(string durum)
        {
            _kartDurum = durum;

            // Aktif kartı vurgula (hafif mavi = seçili, açık gri = normal)
            Color normalRenk   = Color.FromArgb(248, 249, 250);
            Color seciliRenk   = Color.FromArgb(207, 226, 255);
            kartToplam.BackColor  = durum == null      ? seciliRenk : normalRenk;
            kartKritik.BackColor  = durum == "Kritik"  ? seciliRenk : normalRenk;
            kartAz.BackColor      = durum == "Az"      ? seciliRenk : normalRenk;
            kartYeterli.BackColor = durum == "Yeterli" ? seciliRenk : normalRenk;

            UrunleriYukle();
        }

        /// <summary>
        /// DataGridView sütunlarını düzenler ve Durum sütununa renk uygular.
        /// </summary>
        private void AyarlaSutunlari()
        {
            if (dgvUrunler.Columns.Count == 0) return;

            // Gizli sütunlar
            foreach (string col in new[] { "KategoriID", "BirimID", "RafID",
                                            "EklenmeTarihi", "GuncellenmeTarihi",
                                            "RafDetay", "Notlar", "Aciklama" })
            {
                if (dgvUrunler.Columns.Contains(col))
                    dgvUrunler.Columns[col].Visible = false;
            }

            if (dgvUrunler.Columns.Contains("UrunID"))
                dgvUrunler.Columns["UrunID"].Visible = false;

            if (dgvUrunler.Columns.Contains("UrunAd"))
            {
                dgvUrunler.Columns["UrunAd"].HeaderText = "Ürün Adı";
                dgvUrunler.Columns["UrunAd"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
            if (dgvUrunler.Columns.Contains("Kategori"))
                dgvUrunler.Columns["Kategori"].HeaderText = "Kategori";
            if (dgvUrunler.Columns.Contains("MevcutStok"))
            {
                dgvUrunler.Columns["MevcutStok"].HeaderText = "Stok";
                dgvUrunler.Columns["MevcutStok"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
                dgvUrunler.Columns["MevcutStok"].DefaultCellStyle.Font =
                    new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            }
            if (dgvUrunler.Columns.Contains("MinimumStok"))
                dgvUrunler.Columns["MinimumStok"].HeaderText = "Min.";
            if (dgvUrunler.Columns.Contains("Birim"))
                dgvUrunler.Columns["Birim"].HeaderText = "Birim";
            if (dgvUrunler.Columns.Contains("Raf"))
            {
                dgvUrunler.Columns["Raf"].HeaderText = "Konum";
                // Ziyaretçi konum bilgisini göremez
                dgvUrunler.Columns["Raf"].Visible = !KullaniciSession.Ziyaretci;
            }
            if (dgvUrunler.Columns.Contains("Durum"))
            {
                dgvUrunler.Columns["Durum"].HeaderText = "Durum";
                dgvUrunler.Columns["Durum"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
            }

            BoyaDurumHucreleri();
        }

        /// <summary>
        /// Durum sütununu renklendirir: Tükendi=kırmızı, Kritik=kırmızı, Az=turuncu, Yeterli=yeşil
        /// </summary>
        private void BoyaDurumHucreleri()
        {
            if (!dgvUrunler.Columns.Contains("Durum")) return;

            foreach (DataGridViewRow row in dgvUrunler.Rows)
            {
                if (row.Cells["Durum"].Value == null) continue;
                string durum = row.Cells["Durum"].Value.ToString();
                Color renk;
                switch (durum)
                {
                    case "Tükendi": renk = Color.FromArgb(220, 53, 69);  break;
                    case "Kritik":  renk = Color.FromArgb(220, 53, 69);  break;
                    case "Az":      renk = Color.FromArgb(255, 193, 7);  break;
                    case "Yeterli": renk = Color.FromArgb(40, 167, 69);  break;
                    default:        renk = Color.Gray;                   break;
                }
                row.Cells["Durum"].Style.BackColor = renk;
                row.Cells["Durum"].Style.ForeColor = Color.White;
                row.Cells["Durum"].Style.SelectionBackColor = renk;
                row.Cells["Durum"].Style.SelectionForeColor = Color.White;
                row.Cells["Durum"].Style.Font =
                    new Font("Segoe UI Semibold", 9F, FontStyle.Bold);

                if (durum == "Kritik" || durum == "Tükendi")
                {
                    row.Cells["MevcutStok"].Style.ForeColor = Color.FromArgb(220, 53, 69);
                }
                else if (durum == "Az")
                {
                    row.Cells["MevcutStok"].Style.ForeColor = Color.FromArgb(255, 140, 0);
                }
                else
                {
                    row.Cells["MevcutStok"].Style.ForeColor = Color.FromArgb(40, 167, 69);
                }
            }
        }

        // ---- Buton event handler'ları ----

        private void btnAra_Click(object sender, EventArgs e) => UrunleriYukle();

        private void txtArama_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { UrunleriYukle(); e.SuppressKeyPress = true; }
        }

        private void cmbFiltre_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.IsHandleCreated) UrunleriYukle();
        }

        private void btnUrunEkle_Click(object sender, EventArgs e)
        {
            using (var f = new UrunEkleForm())
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    DashboardOzetiYukle();
                    UrunleriYukle();
                }
            }
        }

        private void btnUrunSil_Click(object sender, EventArgs e)
        {
            if (dgvUrunler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek istediğiniz ürünü seçiniz.",
                    "Seçim Yok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvUrunler.SelectedRows[0];
            int urunID = Convert.ToInt32(row.Cells["UrunID"].Value);
            string urunAd = row.Cells["UrunAd"].Value.ToString();

            var sonuc = MessageBox.Show(
                $"\"{urunAd}\" ürününü silmek istediğinize emin misiniz?\n\n" +
                "Bu ürünle ilgili tüm stok hareketleri de silinecektir.",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (sonuc != DialogResult.Yes) return;

            try
            {
                DatabaseHelper.Calistir(
                    "DELETE FROM StokHareketleri WHERE UrunID = @id; " +
                    "DELETE FROM Urunler WHERE UrunID = @id;",
                    new SqlParameter("@id", urunID));

                MessageBox.Show("Ürün başarıyla silindi.", "Başarılı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                DashboardOzetiYukle();
                UrunleriYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme işlemi başarısız:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnStokHareket_Click(object sender, EventArgs e)
        {
            if (dgvUrunler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir ürün seçiniz.", "Seçim Yok",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvUrunler.SelectedRows[0];
            int urunID = Convert.ToInt32(row.Cells["UrunID"].Value);
            string urunAd = row.Cells["UrunAd"].Value.ToString();
            int mevcutStok = Convert.ToInt32(row.Cells["MevcutStok"].Value);

            using (var f = new StokHareketForm(urunID, urunAd, mevcutStok))
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    DashboardOzetiYukle();
                    UrunleriYukle();
                }
            }
        }

        private void btnRapor_Click(object sender, EventArgs e)
        {
            using (var f = new RaporForm()) { f.ShowDialog(); }
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            _kartDurum = null;
            Color normalRenk = Color.FromArgb(248, 249, 250);
            kartToplam.BackColor = kartKritik.BackColor = kartAz.BackColor = kartYeterli.BackColor = normalRenk;
            DashboardOzetiYukle();
            UrunleriYukle();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            var sonuc = MessageBox.Show("Çıkış yapmak istediğinize emin misiniz?",
                "Çıkış", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (sonuc == DialogResult.Yes)
            {
                KullaniciSession.CikisYap();
                Application.Exit();
            }
        }

        private void btnGiriseDon_Click(object sender, EventArgs e)
        {
            KullaniciSession.CikisYap();

            // Açık formlar arasında LoginForm'u bul (Hide() ile gizlenmiş)
            LoginForm loginForm = null;
            foreach (Form f in Application.OpenForms)
            {
                if (f is LoginForm lf)
                {
                    loginForm = lf;
                    break;
                }
            }

            if (loginForm != null)
            {
                loginForm.txtKullaniciAdi.Clear();
                loginForm.txtSifre.Clear();
                loginForm.Show();
            }
            else
            {
                var yeni = new LoginForm();
                yeni.Show();
            }

            this.Close();
        }

    }
}
