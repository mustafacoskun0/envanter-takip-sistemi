using System.Windows.Forms;

namespace GaziAtolyeApp
{
    partial class AnaForm
    {
        private System.ComponentModel.IContainer components = null;

        // Kontroller — KurArayuz() içinde new'lenir (AnaForm.cs)
        internal Panel pnlUst, pnlOzet, pnlAraclar, pnlAlt;
        internal Label lblBaslik, lblKullaniciBilgi, lblZiyaretciUyari;
        internal Panel kartToplam, kartKritik, kartAz, kartYeterli;
        internal Label lblToplamUrunBaslik, lblToplamUrun;
        internal Label lblKritikBaslik, lblKritikUrun;
        internal Label lblAzBaslik, lblAzUrun;
        internal Label lblYeterliBaslik, lblYeterliUrun;
        internal Label lblSonucSayisi;
        internal Label lblRaf;
        internal TextBox txtArama;
        internal ComboBox cmbKategori, cmbRaf;
        internal Button btnAra, btnYenile, btnUrunEkle, btnUrunSil,
                        btnStokHareket, btnRapor, btnCikis, btnGiriseDon;
        internal DataGridView dgvUrunler;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        /// <summary>
        /// Visual Studio Designer için minimal init.
        /// Asıl arayüz AnaForm.cs içindeki KurArayuz() metodundadır.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.SuspendLayout();
            this.Text = "Gazi Üniversitesi Teknoloji Atölyesi - Envanter Yönetim Sistemi";
            this.ClientSize = new System.Drawing.Size(1280, 760);
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.Name = "AnaForm";
            this.ResumeLayout(false);
        }
    }
}
