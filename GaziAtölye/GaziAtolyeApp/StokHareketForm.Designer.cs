using System.Drawing;
using System.Windows.Forms;

namespace GaziAtolyeApp
{
    partial class StokHareketForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblBaslik, lblUrunBilgi, lblMevcutStok, lblMiktar, lblAciklama;
        private RadioButton rbGiris, rbCikis;
        private NumericUpDown numMiktar;
        private TextBox txtAciklama;
        private Button btnKaydet, btnIptal;
        private GroupBox grpHareketTipi;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        /// <summary>
        /// Visual Studio Designer için minimal init.
        /// Asıl arayüz StokHareketForm.cs içindeki KurArayuz() metodundadır.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.SuspendLayout();
            this.Text = "Stok Hareketi";
            this.ClientSize = new System.Drawing.Size(460, 470);
            this.AutoScroll = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.Name = "StokHareketForm";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;
            this.ResumeLayout(false);
        }
    }
}
