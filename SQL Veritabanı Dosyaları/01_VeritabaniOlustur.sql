/* ============================================================================
   PROJE  : Gazi Üniversitesi Teknoloji Atölyesi - Envanter Yönetim Sistemi
   DERS   : BMT-110 Bilgisayar Programlama
   GELİŞTİRİCİ: Hayri Mustafa Coşkun
   DOSYA  : 01_VeritabaniOlustur.sql
   AÇIKLAMA: Veritabanı + tüm tablolar + ilişkiler + indeksler
   ÇALIŞTIRMA: SSMS 22'de bu dosyayı açıp F5 ile çalıştırın.
   ============================================================================ */

USE master;
GO

-- Eğer veritabanı varsa önce siler (temiz kurulum için)
IF DB_ID(N'GaziAtolyeDB') IS NOT NULL
BEGIN
    ALTER DATABASE GaziAtolyeDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE GaziAtolyeDB;
END
GO

-- Veritabanını oluştur
CREATE DATABASE GaziAtolyeDB
COLLATE Turkish_CI_AS;   -- Türkçe karakter desteği için
GO

USE GaziAtolyeDB;
GO

PRINT '>>> GaziAtolyeDB veritabanı oluşturuldu.';
GO

/* ============================================================================
   TABLO 1: Kategoriler
   Ürün kategorilerini tutar (Sarf Malzeme, Ekipman, Elektronik vb.)
   ============================================================================ */
CREATE TABLE Kategoriler (
    KategoriID      INT IDENTITY(1,1) PRIMARY KEY,
    KategoriAd      NVARCHAR(50) NOT NULL UNIQUE,
    Aciklama        NVARCHAR(200) NULL,
    EklenmeTarihi   DATETIME NOT NULL DEFAULT GETDATE()
);
GO

/* ============================================================================
   TABLO 2: Birimler
   Stok birimleri (adet, kg, litre, paket, metre vb.)
   ============================================================================ */
CREATE TABLE Birimler (
    BirimID         INT IDENTITY(1,1) PRIMARY KEY,
    BirimAd         NVARCHAR(20) NOT NULL UNIQUE,
    Kisaltma        NVARCHAR(10) NULL
);
GO

/* ============================================================================
   TABLO 3: Raflar
   Atölye içindeki fiziksel raf/konum bilgisi
   ============================================================================ */
CREATE TABLE Raflar (
    RafID           INT IDENTITY(1,1) PRIMARY KEY,
    RafAd           NVARCHAR(100) NOT NULL UNIQUE,
    Konum           NVARCHAR(100) NULL,
    Aciklama        NVARCHAR(200) NULL
);
GO

/* ============================================================================
   TABLO 4: Kullanicilar
   Yönetici girişi için kullanılır. Ziyaretçilerin kaydı yoktur.
   Rol: 'Admin' veya 'Personel'
   ============================================================================ */
CREATE TABLE Kullanicilar (
    KullaniciID     INT IDENTITY(1,1) PRIMARY KEY,
    KullaniciAdi    NVARCHAR(50) NOT NULL UNIQUE,
    Sifre           NVARCHAR(100) NOT NULL,
    AdSoyad         NVARCHAR(100) NOT NULL,
    Email           NVARCHAR(100) NULL,
    Rol             NVARCHAR(20) NOT NULL DEFAULT 'Personel'
                    CHECK (Rol IN ('Admin','Personel')),
    AktifMi         BIT NOT NULL DEFAULT 1,
    KayitTarihi     DATETIME NOT NULL DEFAULT GETDATE(),
    SonGirisTarihi  DATETIME NULL
);
GO

/* ============================================================================
   TABLO 5: Urunler
   Atölyedeki tüm ürünlerin ana kayıt tablosu
   ============================================================================ */
CREATE TABLE Urunler (
    UrunID          INT IDENTITY(1,1) PRIMARY KEY,
    UrunAd          NVARCHAR(200) NOT NULL,
    Aciklama        NVARCHAR(500) NULL,
    KategoriID      INT NOT NULL,
    BirimID         INT NOT NULL,
    RafID           INT NOT NULL,
    RafDetay        NVARCHAR(50) NULL,        -- "1. raf", "2. raf" gibi
    MevcutStok      INT NOT NULL DEFAULT 0,
    MinimumStok     INT NOT NULL DEFAULT 2,   -- Kritik seviye
    Notlar          NVARCHAR(500) NULL,
    EklenmeTarihi   DATETIME NOT NULL DEFAULT GETDATE(),
    GuncellenmeTarihi DATETIME NULL,

    CONSTRAINT FK_Urunler_Kategori   FOREIGN KEY (KategoriID) REFERENCES Kategoriler(KategoriID),
    CONSTRAINT FK_Urunler_Birim      FOREIGN KEY (BirimID)    REFERENCES Birimler(BirimID),
    CONSTRAINT FK_Urunler_Raf        FOREIGN KEY (RafID)      REFERENCES Raflar(RafID),
    CONSTRAINT CK_Urunler_StokPozitif CHECK (MevcutStok >= 0 AND MinimumStok >= 0)
);
GO

-- Arama hızlandırmak için indeksler
CREATE INDEX IX_Urunler_UrunAd     ON Urunler(UrunAd);
CREATE INDEX IX_Urunler_Kategori   ON Urunler(KategoriID);
CREATE INDEX IX_Urunler_Raf        ON Urunler(RafID);
GO

/* ============================================================================
   TABLO 6: StokHareketleri
   Stok giriş/çıkış kayıtları (log tablosu)
   HareketTipi: 'Giris' veya 'Cikis'
   ============================================================================ */
CREATE TABLE StokHareketleri (
    HareketID       INT IDENTITY(1,1) PRIMARY KEY,
    UrunID          INT NOT NULL,
    KullaniciID     INT NOT NULL,
    HareketTipi     NVARCHAR(10) NOT NULL
                    CHECK (HareketTipi IN ('Giris','Cikis')),
    Miktar          INT NOT NULL CHECK (Miktar > 0),
    OncekiStok      INT NOT NULL,
    SonrakiStok     INT NOT NULL,
    Aciklama        NVARCHAR(300) NULL,
    HareketTarihi   DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_StokHareket_Urun      FOREIGN KEY (UrunID)      REFERENCES Urunler(UrunID),
    CONSTRAINT FK_StokHareket_Kullanici FOREIGN KEY (KullaniciID) REFERENCES Kullanicilar(KullaniciID)
);
GO

CREATE INDEX IX_StokHareket_Urun     ON StokHareketleri(UrunID);
CREATE INDEX IX_StokHareket_Tarih    ON StokHareketleri(HareketTarihi DESC);
GO

PRINT '>>> Tüm tablolar başarıyla oluşturuldu.';
PRINT '    - Kategoriler';
PRINT '    - Birimler';
PRINT '    - Raflar';
PRINT '    - Kullanicilar';
PRINT '    - Urunler';
PRINT '    - StokHareketleri';
GO
