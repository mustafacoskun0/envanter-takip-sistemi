/* ============================================================================
   PROJE  : Gazi Üniversitesi Teknoloji Atölyesi - Envanter Yönetim Sistemi
   DOSYA  : 04_ProsedurlerVeViewlar.sql
   AÇIKLAMA: Windows Forms uygulamasının kullanacağı view'lar ve
             stored procedure'leri oluşturur.
   ÇALIŞTIRMA: 03_UrunleriYukle.sql'den sonra F5 ile çalıştırın.
   ============================================================================ */

USE GaziAtolyeDB;
GO

/* ============================================================================
   VIEW 1: vw_UrunDetay
   Ürünleri kategori, birim, raf bilgisiyle birlikte gösterir.
   Durum sütunu: Kritik / Az / Yeterli
   Forms uygulamasında DataGridView'da bu view kullanılacak.
   ============================================================================ */
IF OBJECT_ID('vw_UrunDetay','V') IS NOT NULL DROP VIEW vw_UrunDetay;
GO

CREATE VIEW vw_UrunDetay AS
SELECT
    U.UrunID,
    U.UrunAd,
    U.Aciklama,
    K.KategoriAd            AS Kategori,
    B.BirimAd               AS Birim,
    R.RafAd                 AS Raf,
    U.RafDetay,
    U.MevcutStok,
    U.MinimumStok,
    CASE
        WHEN U.MevcutStok <= 0                       THEN N'Tükendi'
        WHEN U.MevcutStok <  U.MinimumStok           THEN N'Kritik'
        WHEN U.MevcutStok =  U.MinimumStok           THEN N'Az'
        ELSE N'Yeterli'
    END                     AS Durum,
    U.Notlar,
    U.EklenmeTarihi,
    U.GuncellenmeTarihi,
    U.KategoriID,
    U.BirimID,
    U.RafID
FROM Urunler U
INNER JOIN Kategoriler K ON U.KategoriID = K.KategoriID
INNER JOIN Birimler    B ON U.BirimID    = B.BirimID
INNER JOIN Raflar      R ON U.RafID      = R.RafID;
GO

PRINT '    [OK] vw_UrunDetay view oluşturuldu.';
GO

/* ============================================================================
   VIEW 2: vw_KritikStok
   Sadece kritik veya tükenmiş ürünleri gösterir (Dashboard uyarı bandı için)
   ============================================================================ */
IF OBJECT_ID('vw_KritikStok','V') IS NOT NULL DROP VIEW vw_KritikStok;
GO

CREATE VIEW vw_KritikStok AS
SELECT *
FROM vw_UrunDetay
WHERE Durum IN (N'Kritik', N'Tükendi');
GO

PRINT '    [OK] vw_KritikStok view oluşturuldu.';
GO

/* ============================================================================
   VIEW 3: vw_StokHareketDetay
   Stok hareketlerini ürün ve kullanıcı bilgisiyle birlikte gösterir
   ============================================================================ */
IF OBJECT_ID('vw_StokHareketDetay','V') IS NOT NULL DROP VIEW vw_StokHareketDetay;
GO

CREATE VIEW vw_StokHareketDetay AS
SELECT
    SH.HareketID,
    U.UrunAd,
    KU.AdSoyad      AS KullaniciAdSoyad,
    SH.HareketTipi,
    SH.Miktar,
    SH.OncekiStok,
    SH.SonrakiStok,
    SH.Aciklama,
    SH.HareketTarihi,
    SH.UrunID,
    SH.KullaniciID
FROM StokHareketleri SH
INNER JOIN Urunler U       ON SH.UrunID      = U.UrunID
INNER JOIN Kullanicilar KU ON SH.KullaniciID = KU.KullaniciID;
GO

PRINT '    [OK] vw_StokHareketDetay view oluşturuldu.';
GO

/* ============================================================================
   STORED PROCEDURE 1: sp_KullaniciGiris
   Kullanıcı adı + şifre doğrular, başarılıysa kullanıcı bilgisini döner.
   Son giriş tarihini de günceller.
   ============================================================================ */
IF OBJECT_ID('sp_KullaniciGiris','P') IS NOT NULL DROP PROCEDURE sp_KullaniciGiris;
GO

CREATE PROCEDURE sp_KullaniciGiris
    @KullaniciAdi NVARCHAR(50),
    @Sifre        NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @KullaniciID INT;

    SELECT @KullaniciID = KullaniciID
    FROM Kullanicilar
    WHERE KullaniciAdi = @KullaniciAdi
      AND Sifre        = @Sifre
      AND AktifMi      = 1;

    IF @KullaniciID IS NOT NULL
    BEGIN
        UPDATE Kullanicilar
        SET SonGirisTarihi = GETDATE()
        WHERE KullaniciID = @KullaniciID;

        SELECT KullaniciID, KullaniciAdi, AdSoyad, Email, Rol
        FROM Kullanicilar
        WHERE KullaniciID = @KullaniciID;
    END
    ELSE
    BEGIN
        SELECT CAST(NULL AS INT)         AS KullaniciID,
               CAST(NULL AS NVARCHAR(50)) AS KullaniciAdi,
               CAST(NULL AS NVARCHAR(100)) AS AdSoyad,
               CAST(NULL AS NVARCHAR(100)) AS Email,
               CAST(NULL AS NVARCHAR(20)) AS Rol
        WHERE 1 = 0;
    END
END;
GO

PRINT '    [OK] sp_KullaniciGiris oluşturuldu.';
GO

