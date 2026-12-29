# Gazi Üniversitesi Teknoloji Atölyesi
## Envanter Yönetim Sistemi — Visual Studio Windows Forms Uygulaması

**Ders:** BMT-110 Bilgisayar Programlama
**Geliştirici:** Hayri Mustafa Coşkun

---

## ⚠️ Tasarımcı (Designer) Hakkında Not

Formların tüm arayüz kodu artık `KurArayuz()` adlı normal bir metoda taşınmıştır
(her Designer.cs dosyasında bulunur). Bu sayede:

- ✅ **F5 ile çalıştırma sorunsuz** — uygulama tam haliyle açılır
- ✅ **Designer (Tasarım) görünümü hatasız açılır** — ancak boş bir form gösterir,
  çünkü kontroller runtime'da oluşturulur
- Form kontrollerini görsel olarak değil, kod üzerinden düzenlemeniz gerekir
  (zaten profesyonel projelerde tercih edilen yöntem)

Kısacası: **F5 basıp uygulamayı çalıştırın, Tasarım sekmesini açmaya gerek yok.**
**Teknolojiler:** C# · .NET Framework 4.7.2 · Windows Forms · Microsoft SQL Server

---

## 🚀 Kurulum (Adım Adım)

### 1. Önkoşullar
- **Visual Studio 2019/2022 Community** (ücretsiz) — "**.NET masaüstü geliştirme**" iş yükü yüklü olmalı
- **SQL Server** (Express, Developer veya LocalDB) — SSMS 22 ile zaten yüklü
- SQL paketindeki 5 dosyanın başarıyla çalıştırılmış olması (`GaziAtolyeDB` mevcut olmalı)

### 2. Projeyi Açma
1. `GaziAtolyeApp/` klasörünü açın
2. `GaziAtolyeApp.sln` dosyasına çift tıklayın → Visual Studio açılır
3. **Solution Explorer** penceresinde projeyi göreceksiniz

### 3. Bağlantı String'i Ayarı
**Önemli!** SQL Server'ınızın server adına göre `App.config`'i düzenleyin:

```xml
<add name="GaziAtolyeDB"
     connectionString="Server=YOUR_SERVER;Database=GaziAtolyeDB;Trusted_Connection=True;TrustServerCertificate=True;"
     providerName="System.Data.SqlClient" />
```

Yaygın server isimleri:
| Kurulum türü | Server değeri |
|---|---|
| SQL Server Express (varsayılan) | `localhost\SQLEXPRESS` |
| SQL Server Developer | `localhost` veya `.` |
| LocalDB | `(LocalDB)\MSSQLLocalDB` |

> SSMS'te bağlandığınız "Server name" değerini buraya yazın.

### 4. Çalıştırma
- **F5** tuşuna basın → Proje derlenir ve LoginForm açılır
- Hata alırsanız aşağıdaki "Sorun Giderme" bölümüne bakın

---

## 🖥️ Uygulama Ekranları

### LoginForm
- **Ziyaretçi Erişimi (yeşil)** → Şifresiz, sadece görüntüleme
- **Yönetici Girişi (mavi)** → Kullanıcı adı + şifre ile tam yetki

### AnaForm (Dashboard)
- 4 sayaç kartı: Toplam · Kritik · Az · Yeterli
- Kritik stok uyarı bandı
- Arama + Kategori/Raf filtresi + "Sadece kritik" toggle
- Ürün tablosu (Durum sütunu renk kodlu)
- Buton paneli: Ara · Yenile · Yeni Ürün · Stok Hareketi · Raporlar · Sil · Excel

### UrunEkleForm
- Modal pencere: Yeni ürün ekleme (görsel proje görüntülerinizdeki gibi)
- Kategori ve Birim dropdown'ları DB'den dolar

### StokHareketForm
- Stok giriş veya çıkış kaydı
- Transaction'la güvenli — yetersiz stokta hata fırlatır
- Otomatik log → `StokHareketleri` tablosuna yazar

### RaporForm
- 4 sekme: Kategoriye Göre · Rafa Göre · Kritik Ürünler · Son Hareketler

---

## 👥 Yetki Matrisi

| İşlem | Ziyaretçi | Personel | Admin |
|---|:---:|:---:|:---:|
| Ürün görüntüleme | ✅ | ✅ | ✅ |
| Arama/Filtreleme | ✅ | ✅ | ✅ |
| Rapor görüntüleme | ✅ | ✅ | ✅ |
| Yeni ürün ekle | ❌ | ✅ | ✅ |
| Stok giriş/çıkış | ❌ | ✅ | ✅ |
| Ürün sil | ❌ | ❌ | ✅ |
| Excel içe aktarma | ❌ | ❌ | ✅ |

