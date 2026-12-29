using System.Drawing;
using System.Windows.Forms;

namespace GaziAtolyeApp
{
    partial class RaporForm
    {
        private System.ComponentModel.IContainer components = null;

        private TabControl tabKontrol;
        private TabPage tabKategori, tabRaf, tabKritik, tabHareket;
        private DataGridView dgvKategori, dgvRaf, dgvKritik, dgvSonHareketler;
        private Label lblBaslik, lblOzet;
        private Button btnKapat;
        private Panel pnlUst, pnlAlt;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        /// <summary>
        /// Visual Studio Designer için minimal init.
        /// Asıl arayüz RaporForm.cs içindeki KurArayuz() metodundadır.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.SuspendLayout();
            this.Text = "Raporlar";
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.Name = "RaporForm";
            this.BackColor = Color.FromArgb(248, 249, 250);
            this.ResumeLayout(false);
        }
    }
}