/* ============================================================================
   STORED PROCEDURE 2: sp_StokHareketEkle
   Stok girişi veya çıkışı yapar, hem Urunler.MevcutStok'u günceller
   hem de StokHareketleri'ne log atar. (TRANSACTION ile güvenli)
   ============================================================================ */
IF OBJECT_ID('sp_StokHareketEkle','P') IS NOT NULL DROP PROCEDURE sp_StokHareketEkle;
GO

CREATE PROCEDURE sp_StokHareketEkle
    @UrunID       INT,
    @KullaniciID  INT,
    @HareketTipi  NVARCHAR(10),    -- 'Giris' veya 'Cikis'
    @Miktar       INT,
    @Aciklama     NVARCHAR(300) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @Miktar <= 0
    BEGIN
        RAISERROR(N'Miktar 0''dan büyük olmalıdır.', 16, 1);
        RETURN;
    END

    IF @HareketTipi NOT IN ('Giris','Cikis')
    BEGIN
        RAISERROR(N'HareketTipi sadece "Giris" veya "Cikis" olabilir.', 16, 1);
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @OncekiStok INT, @SonrakiStok INT;

        SELECT @OncekiStok = MevcutStok
        FROM Urunler WITH (UPDLOCK)
        WHERE UrunID = @UrunID;

        IF @OncekiStok IS NULL
        BEGIN
            RAISERROR(N'Ürün bulunamadı.', 16, 1);
            ROLLBACK; RETURN;
        END

        IF @HareketTipi = 'Giris'
            SET @SonrakiStok = @OncekiStok + @Miktar;
        ELSE
        BEGIN
            IF @OncekiStok < @Miktar
            BEGIN
                RAISERROR(N'Yetersiz stok. Mevcut: %d, Çıkış istenen: %d', 16, 1, @OncekiStok, @Miktar);
                ROLLBACK; RETURN;
            END
            SET @SonrakiStok = @OncekiStok - @Miktar;
        END

        UPDATE Urunler
        SET MevcutStok        = @SonrakiStok,
            GuncellenmeTarihi = GETDATE()
        WHERE UrunID = @UrunID;

        INSERT INTO StokHareketleri (UrunID, KullaniciID, HareketTipi, Miktar, OncekiStok, SonrakiStok, Aciklama)
        VALUES (@UrunID, @KullaniciID, @HareketTipi, @Miktar, @OncekiStok, @SonrakiStok, @Aciklama);

        COMMIT TRANSACTION;

        SELECT @OncekiStok AS OncekiStok, @SonrakiStok AS SonrakiStok;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

PRINT '    [OK] sp_StokHareketEkle oluşturuldu.';
GO

/* ============================================================================
   STORED PROCEDURE 3: sp_UrunAra
   İsim, açıklama veya kategoriye göre ürün arar (LIKE ile)
   ============================================================================ */
IF OBJECT_ID('sp_UrunAra','P') IS NOT NULL DROP PROCEDURE sp_UrunAra;
GO

CREATE PROCEDURE sp_UrunAra
    @Anahtar NVARCHAR(200) = NULL,
    @KategoriID INT = NULL,
    @RafID INT = NULL,
    @SadeceKritik BIT = 0
AS
BEGIN
    SET NOCOUNT ON;

    SELECT *
    FROM vw_UrunDetay
    WHERE (@Anahtar IS NULL OR @Anahtar = ''
           OR UrunAd  LIKE '%' + @Anahtar + '%'
           OR Aciklama LIKE '%' + @Anahtar + '%')
      AND (@KategoriID IS NULL OR KategoriID = @KategoriID)
      AND (@RafID      IS NULL OR RafID      = @RafID)
      AND (@SadeceKritik = 0 OR Durum IN (N'Kritik', N'Tükendi'))
    ORDER BY UrunAd;
END;
GO

PRINT '    [OK] sp_UrunAra oluşturuldu.';
GO

/* ============================================================================
   STORED PROCEDURE 4: sp_DashboardOzet
   Ana ekran üst kısmındaki sayaçlar için
   ============================================================================ */
IF OBJECT_ID('sp_DashboardOzet','P') IS NOT NULL DROP PROCEDURE sp_DashboardOzet;
GO

CREATE PROCEDURE sp_DashboardOzet
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        (SELECT COUNT(*) FROM Urunler)                                          AS ToplamUrun,
        (SELECT COUNT(*) FROM vw_UrunDetay WHERE Durum = N'Tükendi')            AS TukenenUrun,
        (SELECT COUNT(*) FROM vw_UrunDetay WHERE Durum = N'Kritik')             AS KritikUrun,
        (SELECT COUNT(*) FROM vw_UrunDetay WHERE Durum = N'Az')                 AS AzUrun,
        (SELECT COUNT(*) FROM vw_UrunDetay WHERE Durum = N'Yeterli')            AS YeterliUrun,
        (SELECT COUNT(*) FROM Kategoriler)                                       AS ToplamKategori,
        (SELECT COUNT(*) FROM Raflar)                                            AS ToplamRaf,
        (SELECT ISNULL(SUM(MevcutStok),0) FROM Urunler)                          AS ToplamStokAdedi;
END;
GO

PRINT '    [OK] sp_DashboardOzet oluşturuldu.';
GO

PRINT '';
PRINT '=========================================================';
PRINT '>>> Tüm view ve stored procedure''ler hazır.';
PRINT '=========================================================';
GO
