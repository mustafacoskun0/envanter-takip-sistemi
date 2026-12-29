using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace GaziAtolyeApp
{
    /// <summary>
    /// Tüm veritabanı işlemlerini merkezi olarak yöneten yardımcı sınıf.
    /// Connection String App.config'den okunur.
    /// </summary>
    public static class DatabaseHelper
    {
        // App.config içinden bağlantı string'i okunur
        private static readonly string ConnectionString =
            ConfigurationManager.ConnectionStrings["GaziAtolyeDB"].ConnectionString;

        /// <summary>
        /// Yeni bir SqlConnection nesnesi döner.
        /// using bloğu içinde kullanın: using (var conn = DatabaseHelper.GetConnection()) { ... }
        /// </summary>
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        /// <summary>
        /// Veritabanı bağlantısını test eder. Başarısızsa hata mesajını döner.
        /// </summary>
        public static bool BaglantiTestEt(out string hata)
        {
            hata = null;
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                hata = ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Bir SELECT sorgusu çalıştırır ve DataTable döner.
        /// DataGridView.DataSource'a doğrudan atanabilir.
        /// </summary>
        public static DataTable Sorgula(string sql, params SqlParameter[] parametreler)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (parametreler != null) cmd.Parameters.AddRange(parametreler);
                using (var adapter = new SqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }

        /// <summary>
        /// Stored procedure çalıştırır ve DataTable döner.
        /// </summary>
        public static DataTable ProsedurCalistir(string prosedurAdi, params SqlParameter[] parametreler)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(prosedurAdi, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                if (parametreler != null) cmd.Parameters.AddRange(parametreler);
                using (var adapter = new SqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }

        /// <summary>
        /// INSERT/UPDATE/DELETE çalıştırır. Etkilenen satır sayısını döner.
        /// </summary>
        public static int Calistir(string sql, params SqlParameter[] parametreler)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (parametreler != null) cmd.Parameters.AddRange(parametreler);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Tek bir değer (COUNT, SUM gibi) döner.
        /// </summary>
        public static object TekDeger(string sql, params SqlParameter[] parametreler)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (parametreler != null) cmd.Parameters.AddRange(parametreler);
                conn.Open();
                return cmd.ExecuteScalar();
            }
        }

        /// <summary>
        /// Stored procedure ile stok hareketi yapar.
        /// </summary>
        public static void StokHareketi(int urunID, int kullaniciID, string hareketTipi,
                                         int miktar, string aciklama)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand("sp_StokHareketEkle", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@UrunID", SqlDbType.Int).Value = urunID;
                cmd.Parameters.Add("@KullaniciID", SqlDbType.Int).Value = kullaniciID;
                cmd.Parameters.Add("@HareketTipi", SqlDbType.NVarChar, 10).Value = hareketTipi;
                cmd.Parameters.Add("@Miktar", SqlDbType.Int).Value = miktar;
                cmd.Parameters.Add("@Aciklama", SqlDbType.NVarChar, 300).Value =
                    (object)aciklama ?? DBNull.Value;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
