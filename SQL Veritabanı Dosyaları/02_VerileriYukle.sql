/* ============================================================================
   PROJE  : Gazi Üniversitesi Teknoloji Atölyesi - Envanter Yönetim Sistemi
   DOSYA  : 02_VerileriYukle.sql
   AÇIKLAMA: Kategoriler, Birimler, Raflar ve Kullanıcılar tablolarına
             başlangıç (seed) verilerini yükler.
   ÇALIŞTIRMA: 01_VeritabaniOlustur.sql'den sonra F5 ile çalıştırın.
   ============================================================================ */

USE GaziAtolyeDB;
GO

PRINT '>>> Başlangıç verileri yükleniyor...';
GO

/* ---------- KATEGORİLER ---------- */
SET IDENTITY_INSERT Kategoriler ON;
INSERT INTO Kategoriler (KategoriID, KategoriAd, Aciklama) VALUES
 (1, N'Sarf Malzeme', N'Tek kullanımlık, tükenen malzemeler (filament, kağıt, vida vb.)'),
 (2, N'Ekipman',      N'Uzun süreli kullanılan aletler, makineler, cihazlar'),
 (3, N'Elektronik',   N'Arduino, sensör, kablo, modül, ölçüm cihazları'),
 (4, N'Kimyasal',     N'Yapıştırıcı, boya, tutkal, kimyasal malzemeler'),
 (5, N'İş Güvenliği', N'Baret, eldiven, gözlük, maske, koruyucu ekipman'),
 (6, N'Temizlik',     N'Bez, peçete, sünger, paspas, temizlik malzemeleri'),
 (7, N'Diğer',        N'Diğer kategorilere uymayan malzemeler');
SET IDENTITY_INSERT Kategoriler OFF;
GO

PRINT '    [OK] Kategoriler yüklendi (7 kayıt).';
GO

/* ---------- BİRİMLER ---------- */
SET IDENTITY_INSERT Birimler ON;
INSERT INTO Birimler (BirimID, BirimAd, Kisaltma) VALUES
 (1, N'adet',   N'ad'),
 (2, N'paket',  N'pk'),
 (3, N'kg',     N'kg'),
 (4, N'litre',  N'lt'),
 (5, N'çift',   N'çft'),
 (6, N'metre',  N'm'),
 (7, N'rulo',   N'rl'),
 (8, N'set',    N'set'),
 (9, N'takım',  N'tk');
SET IDENTITY_INSERT Birimler OFF;
GO

PRINT '    [OK] Birimler yüklendi (9 kayıt).';
GO

/* ---------- RAFLAR ---------- */
SET IDENTITY_INSERT Raflar ON;
INSERT INTO Raflar (RafID, RafAd, Konum, Aciklama) VALUES
 (1, N'Raf 1 - İş Güvenliği & 3D Baskı',  N'Depo - Sol Duvar',     N'Baret, gözlük, filament, 3D baskı malzemeleri'),
 (2, N'Raf 2 - Elektronik & Kablo',        N'Depo - Sol Duvar',     N'Arduino, kablo, pil, prototipleme malzemeleri'),
 (3, N'Raf 3 - Ölçüm Cihazları',           N'Depo - Orta',          N'Multimetre, lüxmetre, takometre, ölçüm aletleri'),
 (4, N'Raf 4 - Kırtasiye & Maketçilik',    N'Depo - Sağ Duvar',     N'Kağıt, karton, cetvel, kalem, maket malzemeleri'),
 (5, N'Raf 5 - Yapıştırıcı & Bantlar',     N'Depo - Sağ Duvar',     N'Tutkal, bant, sprey yapıştırıcı'),
 (6, N'Raf 6 - Temizlik & Sarf',           N'Depo - Arka Duvar',    N'Bez, peçete, paspas, temizlik malzemeleri'),
 (7, N'Enerji İstasyonu',                  N'Atölye - Çalışma Alanı', N'Tezgah üstü ve duvar üzerindeki aktif kullanım malzemeleri');
SET IDENTITY_INSERT Raflar OFF;
GO

PRINT '    [OK] Raflar yüklendi (7 kayıt).';
GO

/* ---------- KULLANICILAR ---------- */
-- NOT: Şifreler eğitim projesi olduğu için düz metin tutulmuştur.
-- Gerçek bir projede SHA-256 veya BCrypt ile hashlenmelidir.
SET IDENTITY_INSERT Kullanicilar ON;
INSERT INTO Kullanicilar (KullaniciID, KullaniciAdi, Sifre, AdSoyad, Email, Rol) VALUES
 (1, N'admin',    N'1234', N'Sistem Yöneticisi',     N'admin@gazi.edu.tr',    N'Admin');
SET IDENTITY_INSERT Kullanicilar OFF;
GO

PRINT '    [OK] Kullanıcılar yüklendi (1 kayıt).';
PRINT '         Giriş bilgileri:';
PRINT '         admin  / 1234  (Admin)';
GO