### Test Kullanıcıları
| Kullanıcı | Şifre | Rol |
|---|---|---|
| `admin` | `1234` | Admin |

---

## 📁 Dosya Yapısı

```
GaziAtolyeApp/
├── GaziAtolyeApp.sln            ← Solution
└── GaziAtolyeApp/
    ├── GaziAtolyeApp.csproj      ← Proje dosyası
    ├── App.config                ← ⚠️ Connection String burada
    ├── Program.cs                ← Giriş noktası
    ├── DatabaseHelper.cs         ← Tüm SQL işlemleri (merkezi)
    ├── KullaniciSession.cs       ← Aktif kullanıcı bilgisi
    ├── LoginForm.cs / .Designer  ← Giriş ekranı
    ├── AnaForm.cs / .Designer    ← Ana panel
    ├── UrunEkleForm.cs / .Des    ← Yeni ürün modalı
    ├── StokHareketForm.cs / .Des ← Stok giriş/çıkış
    ├── RaporForm.cs / .Designer  ← Raporlar
    └── Properties/AssemblyInfo.cs
```

---

## 🔧 Sorun Giderme

### "Veritabanına bağlanılamadı" hatası
1. SSMS'i açın, bağlanın
2. Sol üstte "**Object Explorer**" penceresinde Server adını okuyun (örn: `DESKTOP-XYZ\SQLEXPRESS`)
3. `App.config` içindeki `Server=...` kısmını bu isimle değiştirin
4. `GaziAtolyeDB` veritabanının var olduğunu doğrulayın

### "Invalid object name 'sp_KullaniciGiris'" hatası
- `04_ProsedurlerVeViewlar.sql` dosyasını SSMS'te çalıştırmamışsınız. SQL paketinin 5 dosyasını da sırayla çalıştırın.

### Türkçe karakter sorunu
- Veritabanı `Turkish_CI_AS` collation ile oluşturulmuştur — sorun yaşamamalısınız
- Yine de yaşıyorsanız: tablolarda `NVARCHAR` kullanıldığından emin olun, string'leri C#'ta `N'...'` ile değil normal `'...'` ile gönderin (SqlParameter zaten halleder)

### Proje derlenmiyor
- `Solution Explorer → References` altında **System.Configuration**, **System.Data**, **System.Drawing**, **System.Windows.Forms** olmalı (default eklidir)
- Target Framework: `.NET Framework 4.7.2` veya üstü

---

## 📝 Geliştirme Notları (Rapor için)

### Kullanılan Teknolojiler
- **C# 7.3** — Modern dil özellikleri (string interpolation, expression-bodied members)
- **ADO.NET** (`System.Data.SqlClient`) — SQL Server bağlantısı, parametreli sorgular
- **Windows Forms** — Klasik form tabanlı UI
- **Stored Procedure**'ler — `sp_KullaniciGiris`, `sp_StokHareketEkle`, `sp_UrunAra`, `sp_DashboardOzet`
- **View**'lar — `vw_UrunDetay`, `vw_KritikStok`, `vw_StokHareketDetay`

### Güvenlik
- **SQL Injection koruması** — Tüm sorgular `SqlParameter` ile parametreli
- **Transaction** — Stok hareketinde Urunler + StokHareketleri atomik güncellenir
- **Rol bazlı yetkilendirme** — UI seviyesinde Admin/Personel/Ziyaretçi ayrımı

### Mimari Kararlar
- **DatabaseHelper sınıfı** → Connection açma/kapama, parametre yönetimi merkezi. Her formda tekrar tekrar `SqlConnection` açmaktan kurtulur.
- **KullaniciSession static sınıfı** → Aktif kullanıcı bilgisi tüm formlardan erişilebilir
- **View kullanımı** → Forms tarafında karmaşık JOIN yazmaktan kaçınmak için DB'de view tanımlandı

### Geliştirme Önerileri (raporun "Gelecek Çalışmalar" bölümü için)
- 🔐 Şifrelerin SHA-256/BCrypt ile hashlenmesi
- 📥 Excel'den toplu içe aktarma (ClosedXML NuGet)
- 📤 PDF/Excel rapor dışa aktarma
- 🌐 Web tabanlı erişim (ASP.NET Core)
- 📱 Mobil uygulama (.NET MAUI)
- 📷 Ürün fotoğrafı ekleme
- 🔔 Kritik stok için e-posta uyarısı
