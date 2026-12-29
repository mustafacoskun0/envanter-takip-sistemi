/* ============================================================================
   PROJE  : Gazi Üniversitesi Teknoloji Atölyesi - Envanter Yönetim Sistemi
   DOSYA  : 05_TestSorgulari.sql
   AÇIKLAMA: Veritabanının doğru kurulduğunu test eder ve örnek sorgu
             senaryoları gösterir. Raporda da kullanılabilir.
   ============================================================================ */

USE GaziAtolyeDB;
GO

PRINT '=========================================================';
PRINT '   TEST 1 — Genel istatistikler';
PRINT '=========================================================';
EXEC sp_DashboardOzet;
GO

PRINT '=========================================================';
PRINT '   TEST 2 — Kategoriye göre ürün ve toplam stok dağılımı';
PRINT '=========================================================';
SELECT K.KategoriAd                          AS Kategori,
       COUNT(U.UrunID)                       AS UrunSayisi,
       SUM(U.MevcutStok)                     AS ToplamStok,
       SUM(CASE WHEN U.MevcutStok < U.MinimumStok THEN 1 ELSE 0 END) AS KritikSayisi
FROM Kategoriler K
LEFT JOIN Urunler U ON K.KategoriID = U.KategoriID
GROUP BY K.KategoriAd
ORDER BY UrunSayisi DESC;
GO

PRINT '=========================================================';
PRINT '   TEST 3 — Kritik veya tükenmiş ürünler (Top 20)';
PRINT '=========================================================';
SELECT TOP 20 UrunAd, Kategori, Raf, MevcutStok, MinimumStok, Durum
FROM vw_UrunDetay
WHERE Durum IN (N'Kritik', N'Tükendi')
ORDER BY MevcutStok ASC, UrunAd;
GO

PRINT '=========================================================';
PRINT '   TEST 4 — Raf bazlı stok dağılımı';
PRINT '=========================================================';
SELECT R.RafAd                AS Raf,
       R.Konum,
       COUNT(U.UrunID)        AS UrunSayisi,
       ISNULL(SUM(U.MevcutStok),0) AS ToplamStok
FROM Raflar R
LEFT JOIN Urunler U ON R.RafID = U.RafID
GROUP BY R.RafAd, R.Konum
ORDER BY UrunSayisi DESC;
GO

PRINT '=========================================================';
PRINT '   TEST 5 — Kullanıcı girişi simülasyonu';
PRINT '=========================================================';
PRINT '-- Doğru şifre:';
EXEC sp_KullaniciGiris @KullaniciAdi = N'admin', @Sifre = N'1234';

PRINT '-- Yanlış şifre (sonuç boş gelmeli):';
EXEC sp_KullaniciGiris @KullaniciAdi = N'admin', @Sifre = N'yanlis';
GO

PRINT '=========================================================';
PRINT '   TEST 6 — Ürün arama (içinde "Arduino" geçenler)';
PRINT '=========================================================';
EXEC sp_UrunAra @Anahtar = N'Arduino';
GO

PRINT '=========================================================';
PRINT '   TEST 7 — Stok hareketi: 5 adet Baret girişi';
PRINT '=========================================================';
DECLARE @TestUrunID INT = (SELECT TOP 1 UrunID FROM Urunler WHERE UrunAd = N'Baret');
EXEC sp_StokHareketEkle
     @UrunID      = @TestUrunID,
     @KullaniciID = 1,                       -- admin
     @HareketTipi = N'Giris',
     @Miktar      = 5,
     @Aciklama    = N'Test girişi - depoya yeni baret geldi';

SELECT UrunAd, MevcutStok FROM Urunler WHERE UrunID = @TestUrunID;
GO

PRINT '=========================================================';
PRINT '   TEST 8 — Son 10 stok hareketi';
PRINT '=========================================================';
SELECT TOP 10 UrunAd, KullaniciAdSoyad, HareketTipi, Miktar,
              OncekiStok, SonrakiStok, HareketTarihi
FROM vw_StokHareketDetay
ORDER BY HareketTarihi DESC;
GO

PRINT '=========================================================';
PRINT '   TEST 9 — En çok stoğu olan 10 ürün';
PRINT '=========================================================';
SELECT TOP 10 UrunAd, Kategori, Raf, MevcutStok, Birim
FROM vw_UrunDetay
ORDER BY MevcutStok DESC;
GO

PRINT '=========================================================';
PRINT '   TEST 10 — Foreign Key kontrolü (silinmemesi gereken kategori)';
PRINT '=========================================================';
-- Bu sorgu hata vermelidir çünkü kategori kullanımda
BEGIN TRY
    DELETE FROM Kategoriler WHERE KategoriID = 3;  -- Elektronik
    PRINT 'HATA: Silindi ama silinmemeliydi!';
END TRY
BEGIN CATCH
    PRINT 'OK: Foreign key kısıtlaması çalışıyor — kategori silinemez.';
    PRINT ERROR_MESSAGE();
END CATCH
GO

PRINT '';
PRINT '=========================================================';
PRINT '   TÜM TESTLER TAMAMLANDI';
PRINT '=========================================================';
GO
