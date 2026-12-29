using System.Drawing;
using System.Windows.Forms;

namespace GaziAtolyeApp
{
    partial class UrunEkleForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblBaslik, lblUrunAd, lblAciklama, lblKategori, lblBirim,
                       lblRaf, lblMevcut, lblMinimum, lblNotlar;
        private TextBox txtUrunAd, txtAciklama, txtNotlar;
        private ComboBox cmbKategori, cmbBirim, cmbRaf;
        private NumericUpDown numMevcutStok, numMinimumStok;
        private Button btnKaydet, btnIptal;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        /// <summary>
        /// Visual Studio Designer için minimal init.
        /// Asıl arayüz UrunEkleForm.cs içindeki KurArayuz() metodundadır.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.SuspendLayout();
            this.Text = "Yeni Ürün Ekle";
            this.ClientSize = new System.Drawing.Size(540, 590);
            this.AutoScroll = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.Name = "UrunEkleForm";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;
            this.ResumeLayout(false);
        }
    }
}
