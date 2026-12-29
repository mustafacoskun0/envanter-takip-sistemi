# 📦 Envanter Takip Sistemi

Gazi Üniversitesi Teknoloji Atölyesi için geliştirilmiş **C# Windows Forms + Microsoft SQL Server** tabanlı envanter / stok yönetim uygulaması.

## ✨ Özellikler

- 🔐 Rol bazlı giriş: Ziyaretçi (sadece görüntüleme), Personel, Admin
- 📊 Dashboard: toplam / kritik / az / yeterli stok sayaçları ve kritik stok uyarısı
- 🔎 Arama, kategori/raf filtreleri
- ➕ Ürün ekleme, 🔄 stok giriş/çıkış (transaction ile güvenli), 🗑️ ürün silme
- 📑 Raporlar: kategoriye göre, rafa göre, kritik ürünler, son hareketler
- 🛡️ Parametreli sorgularla SQL Injection koruması; Stored Procedure ve View kullanımı

## 🛠️ Teknolojiler

C# · .NET Framework 4.7.2 · Windows Forms · ADO.NET · Microsoft SQL Server (T-SQL, Stored Procedure, View)

## 📁 Klasör Yapısı

| Klasör | İçerik |
|---|---|
| `GaziAtölye/` | Visual Studio çözümü ve kaynak kodlar (ayrıntılı açıklama: [GaziAtölye/README.md](GaziAtölye/README.md)) |
| `SQL Veritabanı Dosyaları/` | Veritabanını oluşturan ve verileri yükleyen SQL betikleri |
| `Program Çalıştırma/` | Derlenmiş çalıştırılabilir dosya (exe) |
| `Kullanılan Excel Dosyaları/` | Envanter verilerinin alındığı Excel listeleri |

## 🚀 Çalıştırma

1. SQL Server ve Visual Studio yüklü olmalıdır.
2. `SQL Veritabanı Dosyaları` klasöründeki betikleri 01'den başlayarak sırayla çalıştırın.
3. `GaziAtölye/GaziAtolyeApp.sln` dosyasını Visual Studio ile açıp **F5** ile çalıştırın
   (gerekirse `App.config` içindeki SQL Server adını düzenleyin).
4. Alternatif olarak `Program Çalıştırma/GaziAtolyeApp.exe` dosyasını çalıştırabilirsiniz (SQL Server veritabanı gereklidir).
