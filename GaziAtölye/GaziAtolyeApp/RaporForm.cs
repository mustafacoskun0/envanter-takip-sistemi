using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace GaziAtolyeApp
{
    public partial class RaporForm : Form
    {
        public RaporForm()
        {
            InitializeComponent();
            KurArayuz();
            this.Load += RaporForm_Load;
        }

        private void RaporForm_Load(object sender, EventArgs e)
        {
            try
            {
                // Kategoriye göre dağılım
                dgvKategori.DataSource = DatabaseHelper.Sorgula(@"
                    SELECT K.KategoriAd AS Kategori,
                           COUNT(U.UrunID) AS UrunSayisi,
                           ISNULL(SUM(U.MevcutStok), 0) AS ToplamStok,
                           SUM(CASE WHEN U.MevcutStok < U.MinimumStok THEN 1 ELSE 0 END) AS KritikSayisi
                    FROM Kategoriler K
                    LEFT JOIN Urunler U ON K.KategoriID = U.KategoriID
                    GROUP BY K.KategoriAd
                    ORDER BY UrunSayisi DESC");

                // Rafa göre dağılım
                dgvRaf.DataSource = DatabaseHelper.Sorgula(@"
                    SELECT R.RafAd AS Raf,
                           R.Konum,
                           COUNT(U.UrunID) AS UrunSayisi,
                           ISNULL(SUM(U.MevcutStok), 0) AS ToplamStok
                    FROM Raflar R
                    LEFT JOIN Urunler U ON R.RafID = U.RafID
                    GROUP BY R.RafAd, R.Konum
                    ORDER BY UrunSayisi DESC");

                // Kritik ürünler
                dgvKritik.DataSource = DatabaseHelper.Sorgula(@"
                    SELECT UrunAd, Kategori, Raf, MevcutStok, MinimumStok, Durum
                    FROM vw_UrunDetay
                    WHERE Durum IN (N'Kritik', N'Tükendi')
                    ORDER BY MevcutStok ASC, UrunAd");

                // Son hareketler
                dgvSonHareketler.DataSource = DatabaseHelper.Sorgula(@"
                    SELECT TOP 50 UrunAd, KullaniciAdSoyad AS Kullanici,
                           HareketTipi, Miktar, OncekiStok, SonrakiStok, HareketTarihi
                    FROM vw_StokHareketDetay
                    ORDER BY HareketTarihi DESC");

                lblOzet.Text = $"📊 Toplam {dgvKategori.Rows.Count} kategori · " +
                                $"{dgvRaf.Rows.Count} raf · " +
                                $"{dgvKritik.Rows.Count} kritik ürün";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rapor verileri alınamadı:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnKapat_Click(object sender, EventArgs e) => this.Close();
    

        // === KurArayuz auto-injected ===

        private void KurArayuz()
        {
            Color anaRenk = Color.FromArgb(102, 16, 242);
            Color arkaPlan = Color.FromArgb(248, 249, 250);

            this.SuspendLayout();

            // Üst başlık
            this.pnlUst = new Panel();
            this.pnlUst.Dock = DockStyle.Top;
            this.pnlUst.Height = 60;
            this.pnlUst.BackColor = anaRenk;

            this.lblBaslik = new Label();
            this.lblBaslik.Text = "📊 Raporlar ve İstatistikler";
            this.lblBaslik.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            this.lblBaslik.ForeColor = Color.White;
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Location = new Point(20, 18);
            this.pnlUst.Controls.Add(this.lblBaslik);

            // Tab kontrol
            this.tabKontrol = new TabControl();
            this.tabKontrol.Dock = DockStyle.Fill;
            this.tabKontrol.Font = new Font("Segoe UI", 10F);

            // Tab 1 - Kategoriye Göre
            this.tabKategori = new TabPage("Kategoriye Göre");
            this.tabKategori.Padding = new Padding(10);
            this.dgvKategori = YeniGrid();
            this.tabKategori.Controls.Add(this.dgvKategori);

            // Tab 2 - Rafa Göre
            this.tabRaf = new TabPage("Rafa Göre");
            this.tabRaf.Padding = new Padding(10);
            this.dgvRaf = YeniGrid();
            this.tabRaf.Controls.Add(this.dgvRaf);

            // Tab 3 - Kritik Ürünler
            this.tabKritik = new TabPage("Kritik Ürünler");
            this.tabKritik.Padding = new Padding(10);
            this.dgvKritik = YeniGrid();
            this.tabKritik.Controls.Add(this.dgvKritik);

            // Tab 4 - Son Hareketler
            this.tabHareket = new TabPage("Son Hareketler");
            this.tabHareket.Padding = new Padding(10);
            this.dgvSonHareketler = YeniGrid();
            this.tabHareket.Controls.Add(this.dgvSonHareketler);

            this.tabKontrol.TabPages.Add(this.tabKategori);
            this.tabKontrol.TabPages.Add(this.tabRaf);
            this.tabKontrol.TabPages.Add(this.tabKritik);
            this.tabKontrol.TabPages.Add(this.tabHareket);

            // Alt panel
            this.pnlAlt = new Panel();
            this.pnlAlt.Dock = DockStyle.Bottom;
            this.pnlAlt.Height = 50;
            this.pnlAlt.BackColor = Color.White;
            this.pnlAlt.Padding = new Padding(20, 10, 20, 10);

            this.lblOzet = new Label();
            this.lblOzet.Text = "Yükleniyor...";
            this.lblOzet.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            this.lblOzet.ForeColor = Color.FromArgb(108, 117, 125);
            this.lblOzet.AutoSize = true;
            this.lblOzet.Location = new Point(20, 15);

            this.btnKapat = new Button();
            this.btnKapat.Text = "Kapat";
            this.btnKapat.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.btnKapat.BackColor = Color.FromArgb(108, 117, 125);
            this.btnKapat.ForeColor = Color.White;
            this.btnKapat.FlatStyle = FlatStyle.Flat;
            this.btnKapat.Size = new Size(100, 30);
            this.btnKapat.Location = new Point(870, 10);
            this.btnKapat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnKapat.Cursor = Cursors.Hand;
            this.btnKapat.FlatAppearance.BorderSize = 0;
            this.btnKapat.Click += btnKapat_Click;

            this.pnlAlt.Controls.Add(this.lblOzet);
            this.pnlAlt.Controls.Add(this.btnKapat);

            this.Controls.Add(this.tabKontrol);
            this.Controls.Add(this.pnlAlt);
            this.Controls.Add(this.pnlUst);

            this.ResumeLayout(false);
        }

        private DataGridView YeniGrid()
        {
            var grid = new DataGridView();
            grid.Dock = DockStyle.Fill;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.RowHeadersVisible = false;
            grid.Font = new Font("Segoe UI", 9.5F);
            grid.ColumnHeadersHeight = 36;
            grid.EnableHeadersVisualStyles = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            grid.RowTemplate.Height = 30;
            return grid;
        }
    }
}
