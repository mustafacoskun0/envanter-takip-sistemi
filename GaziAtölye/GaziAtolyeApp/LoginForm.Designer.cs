using System.Windows.Forms;

namespace GaziAtolyeApp
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        // Kontroller — LoginForm.cs içindeki KurArayuz() içinde new'lenir
        internal Label lblBaslik, lblAltBaslik, lblZiyaretciBaslik, lblZiyaretciAciklama;
        internal Label lblYoneticiBaslik, lblKullaniciAdi, lblSifre, lblGazi;
        internal Button btnZiyaretci, btnGirisYap;
        internal TextBox txtKullaniciAdi, txtSifre;
        internal LinkLabel lnkSifreUnuttum;
        internal Panel pnlSol, pnlSag, pnlUst;
        internal System.Windows.Forms.PictureBox picGazi, picMilli;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.SuspendLayout();
            this.Text = "Gazi Milli Teknoloji Atölyesi Girişi";
            this.ClientSize = new System.Drawing.Size(900, 560);
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.Name = "LoginForm";
            this.ResumeLayout(false);
        }
    }
}
