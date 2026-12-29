using System;
using System.Windows.Forms;

namespace GaziAtolyeApp
{
    internal static class Program
    {
        /// <summary>
        /// Uygulamanın giriş noktası. Önce LoginForm açılır.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Veritabanı bağlantısını test et
            if (!DatabaseHelper.BaglantiTestEt(out string hata))
            {
                MessageBox.Show(
                    "Veritabanına bağlanılamadı!\n\n" +
                    "Hata: " + hata + "\n\n" +
                    "Lütfen App.config içindeki Connection String'i kontrol edin.\n" +
                    "Ayrıca SQL Server'ın çalıştığından ve GaziAtolyeDB veritabanının " +
                    "oluşturulduğundan emin olun.",
                    "Bağlantı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Application.Run(new LoginForm());
        }
    }
}
