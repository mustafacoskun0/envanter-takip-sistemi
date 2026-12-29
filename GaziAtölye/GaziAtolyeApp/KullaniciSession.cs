namespace GaziAtolyeApp
{
    /// <summary>
    /// Aktif kullanıcının bilgisini uygulamanın her yerinde tutar.
    /// Ziyaretçi modunda KullaniciID=0, Rol="Ziyaretci" olur.
    /// </summary>
    public static class KullaniciSession
    {
        public static int KullaniciID { get; set; } = 0;
        public static string KullaniciAdi { get; set; } = "Ziyaretçi";
        public static string AdSoyad { get; set; } = "Ziyaretçi Kullanıcı";
        public static string Rol { get; set; } = "Ziyaretci";  // 'Ziyaretci' | 'Personel' | 'Admin'

        public static bool Ziyaretci => Rol == "Ziyaretci";
        public static bool Personel  => Rol == "Personel" || Rol == "Admin";
        public static bool Admin     => Rol == "Admin";

        public static void ZiyaretciYap()
        {
            KullaniciID = 0;
            KullaniciAdi = "Ziyaretçi";
            AdSoyad = "Ziyaretçi Kullanıcı";
            Rol = "Ziyaretci";
        }

        public static void GirisYap(int id, string kAdi, string adSoyad, string rol)
        {
            KullaniciID = id;
            KullaniciAdi = kAdi;
            AdSoyad = adSoyad;
            Rol = rol;
        }

        public static void CikisYap()
        {
            KullaniciID = 0;
            KullaniciAdi = null;
            AdSoyad = null;
            Rol = null;
        }
    }
}
